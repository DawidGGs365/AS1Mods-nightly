#nullable disable
using HarmonyLib;

namespace UnofficialUpdate.Modules.DlcTweaks
{
    /// <summary>
    /// Ported from DLC Unlocker. Non-seasonal DLCs: all, or the comma separated list (neither = untouched).
    /// Seasonal DLCs: "Default" leaves them to the game, "None" blocks them all, otherwise only the one chosen in the Mods tab is active.
    /// The game reads DLC ownership at startup, so changes here apply after restarting the game.
    /// </summary>
    internal static class DlcUnlocker
    {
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
                    if (SeasonalIsDefault) return true;   // "Default": the game decides

                    string activeSeasonal = Cfg.DlcSeasonal.Value;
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
                    Plugin.Log.LogInfo($"Unlocking DLC: {dlc.DLCName}");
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
                string activeSeasonal = Cfg.DlcSeasonal.Value;
                bool hasActiveSeasonalSetting = !string.IsNullOrEmpty(activeSeasonal) && activeSeasonal != "None";

                int unlockedCount = 0;
                int disabledSeasonalCount = 0;

                foreach (var dlc in dlcs)
                {
                    bool isSeasonalDLC = System.Array.Exists(seasonalDLCs, seasonal => seasonal == dlc.DLCName);

                    // Force disable seasonal DLCs that aren't the active one
                    if (isSeasonalDLC && SeasonalIsDefault) continue;   // "Default": leave seasonal DLCs alone

                    if (isSeasonalDLC)
                    {
                        bool isTheActiveSeasonalDLC = hasActiveSeasonalSetting &&
                            activeSeasonal.Equals(dlc.DLCName.ToString(), System.StringComparison.OrdinalIgnoreCase);

                        if (!isTheActiveSeasonalDLC && dlc.Available)
                        {
                            // This seasonal DLC is active but shouldn't be - disable it
                            dlc.ChangeAvailableness(false);
                            Plugin.Log.LogWarning($"Disabled currently active seasonal DLC: {dlc.DLCName}");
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
                    Plugin.Log.LogInfo($"Disabled {disabledSeasonalCount} conflicting seasonal DLC(s)");

                if (unlockedCount > 0)
                    Plugin.Log.LogInfo($"Enabled {unlockedCount} DLC(s)");
            }
        }

        /// <summary>"Default" in the seasonal dropdown: the unlocker does nothing for seasonal DLCs.</summary>
        private static bool SeasonalIsDefault =>
            string.Equals(Cfg.DlcSeasonal.Value, "Default", System.StringComparison.OrdinalIgnoreCase);

        private static bool ShouldUnlockDLC(DLCName dlcName)
        {
            if (dlcName == DLCName.None || dlcName == DLCName.Random)
                return false;

            var seasonalDLCs = new[] { DLCName.Valentine, DLCName.NewYear, DLCName.Halloween, DLCName.Christmas, DLCName.Chinese, DLCName.HomelessAnimals };
            bool isSeasonalDLC = System.Array.Exists(seasonalDLCs, seasonal => seasonal == dlcName);

            // Check active seasonal DLC setting - this is the ONLY way to unlock seasonal DLCs
            string activeSeasonal = Cfg.DlcSeasonal.Value;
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
            if (Cfg.DlcUnlockAll.Value)
                return true;

            // Check specific list - only for non-seasonal DLCs
            string[] specificDLCs = Cfg.DlcSpecific.Value.Split(',');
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
