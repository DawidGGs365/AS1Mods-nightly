using HarmonyLib;

namespace DLCUnlocker
{
    [HarmonyPatch(typeof(DLCManager), "DLCAvailableOnSteam")]
    public class DLCAvailableOnSteamPatch
    {
        static bool Prefix(DLC dlc, ref bool __result)
        {
            if (dlc.BuiltIn)
                return true;

            bool isSeasonalDLC = System.Array.Exists(
                DLCUnlockerPlugin.seasonalDLCs,
                seasonal => seasonal == dlc.DLCName
            );

            // Default lets the game handle seasonal DLCs
            if (isSeasonalDLC &&
                DLCUnlockerPlugin.activeSeasonalDLC.Value == "Default")
            {
                return true;
            }

            // If this is a seasonal DLC, check if it's the active one
            if (isSeasonalDLC)
            {
                string activeSeasonal = DLCUnlockerPlugin.activeSeasonalDLC.Value;

                bool isTheActiveSeasonalDLC =
                    !string.IsNullOrEmpty(activeSeasonal) &&
                    activeSeasonal != "None" &&
                    activeSeasonal.Equals(
                        dlc.DLCName.ToString(),
                        System.StringComparison.OrdinalIgnoreCase
                    );

                if (!isTheActiveSeasonalDLC)
                {
                    __result = false;
                    return false;
                }
            }

            if (DLCUnlockerPlugin.ShouldUnlockDLC(dlc.DLCName))
            {
                DLCUnlockerPlugin.logger.LogInfo(
                    $"Unlocking DLC: {dlc.DLCName}"
                );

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

            if (dlcs == null)
                return;

            string activeSeasonal = DLCUnlockerPlugin.activeSeasonalDLC.Value;

            bool hasActiveSeasonalSetting =
                !string.IsNullOrEmpty(activeSeasonal) &&
                activeSeasonal != "None" &&
                activeSeasonal != "Default";

            int unlockedCount = 0;
            int disabledSeasonalCount = 0;

            foreach (var dlc in dlcs)
            {
                bool isSeasonalDLC = System.Array.Exists(
                    DLCUnlockerPlugin.seasonalDLCs,
                    seasonal => seasonal == dlc.DLCName
                );

                // Force disable seasonal DLCs that aren't the active one
                if (isSeasonalDLC && activeSeasonal != "Default")
                {
                    bool isTheActiveSeasonalDLC =
                        hasActiveSeasonalSetting &&
                        activeSeasonal.Equals(
                            dlc.DLCName.ToString(),
                            System.StringComparison.OrdinalIgnoreCase
                        );

                    if (!isTheActiveSeasonalDLC && dlc.Available)
                    {
                        dlc.ChangeAvailableness(false);

                        DLCUnlockerPlugin.logger.LogWarning(
                            $"Disabled currently active seasonal DLC: {dlc.DLCName}"
                        );

                        disabledSeasonalCount++;
                    }
                }

                // Enable DLCs that should be unlocked
                if (dlc.BuiltIn || dlc.Available)
                    continue;

                if (DLCUnlockerPlugin.ShouldUnlockDLC(dlc.DLCName))
                {
                    dlc.ChangeAvailableness(true);
                    unlockedCount++;
                }
            }

            if (disabledSeasonalCount > 0)
            {
                DLCUnlockerPlugin.logger.LogInfo(
                    $"Disabled {disabledSeasonalCount} conflicting seasonal DLC(s)"
                );
            }

            if (unlockedCount > 0)
            {
                DLCUnlockerPlugin.logger.LogInfo(
                    $"Enabled {unlockedCount} DLC(s)"
                );
            }
        }
    }
}
