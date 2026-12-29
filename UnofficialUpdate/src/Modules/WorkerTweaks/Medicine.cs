using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using Random = UnityEngine.Random;

namespace UnofficialUpdate.Modules.WorkerTweaks
{
    /// <summary>
    /// Expert medicine round. Only animals the player has diagnosed (Disease.IsDiagnosed, the chart shows the treatment)
    /// get medicine, only the medicine their current treatment step asks for, and only when that dose is due
    /// (MedicationGuidelines.NeedsMedicine) - so a helper never gives a wrong or early dose.
    /// Applied through AnimalDiseasesController.ApplyMedicine, the same call the player's medicine item makes.
    /// No stock is used; the shelter pays the shop price of one dose instead.
    /// </summary>
    internal static class Medicine
    {
        private sealed class Offer
        {
            public ItemID Item;
            public int Cost;     // shop price of the item (before difficulty multiplier)
            public int Doses;    // uses per item
            public float PerDose => (float)Cost / Math.Max(1, Doses);
        }

        private static readonly AccessTools.FieldRef<MedicineInfo, MedicineType> TypeRef = AccessTools.FieldRefAccess<MedicineInfo, MedicineType>("_medicineType");
        private static readonly AccessTools.FieldRef<MedicineInfo, int> DosesRef = AccessTools.FieldRefAccess<MedicineInfo, int>("_maxAmountOfUsages");

        private static Dictionary<MedicineType, Offer>? _offers;

        /// <summary>Cheapest buyable item per medicine type, from the game's item database.</summary>
        private static Dictionary<MedicineType, Offer> Offers(ExpertWork work)
        {
            if (_offers != null) return _offers;
            var map = new Dictionary<MedicineType, Offer>();
            var items = work.Resolve<ItemsFiles>();
            if (items == null) return map;   // try again next round
            foreach (var prefab in items.ItemsPrefabs)
            {
                if (prefab == null) continue;
                var med = prefab.GetComponent<MedicineInfo>();
                var info = prefab.GetComponent<ItemInfo>();
                if (med == null || info == null) continue;
                var shop = items.GetItem(info.ID);
                if (shop != null && !shop.Buyable) continue;
                var offer = new Offer { Item = info.ID, Cost = shop?.Cost ?? info.Cost, Doses = DosesRef(med) };
                var type = TypeRef(med);
                if (type == MedicineType.None || offer.Cost <= 0) continue;
                if (!map.TryGetValue(type, out var best) || offer.PerDose < best.PerDose) map[type] = offer;
            }
            Plugin.Log.LogDebug($"Expert medicine prices: {string.Join(", ", map.Select(kv => $"{kv.Key}={kv.Value.Item} ${kv.Value.Cost}/{kv.Value.Doses}"))}");
            return _offers = map;
        }

        private static int Price(ExpertWork work, Offer offer)
        {
            float mult = work.Resolve<GameDifficulty>()?.PriceMultiplier ?? 1f;
            return Mathf.Max(1, Mathf.CeilToInt(offer.PerDose * mult));
        }

        /// <summary>
        /// Only diagnosed diseases (Disease.IsDiagnosed: what the medical chart and Dosage Tracker show as discovered).
        /// In "Diagnose and treat" the expert sets this first via <see cref="TryDiagnose"/>.
        /// </summary>
        private static bool Treatable(Disease d) => d.IsDiagnosed;

        /// <summary>Medicine types this animal needs right now, safe to give (nothing else in the animal waits for the same medicine).</summary>
        private static HashSet<MedicineType> DueDoses(AnimalDiseasesController ctrl, MedicineMode mode)
        {
            var due = new HashSet<MedicineType>();
            var notDue = new HashSet<MedicineType>();
            foreach (var d in ctrl.AnimalDiseases)
            {
                var step = d != null ? d.CurrentTreatmentStep : null;
                if (step?.MedicationGuidelines == null) continue;
                bool treatable = Treatable(d!);
                foreach (var g in step.MedicationGuidelines)
                {
                    if (g == null || g.IsCompleted) continue;
                    if (treatable && g.IsActive && g.NeedsMedicine) due.Add(g.RequiredMedicineType);
                    else notDue.Add(g.RequiredMedicineType);   // giving it now would hit a disease that isn't ready for it
                }
            }
            due.ExceptWith(notDue);
            return due;
        }

