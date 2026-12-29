using System;
using HarmonyLib;
using TMPro;
using UnityEngine;
using Zenject;

namespace UnofficialUpdate.Modules.SaveTools
{
    /// <summary>
    /// Pause menu "Exit to main menu" / "Exit game". From Assembly-CSharp, the originals are:
    ///   ExitToMainMenu() / ExitGame() => signalBus.Fire(new CreateNotificationEvent { TitleKey = AskLeaveGameTitle,
    ///     NotificationKey = AskLeaveGame (or AskLeaveGameTutorial), PositiveAction = ExitToMenu / ExitGameToSystem })
    /// We fire the same dialog with our text, save on "OK", then run the game's own exit action.
    /// If the save fails, the game's original "progress will be lost" dialog is shown so quitting stays the player's call.
    /// The dialog only takes I2 terms, so custom texts go in as marker keys that <see cref="Patch_DialogText"/> replaces.
    /// </summary>
    [HarmonyPatch(typeof(PauseMenu))]
    internal static class Patch_Quit
    {
        internal const string Marker = "AutoSaveTools/";
        internal const string QuitText = Marker + "All changes will be saved automatically.";
        internal const string FailedTitle = Marker + "Couldn't save the game";

        [HarmonyPrefix, HarmonyPatch(nameof(PauseMenu.ExitToMainMenu))]
        private static bool ExitToMainMenu(PauseMenu __instance, SignalBus ____signalBus, GameplaySettings ____gameplaySettings)
            => Ask(__instance, ____signalBus, ____gameplaySettings, "ExitToMenu");

        [HarmonyPrefix, HarmonyPatch(nameof(PauseMenu.ExitGame))]
        private static bool ExitGame(PauseMenu __instance, SignalBus ____signalBus, GameplaySettings ____gameplaySettings)
            => Ask(__instance, ____signalBus, ____gameplaySettings, "ExitGameToSystem");

        private static bool Ask(PauseMenu menu, SignalBus bus, GameplaySettings settings, string exitMethod)
        {
            if (!Cfg.SaveOnQuit.Value || bus == null) return true;
            try
            {
                var exit = AccessTools.MethodDelegate<Action>(AccessTools.Method(typeof(PauseMenu), exitMethod), menu);
                string lostText = settings != null && settings.DuringTutorial ? Keys.AskLeaveGameTutorial : Keys.AskLeaveGame;
                bus.Fire(new CreateNotificationEvent
                {
                    TitleKey = Keys.AskLeaveGameTitle,
                    NotificationKey = QuitText,
                    PositiveAction = () => SaveAndExit(bus, exit, lostText),
                });
                return false;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Quit dialog patch failed, using the game's dialog: {ex}");
                return true;
            }
        }

        private static void SaveAndExit(SignalBus bus, Action exit, string lostText)
        {
            if (Saver.Save(out var why))
            {
                Plugin.Log.LogDebug("Saved before quitting.");
                exit();
                return;
            }
            Plugin.Log.LogWarning($"Save before quitting failed ({why}) - asking whether to quit anyway.");
            bus.Fire(new CreateNotificationEvent
            {
                TitleKey = FailedTitle,
                NotificationKey = lostText,   // the game's own "are you sure / progress will be lost" text
                PositiveAction = exit,
            });
        }
    }

    /// <summary>Shows our marker keys as plain text in the game's dialog (and stops I2 from overwriting them).</summary>
    [HarmonyPatch(typeof(Notification), nameof(Notification.SetNotificationTranslations))]
    internal static class Patch_DialogText
    {
        private static void Postfix(Notification __instance, string notificationKey, string titleKey,
                                    TextMeshProUGUI ____notificationText, TextMeshProUGUI ____title)
        {
            Replace(notificationKey, ____notificationText);
            Replace(titleKey, ____title);
        }

        private static void Replace(string key, TextMeshProUGUI text)
        {
            if (text == null || key == null || !key.StartsWith(Patch_Quit.Marker, StringComparison.Ordinal)) return;
            foreach (var b in text.GetComponents<Behaviour>())
            {
                var ns = b.GetType().Namespace ?? "";
                if (ns.StartsWith("I2")) b.enabled = false;   // Localize + LocalizationParamsManager
            }
            text.text = Loc.T(key.Substring(Patch_Quit.Marker.Length));
        }
    }
}
