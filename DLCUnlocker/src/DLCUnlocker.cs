using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System.Collections.Generic;

namespace DLCUnlocker
{
    [BepInPlugin("com.dawidggs.dlcunlocker", "DLC Unlocker", "1.0")]
    [BepInDependency(NativeModUI.Plugin.Guid)]
    public class DLCUnlockerPlugin : BaseUnityPlugin
    {
        internal static ManualLogSource logger;
        internal static ConfigEntry<bool> unlockAllDLCs;
        internal static ConfigEntry<string> specificDLCsToUnlock;
        internal static ConfigEntry<string> activeSeasonalDLC;

        internal static readonly DLCName[] seasonalDLCs =
        {
            DLCName.Valentine,
            DLCName.NewYear,
            DLCName.Halloween,
            DLCName.Christmas,
            DLCName.Chinese,
            DLCName.HomelessAnimals
        };

        private void Awake()
        {
            logger = Logger;

            // Configuration
            UIPlug.Init(Config);
            logger.LogInfo($"DLC Unlocker v0.1 loaded");

            // Apply Harmony patches
            var harmony = new Harmony("com.dawidggs.dlcunlocker");
            harmony.PatchAll();
        }

        internal static bool ShouldUnlockDLC(DLCName dlcName)
        {
            if (dlcName == DLCName.None || dlcName == DLCName.Random)
                return false;

            bool isSeasonalDLC = System.Array.Exists(
                seasonalDLCs,
                seasonal => seasonal == dlcName
            );

            // Check active seasonal DLC setting - this is the ONLY way to unlock seasonal DLCs
            string activeSeasonal = activeSeasonalDLC.Value;
            if (!string.IsNullOrEmpty(activeSeasonal) &&
                activeSeasonal != "None" &&
                activeSeasonal != "Default")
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
