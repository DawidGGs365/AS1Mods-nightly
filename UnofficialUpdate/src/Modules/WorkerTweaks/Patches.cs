using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using Random = UnityEngine.Random;

namespace UnofficialUpdate.Modules.WorkerTweaks
{
    /// <summary>
    /// New candidates (HelpersManager.GetRandomHelper, vanilla Wage = 100) roll their tier. The chances grow with the shelter's
    /// reputation level (ReputationManager: levels 1-5, 0 before the first gain), so experts only show up once the shelter is known.
    /// </summary>
    [HarmonyPatch(typeof(HelpersManager), "GetRandomHelper")]
    internal static class Patch_RollTier
    {
        // % of new candidates per reputation level 0..5 (the old fixed values were 12 % / 3 %).
        private static readonly int[] SkilledChance = { 5, 8, 12, 18, 22, 25 };
        private static readonly int[] ExpertChance  = { 1, 3, 5, 7, 9, 11 };

        // Candidates don't say which shelter they are for here, so the main shelter's reputation is used.
        private const ShelterName Shelter = ShelterName.Main;

        private static ReputationManager? _reputation;

        private static int Level()
        {
            if (_reputation == null) _reputation = UnityEngine.Object.FindObjectOfType<ReputationManager>();   // one per gameplay scene
            if (_reputation == null) return 1;
            try { return Mathf.Clamp(_reputation.GetReputationLevel(Shelter), 0, SkilledChance.Length - 1); }
            catch (Exception) { return 1; }   // reputations not set up yet
        }

        private static void Postfix(HelperInfo __result)
        {
            if (__result == null || !Cfg.SkilledWorkers.Value) return;
            int level = Level();
            int roll = Random.Range(0, 100);
            int expert = ExpertChance[level];
            int skilled = SkilledChance[level];
            if (roll < expert) __result.Wage = Tiers.BaseWage * 3;
            else if (roll < expert + skilled) __result.Wage = Tiers.BaseWage * 2;
        }
    }

    /// <summary>
    /// Vanilla only counts helpers WITHOUT a job (!IsActive) towards the slower-needs bonus.
    /// Skilled and expert helpers count while working too. Same 10% per helper and the same 40% cap.
    /// </summary>
    [HarmonyPatch(typeof(HelperBonusesManager))]
    internal static class Patch_Bonus
    {
        private static readonly Action<HelperBonusesManager, float> SetDogsCats =
            AccessTools.MethodDelegate<Action<HelperBonusesManager, float>>(
                AccessTools.PropertySetter(typeof(HelperBonusesManager), nameof(HelperBonusesManager.SlowerAnimalNeedDeclineDogsCats)));
        private static readonly Action<HelperBonusesManager, float> SetHorses =
            AccessTools.MethodDelegate<Action<HelperBonusesManager, float>>(
                AccessTools.PropertySetter(typeof(HelperBonusesManager), nameof(HelperBonusesManager.SlowerAnimalNeedDeclineHorses)));
        private static readonly AccessTools.FieldRef<HelperBonusesManager, HelpersManager> HelpersRef =
            AccessTools.FieldRefAccess<HelperBonusesManager, HelpersManager>("_helpers");

        private static float Decline(HelperBonusesManager b, List<HelperInfo> hired)
        {
            float sum = 0f;
            foreach (var h in hired)
                if (h != null && (!h.IsActive || Tiers.GivesBonusWhileWorking(h)))
                    sum += h.Skills.AnimalNeedsSlowdown;
            return Mathf.Clamp(1f - sum, b.MaxSlowerNeedDeclineBonus, 1f);
        }

        [HarmonyPrefix, HarmonyPatch("CalculateSlowerAnimalNeedDeclineDogsCats")]
        private static bool DogsCats(HelperBonusesManager __instance)
        {
            var helpers = HelpersRef(__instance);
            if (helpers == null || !Cfg.SkilledWorkers.Value) return true;
            SetDogsCats(__instance, Decline(__instance, helpers.HiredHelpersDogsCats));
            return false;
        }

        [HarmonyPrefix, HarmonyPatch("CalculateSlowerAnimalNeedDeclineHorses")]
        private static bool Horses(HelperBonusesManager __instance)
        {
            var helpers = HelpersRef(__instance);
            if (helpers == null || !Cfg.SkilledWorkers.Value) return true;
            SetHorses(__instance, Decline(__instance, helpers.HiredHelpersHorses));
            return false;
        }
    }

    /// <summary>Experts are scheduled by <see cref="ExpertWork"/> (several jobs at once), not by the vanilla single-job list.</summary>
    [HarmonyPatch(typeof(HelpersManager), "AddHelperWithAssignment")]
    internal static class Patch_SkipVanillaScheduleForExperts
    {
        private static bool Prefix(HelperInfo helperInfo) => !Tiers.IsExpert(helperInfo);
    }

