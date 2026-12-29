using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace UnofficialUpdate.Modules.VetOverlay
{
    /// <summary>
    /// Tab (More Info mode) -> "Animal Conditions" column. HUDAnimalWarnings.RefreshPanels rebuilds the cards every time
    /// the mode opens; AddPanel(animalWarning) makes one card per animal, but only if it has a neglected need.
    /// After it runs we add treatment lines to the card, and make a card for animals that are only under treatment.
    /// </summary>
    [HarmonyPatch(typeof(HUDAnimalWarnings), "AddPanel")]
    internal static class Patch_AddPanel
    {
        private static readonly Type WarningType = AccessTools.Inner(typeof(HUDAnimalWarnings), "AnimalWarning");
        private static readonly FieldInfo AnimalField = AccessTools.Field(WarningType, "Animal");
        private static readonly FieldInfo NeedsField = AccessTools.Field(WarningType, "NeedWarnings");
        private static readonly FieldInfo PanelField = AccessTools.Field(WarningType, "Panel");

        private static readonly AccessTools.FieldRef<HUDAnimalWarnings, AnimalWarningPanel> PrefabRef = AccessTools.FieldRefAccess<HUDAnimalWarnings, AnimalWarningPanel>("_animalWarningPanelPrefab");
        private static readonly AccessTools.FieldRef<HUDAnimalWarnings, GameObject> LayoutRef = AccessTools.FieldRefAccess<HUDAnimalWarnings, GameObject>("_panelsLayout");
        private static readonly AccessTools.FieldRef<HUDAnimalWarnings, Sprite> DogsIcon = AccessTools.FieldRefAccess<HUDAnimalWarnings, Sprite>("_dogsIcon");
        private static readonly AccessTools.FieldRef<HUDAnimalWarnings, Sprite> CatsIcon = AccessTools.FieldRefAccess<HUDAnimalWarnings, Sprite>("_catsIcon");
        private static readonly AccessTools.FieldRef<HUDAnimalWarnings, Sprite> HorseIcon = AccessTools.FieldRefAccess<HUDAnimalWarnings, Sprite>("_horseIcon");

        private static void Postfix(HUDAnimalWarnings __instance, object animalWarning)
        {
            if (!Cfg.DosageTracker.Value) return;
            try
            {
                var animal = AnimalField.GetValue(animalWarning) as AnimalInfo;
                if (animal == null) return;
                int needs = (NeedsField.GetValue(animalWarning) as ICollection)?.Count ?? 0;

                AnimalWarningPanel? panel;
                if (needs > 0)
                {
                    panel = PanelField.GetValue(animalWarning) as AnimalWarningPanel;   // just made by the original
                }
                else
                {
                    if (!Treatment.HasAny(animal)) return;
                    // Same as the original AddPanel, without need icons.
                    panel = UnityEngine.Object.Instantiate(PrefabRef(__instance), LayoutRef(__instance).transform);
                    panel.Initialize(animal.Name, IconFor(__instance, animal.Type));
                    PanelField.SetValue(animalWarning, panel);
                }
                if (panel != null) TreatmentLines.Attach(panel, animal);
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Couldn't add treatment info to the warning card: {ex}");
            }
        }

        private static Sprite? IconFor(HUDAnimalWarnings w, AnimalType type) => type switch
        {
            AnimalType.Cat or AnimalType.Kitten => CatsIcon(w),
            AnimalType.Dog or AnimalType.Puppy => DogsIcon(w),
            AnimalType.Horse => HorseIcon(w),
            _ => null,
        };
    }
}
