using System;
using System.Collections.Generic;
using HarmonyLib;
using I2.Loc;
using Zenject;

namespace UnofficialUpdate.Modules.WorkerTweaks
{
    /// <summary>
    /// HUD notifications only take I2 terms, so our texts are added to the game's I2 source at runtime
    /// (translated per language, see Strings.cs). Parameters use the game's own {[NAME]} syntax.
    /// </summary>
    internal static class Text
    {
        public const string GaveMedicine = "SkilledHelpers/Gave medicine";
        public const string Diagnosed = "SkilledHelpers/Diagnosed";

        // TranslationKeys is internal in Assembly-CSharp: same values, and its helpers via reflection.
        private const string NameKey = "NAME", SurnameKey = "SURNAME", AssignmentKey = "HELPERASSIGNMENT",
                             AnimalNameKey = "ANIMALNAME", AmountKey = "AMOUNT", MedicineKey = "MEDICINE", DiseaseKey = "DISEASE";
        private const string AssignmentChanged = "Notifications/Helper assignment changed";
        private const string ItemNamePrefix = "Items Names/";
        private const string DiseasePrefix = "MEDICINE/Disease/";   // TranslationKeys.GetDiseaseTranslationKey

        private static readonly Type Keys = AccessTools.TypeByName("TranslationKeys");
        private static readonly Func<int, bool, string> HumanName =
            AccessTools.MethodDelegate<Func<int, bool, string>>(AccessTools.Method(Keys, "GetHumanName", new[] { typeof(int), typeof(bool) }));
        private static readonly Func<int, bool, string> HumanSurname =
            AccessTools.MethodDelegate<Func<int, bool, string>>(AccessTools.Method(Keys, "GetHumanSurname", new[] { typeof(int), typeof(bool) }));
        private static readonly Func<HelperAssignmentType, string> JobName =
            AccessTools.MethodDelegate<Func<HelperAssignmentType, string>>(AccessTools.Method(Keys, "GetHelperAssignment"));

        private static readonly Dictionary<string, string> Terms = new Dictionary<string, string>
        {
            [GaveMedicine] = "{[NAME]} {[SURNAME]} gave {[ANIMALNAME]} a dose of {[MEDICINE]} (${[AMOUNT]}).",
            [Diagnosed] = "{[NAME]} {[SURNAME]} diagnosed {[ANIMALNAME]}: {[DISEASE]}.",
        };

        private static bool _registered;

        private static void EnsureTerms()
        {
            if (_registered) return;
            try
            {
                LocalizationManager.UpdateSources();
                if (LocalizationManager.Sources.Count == 0) return;
                var source = LocalizationManager.Sources[0];
                foreach (var kv in Terms) Loc.FillTerm(source, kv.Key, kv.Value);   // every language column (Strings.cs)
                _registered = true;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Couldn't add notification texts: {ex}");
                _registered = true;   // don't retry every notification
            }
        }

        private static TranslationParameter[] Who(HelperInfo h) => new[]
        {
            new TranslationParameter(NameKey, HumanName(h.NameID, h.IsMan)),
            new TranslationParameter(SurnameKey, HumanSurname(h.SurnameID, h.IsMan)),
        };

        /// <summary>The game's "X is now a Y" notification, with all of an expert's jobs listed.</summary>
        public static void NotifyAssignment(SignalBus? bus, HelperInfo h)
        {
            if (bus == null) return;
            var jobs = new List<string>();
            if (Tiers.Has(h, HelperAssignmentType.Cleaner)) jobs.Add(JobName(HelperAssignmentType.Cleaner));
            if (Tiers.Has(h, HelperAssignmentType.Caretaker)) jobs.Add(JobName(HelperAssignmentType.Caretaker));
            var p = new List<TranslationParameter>(Who(h))
            {
                new TranslationParameter(AssignmentKey, string.Join(" + ", jobs)),
            };
            bus.Fire(new SendNotificationEvent(AssignmentChanged, p.ToArray()));
        }

        public static void NotifyMedicine(SignalBus? bus, HelperInfo h, string animalName, ItemID medicine, int price)
        {
            if (bus == null) return;
            EnsureTerms();
            var p = new List<TranslationParameter>(Who(h))
            {
                new TranslationParameter(AnimalNameKey, animalName),
                new TranslationParameter(MedicineKey, LocalizationManager.GetTranslation(ItemNamePrefix + medicine) ?? medicine.ToString()),
                new TranslationParameter(AmountKey, price),
            };
            bus.Fire(new SendNotificationEvent(GaveMedicine, p.ToArray()));
        }

        public static void NotifyDiagnosis(SignalBus? bus, HelperInfo h, string animalName, DiseaseType disease)
        {
            if (bus == null) return;
            EnsureTerms();
            var p = new List<TranslationParameter>(Who(h))
            {
                new TranslationParameter(AnimalNameKey, animalName),
                new TranslationParameter(DiseaseKey, LocalizationManager.GetTranslation(DiseasePrefix + disease) ?? disease.ToString()),
            };
            bus.Fire(new SendNotificationEvent(Diagnosed, p.ToArray()));
        }
    }
}