    [HarmonyPatch(typeof(HelpersManager), "OnEnable")]
    internal static class Patch_AttachExpertWork
    {
        private static void Postfix(HelpersManager __instance)
        {
            if (__instance.GetComponent<ExpertWork>() == null) __instance.gameObject.AddComponent<ExpertWork>().Manager = __instance;
        }
    }

    /// <summary>Tier label + color on the computer's helper lists.</summary>
    internal static class NameTag
    {
        public static void Apply(TextMeshProUGUI? text, HelperInfo? h)
        {
            if (text == null || h == null) return;
            switch (Tiers.Of(h))
            {
                case HelperTier.Skilled: text.text = $"<color=#4FA8E8>{text.text}</color> <size=75%><color=#4FA8E8>{Loc.T("Skilled")}</color></size>"; break;
                case HelperTier.Expert: text.text = $"<color=#E8A93A>{text.text}</color> <size=75%><color=#E8A93A>{Loc.T("Expert")}</color></size>"; break;
            }
        }
    }

    [HarmonyPatch(typeof(ComputerHelperToHirePanel), nameof(ComputerHelperToHirePanel.LoadHelper))]
    internal static class Patch_ToHireName
    {
        private static void Postfix(HelperInfo helper, TextMeshProUGUI ____name) => NameTag.Apply(____name, helper);
    }

    /// <summary>
    /// Hired-helper slot. Vanilla toggles are exclusive (one job). For experts, each toggle switches its own job bit,
    /// so Cleaner and Caretaker can both be on (AssignmentType 3).
    /// </summary>
    [HarmonyPatch(typeof(ComputerHelperHiredPanel))]
    internal static class Patch_HiredPanel
    {
        private static readonly ConditionalWeakTable<Toggle, ToggleGroup> OriginalGroups = new ConditionalWeakTable<Toggle, ToggleGroup>();

        [HarmonyPostfix, HarmonyPatch(nameof(ComputerHelperHiredPanel.LoadHelper))]
        private static void LoadHelper(ComputerHelperHiredPanel __instance, HelperInfo helper, TextMeshProUGUI ____name,
                                       List<ComputerHelperAssignmentToggle> ____assignmentToggles)
        {
            if (helper == null) return;
            NameTag.Apply(____name, helper);
            bool expert = Tiers.IsExpert(helper);
            if (____assignmentToggles == null) return;
            foreach (var t in ____assignmentToggles)
            {
                var toggle = t != null ? t.GetComponent<Toggle>() : null;
                if (toggle == null) continue;
                if (expert)
                {
                    if (toggle.group != null)
                    {
                        OriginalGroups.Remove(toggle);
                        OriginalGroups.Add(toggle, toggle.group);
                        toggle.group = null;
                    }
                    toggle.SetIsOnWithoutNotify(Tiers.Has(helper, t!.AssignmentType));
                }
                else if (toggle.group == null && OriginalGroups.TryGetValue(toggle, out var group))
                {
                    toggle.group = group;
                }
            }
        }

        [HarmonyPrefix, HarmonyPatch("RefreshAssignmentToggles")]
        private static bool Refresh(HelperInfo ____helperInfo, List<ComputerHelperAssignmentToggle> ____assignmentToggles)
        {
            if (!Tiers.IsExpert(____helperInfo)) return true;
            if (____assignmentToggles != null)
                foreach (var t in ____assignmentToggles)
                    if (t != null) t.SetToggleWithoutNotify(Tiers.Has(____helperInfo, t.AssignmentType));
            ____helperInfo.IsActive = ____helperInfo.AssignmentType != 0;
            return false;
        }

        [HarmonyPrefix, HarmonyPatch(nameof(ComputerHelperHiredPanel.AssignHelperFromToggle))]
        private static bool Assign(bool isOn, HelperAssignmentType assignmentType, HelperInfo ____helperInfo,
                                   List<ComputerHelperAssignmentToggle> ____assignmentToggles, SignalBus ____signalBus)
        {
            var h = ____helperInfo;
            if (!Tiers.IsExpert(h)) return true;

            int bit = Tiers.Bit(assignmentType);
            h.AssignmentType = isOn ? (h.AssignmentType | bit) : (h.AssignmentType & ~bit);
            h.IsActive = h.AssignmentType != 0;
            Refresh(h, ____assignmentToggles);
            ____signalBus?.Fire(new HelperAssigmentChangedEvent { Helper = h });
            if (isOn && bit != 0) Text.NotifyAssignment(____signalBus, h);
            return false;
        }
    }
}
