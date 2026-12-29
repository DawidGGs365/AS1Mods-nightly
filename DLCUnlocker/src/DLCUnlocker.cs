using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System.Collections.Generic;

namespace DLCUnlocker
{
    [BepInPlugin("com.dawidggs.dlcunlocker", "DLC Unlocker", "1.0")]
    public class DLCUnlockerPlugin : BaseUnityPlugin
    {
        private static ManualLogSource logger;
        private static ConfigEntry<bool> unlockAllDLCs;
        private static ConfigEntry<string> specificDLCsToUnlock;
        private static ConfigEntry<string> activeSeasonalDLC;

        private void Awake()
        {
            logger = Logger;

            // Configuration
            unlockAllDLCs = Config.Bind("General", "UnlockAllDLCs", true,
                "If true, unlocks all NON-SEASONAL DLCs. Seasonal DLCs must be enabled via ActiveSeasonalDLC setting.");

            specificDLCsToUnlock = Config.Bind("General", "SpecificDLCs", "",
                "Comma-separated list of NON-SEASONAL DLC names to unlock. Available: Photographer, DogsCatsTextures, KittensAndPuppies, Horses, FreeDLC, VetDLC. " +
                "For seasonal DLCs, use ActiveSeasonalDLC setting instead.");

            activeSeasonalDLC = Config.Bind("General", "ActiveSeasonalDLC", "None",
                "Set ONE seasonal DLC to activate. Options: None, Valentine, NewYear, Halloween, Christmas, Chinese, HomelessAnimals. Set to 'None' to use SpecificDLCs list.");

            logger.LogInfo($"DLC Unlocker v0.1 loaded");

            // Apply Harmony patches
            var harmony = new Harmony("com.dawidggs.dlcunlocker");
            harmony.PatchAll();
        }

        [HarmonyPatch(typeof(DLCManager), "DLCAvailableOnSteam")]
        public class DLCAvailableOnSteamPatch
        {
            static bool Prefix(DLC dlc, ref bool __result)
            {
                if (dlc.BuiltIn)
                    return true;

                // Check if this is a seasonal DLC
                var seasonalDLCs = new[] { DLCName.Valentine, DLCName.NewYear, DLCName.Halloween, DLCName.Christmas, DLCName.Chinese, DLCName.HomelessAnimals };
                bool isSeasonalDLC = System.Array.Exists(seasonalDLCs, seasonal => seasonal == dlc.DLCName);

                // If this is a seasonal DLC, check if it's the active one
                if (isSeasonalDLC)
                {
                    string activeSeasonal = activeSeasonalDLC.Value;
                    bool isTheActiveSeasonalDLC = !string.IsNullOrEmpty(activeSeasonal) &&
                        activeSeasonal != "None" &&
                        activeSeasonal.Equals(dlc.DLCName.ToString(), System.StringComparison.OrdinalIgnoreCase);

                    if (!isTheActiveSeasonalDLC)
                    {
                        // Block this seasonal DLC - it's not the active one
                        __result = false;
                        return false;
                    }
                }

                if (ShouldUnlockDLC(dlc.DLCName))
                {
                    logger.LogInfo($"Unlocking DLC: {dlc.DLCName}");
                    __result = true;
                    return false;
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(DLCManager), "CheckAvailableDLC")]
        public class CheckAvailableDLCPatch
        {
            static void Postfix(DLCManager __instance)
            {
                var dlcsField = AccessTools.Field(typeof(DLCManager), "DLCs");
                DLC[] dlcs = (DLC[])dlcsField.GetValue(__instance);

                if (dlcs == null) return;

                var seasonalDLCs = new[] { DLCName.Valentine, DLCName.NewYear, DLCName.Halloween, DLCName.Christmas, DLCName.Chinese, DLCName.HomelessAnimals };
                string activeSeasonal = activeSeasonalDLC.Value;
                bool hasActiveSeasonalSetting = !string.IsNullOrEmpty(activeSeasonal) && activeSeasonal != "None";

                int unlockedCount = 0;
                int disabledSeasonalCount = 0;

                foreach (var dlc in dlcs)
                {
                    bool isSeasonalDLC = System.Array.Exists(seasonalDLCs, seasonal => seasonal == dlc.DLCName);

                    // Force disable seasonal DLCs that aren't the active one
                    if (isSeasonalDLC)
                    {
                        bool isTheActiveSeasonalDLC = hasActiveSeasonalSetting &&
                            activeSeasonal.Equals(dlc.DLCName.ToString(), System.StringComparison.OrdinalIgnoreCase);

                        if (!isTheActiveSeasonalDLC && dlc.Available)
                        {
                            // This seasonal DLC is active but shouldn't be - disable it
                            dlc.ChangeAvailableness(false);
                            logger.LogWarning($"Disabled currently active seasonal DLC: {dlc.DLCName}");
                            disabledSeasonalCount++;
                        }
                    }

                    // Enable DLCs that should be unlocked
                    if (dlc.BuiltIn || dlc.Available)
                        continue;

                    if (ShouldUnlockDLC(dlc.DLCName))
                    {
                        dlc.ChangeAvailableness(true);
                        unlockedCount++;
                    }
                }

                if (disabledSeasonalCount > 0)
                    logger.LogInfo($"Disabled {disabledSeasonalCount} conflicting seasonal DLC(s)");

                if (unlockedCount > 0)
                    logger.LogInfo($"Enabled {unlockedCount} DLC(s)");
            }
        }

        private static bool ShouldUnlockDLC(DLCName dlcName)
        {
            if (dlcName == DLCName.None || dlcName == DLCName.Random)
                return false;

            var seasonalDLCs = new[] { DLCName.Valentine, DLCName.NewYear, DLCName.Halloween, DLCName.Christmas, DLCName.Chinese, DLCName.HomelessAnimals };
            bool isSeasonalDLC = System.Array.Exists(seasonalDLCs, seasonal => seasonal == dlcName);

            // Check active seasonal DLC setting - this is the ONLY way to unlock seasonal DLCs
            string activeSeasonal = activeSeasonalDLC.Value;
            if (!string.IsNullOrEmpty(activeSeasonal) && activeSeasonal != "None")
            {
                if (isSeasonalDLC)
                {
                    return activeSeasonal.Equals(dlcName.ToString(), System.StringComparison.OrdinalIgnoreCase);
                }
            }

            // Seasonal DLCs can ONLY be unlocked via ActiveSeasonalDLC setting
            if (isSeasonalDLC)
                return false;

            // Unlock all mode - only affects non-seasonal DLCs
            if (unlockAllDLCs.Value)
                return true;

            // Check specific list - only for non-seasonal DLCs
            string[] specificDLCs = specificDLCsToUnlock.Value.Split(',');
            string dlcNameStr = dlcName.ToString();

            foreach (string specificDLC in specificDLCs)
            {
                if (specificDLC.Trim().Equals(dlcNameStr, System.StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }
    }
}