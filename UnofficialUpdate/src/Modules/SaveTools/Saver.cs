using System;
using System.IO;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UnofficialUpdate.Modules.SaveTools
{
    /// <summary>
    /// Saves through the game's own AutoSave.SaveGame (it already handles the main / park / horse-riding scenes,
    /// the BlockedSave lock and the "Game saved" popup). The file name is set by <see cref="Patch_AutoSaveName"/>.
    /// SaveGame returns nothing, so success = the target file was (re)written.
    /// </summary>
    internal static class Saver
    {
        private static readonly AccessTools.FieldRef<AutoSave, GameplaySettings> GameplaySettingsRef =
            AccessTools.FieldRefAccess<AutoSave, GameplaySettings>("_gamePlaySettings");
        private static readonly Action<AutoSave> SaveGame =
            AccessTools.MethodDelegate<Action<AutoSave>>(AccessTools.Method(typeof(AutoSave), "SaveGame"));

        private static AutoSave? _auto;

        private static AutoSave? Auto
        {
            get
            {
                if (_auto == null) _auto = Object.FindObjectOfType<AutoSave>();   // one per gameplay scene
                return _auto;
            }
        }

        public static bool InGame => Auto != null;

        public static string FilePath(string name) => Path.Combine(Application.persistentDataPath, "Saves", name + ".smile");

        public static bool Save(out string why)
        {
            why = "";
            var auto = Auto;
            if (auto == null) { why = "no game loaded"; return false; }
            var settings = GameplaySettingsRef(auto);
            if (settings?.BlockedSave != null && settings.BlockedSave.Locked)
            {
                why = "can't save right now";
                Plugin.Log.LogDebug($"Save skipped: blocked by the game ({settings.BlockedSave.GetReason()}).");
                return false;
            }

            string name = SaveSlot.Target;
            string path = FilePath(name);
            DateTime before = File.Exists(path) ? File.GetLastWriteTimeUtc(path) : DateTime.MinValue;
            try { SaveGame(auto); }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Save failed: {ex}");
                why = "failed - see log";
                return false;
            }
            bool ok = File.Exists(path) && File.GetLastWriteTimeUtc(path) > before;
            if (ok) Plugin.Log.LogDebug($"Saved to '{name}' ({path}).");
            else { Plugin.Log.LogWarning($"Save to '{name}' didn't write the file ({path})."); why = "failed - see log"; }
            return ok;
        }
    }

    /// <summary>Every autosave (timer, quit, "Save game now") writes to <see cref="SaveSlot.Target"/>.</summary>
    [HarmonyPatch(typeof(AutoSave), "SaveGame")]
    internal static class Patch_AutoSaveName
    {
        private static void Prefix(ref string ____autoSaveFileName)
        {
            ____autoSaveFileName = SaveSlot.Target;
        }
    }

    /// <summary>"Show save popup" off: drop the game's "Game saved" HUD popups (other notifications stay).</summary>
    [HarmonyPatch(typeof(HUDNotifications), "ReceiveNotification")]
    internal static class Patch_SavePopup
    {
        private static bool Prefix(SendNotificationEvent myEvent)
            => Cfg.ShowSaveNotification.Value
               || myEvent?.NotificationInfo == null
               || myEvent.NotificationInfo.TranslationKey != Keys.GameSaved;
    }
}