        private static readonly Action<AnimalDiseasesController> FinishDiagnosticStep =
            AccessTools.MethodDelegate<Action<AnimalDiseasesController>>(AccessTools.Method(typeof(AnimalDiseasesController), "FinishCurrentDiagnosticStep"));

        /// <summary>
        /// "Diagnose and treat": the expert does the diagnosis of the animal's current disease. Goes through the
        /// game's own step completion (FinishCurrentDiagnosticStep, which also handles injuries) until it's diagnosed.
        /// </summary>
        private static bool TryDiagnose(ExpertWork work, HelperInfo helper, List<AnimalInfo> animals)
        {
            foreach (var animal in animals)
            {
                var ctrl = animal.DiseasesController;
                var disease = ctrl.CurrentDisease;
                if (disease == null || disease.IsDiagnosed || ctrl.CurrentDiagnosticStep == null || NearPlayer(work, animal)) continue;
                for (int guard = 0; guard < 32 && !disease.IsDiagnosed && ctrl.CurrentDiagnosticStep != null; guard++)
                    FinishDiagnosticStep(ctrl);
                if (!disease.IsDiagnosed) continue;
                ctrl.SuggestedDiagnosticProcess.Clear();   // the remaining "to do" tests on the chart are no longer needed
                Text.NotifyDiagnosis(work.Bus, helper, animal.Name, disease.DiseaseType);
                Plugin.Log.LogDebug($"Expert diagnosed {animal.Name}: {disease.DiseaseType}.");
                return true;
            }
            return false;
        }

        private static bool NearPlayer(ExpertWork work, AnimalInfo animal)
        {
            var player = work.Player?.LocationChecker?.Location;
            var loc = animal.LocationChecker;
            if (player == null || loc == null) return false;
            return loc.Location == player || loc.ParentLocation == player;
        }

        public static void TryGive(ExpertWork work, HelperInfo helper, ShelterName shelter)
        {
            var mode = Cfg.ExpertMedicine.Value;
            if (mode == MedicineMode.Off) return;
            var db = work.Resolve<MyAnimalsDataBase>();
            var funds = work.Funds;
            if (db == null || funds == null) return;
            var offers = Offers(work);
            if (offers.Count == 0) return;

            var animals = db.GetAnimals()
                .Select(a => a?.AnimalInfo)
                .Where(a => a != null && a.isActiveAndEnabled && (a.Type == AnimalType.Horse) == (shelter == ShelterName.Horses)
                            && a.DiseasesController != null && a.DiseasesController.IsSick)
                .OrderBy(_ => Random.value)
                .Select(a => a!)
                .ToList();

            foreach (var animal in animals)
            {
                // Like vanilla chores: helpers don't work right where the player is (they might be treating it).
                if (NearPlayer(work, animal)) continue;
                bool gave = false;
                var skip = new HashSet<MedicineType>();
                // Re-check after every dose: finishing one can move the disease to its next treatment step.
                for (int guard = 0; guard < 8; guard++)
                {
                    var due = DueDoses(animal.DiseasesController, mode);
                    due.ExceptWith(skip);
                    if (due.Count == 0) break;
                    var type = due.First();
                    skip.Add(type);
                    if (!offers.TryGetValue(type, out var offer)) continue;   // procedure / not sold: player's job
                    int price = Price(work, offer);
                    if (!funds.AbleToPay(price)) continue;
                    animal.DiseasesController.ApplyMedicine(type, sideEffects: false);
                    funds.Buy(price);
                    Text.NotifyMedicine(work.Bus, helper, animal.Name, offer.Item, price);
                    Plugin.Log.LogDebug($"Expert gave {animal.Name} {type} ({offer.Item}) for ${price}.");
                    gave = true;
                }
                if (gave) return;   // one animal per round, like one chore per run
            }

            // Nothing due: a round spent diagnosing instead (a separate task, never in the same round as treating).
            if (mode == MedicineMode.DiagnoseAndTreat) TryDiagnose(work, helper, animals);
        }
    }
}
