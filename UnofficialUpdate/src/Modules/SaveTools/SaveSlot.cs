using System;
using System.IO;
using HarmonyLib;
using UnityEngine;

namespace UnofficialUpdate.Modules.SaveTools
{
    /// <summary>
    /// Remembers which save file is "current", so autosaves can write back to it instead of a fixed name.
    /// From Assembly-CSharp:
    ///   SaveLoadGamePanel.LoadGameButton -> SetupLoadFilePath(path) + scene load; OnStartGame -> LoadGameOnStart()
    ///     (reads FilePathToloadOnStart) -> CleanSavePath(gameIsLoaded: true), so the game forgets the path right away.
    ///   Park / horse riding scene changes pass the data in memory (SetupSaveDataToLoad): same save, keep it.
    ///   New game: IsGameSaved() false, LoadGameOnStart isn't called; menus call CleanSavePath() (gameIsLoaded false).
    ///   SaveLoadGamePanel.SaveGame (Save window) writes _inputFileName.text: a manual save becomes current.
    ///   PauseMenu.SaveToLastLoadedFile -> SaveDataGameToLastLoaded writes FilePathToloadOnStart.
    /// </summary>
    internal static class SaveSlot
    {
        /// <summary>Name (no extension) of the loaded / last manually saved file, or null.</summary>
        public static string? Current { get; private set; }

        /// <summary>The file autosaves write to.</summary>
        public static string Target =>
            Cfg.SyncSaveName.Value && !string.IsNullOrEmpty(Current) ? Current! : Cfg.SaveName.Value;

        private static void Set(string? name, string how)
        {
            if (name == Current) return;
            Current = name;
            Plugin.Log.LogDebug($"{how}: current save is {(name == null ? "none (new game)" : $"'{name}'")}.");
        }

        /// <summary>File name without extension; a backup ("X_copy" in SavesBackup) counts as its main save.</summary>
        private static string? FromPath(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            string name = Path.GetFileNameWithoutExtension(path!);
            string? dir = Path.GetFileName(Path.GetDirectoryName(path!) ?? "");
            if (dir == "SavesBackup" && name.EndsWith("_copy", StringComparison.Ordinal)) name = name.Substring(0, name.Length - 5);
            return name.Length == 0 ? null : name;
        }

        [HarmonyPatch(typeof(SaveLoadGameManager), nameof(SaveLoadGameManager.LoadGameOnStart))]
        private static class LoadPatch
        {
            private static void Prefix(SaveLoadGameManager __instance, SaveData ____saveDataToLoad)
            {
                if (____saveDataToLoad != null) return;   // park / horse riding transition: same save
                Set(FromPath(__instance.FilePathToloadOnStart), "Loading save");
            }
        }

        [HarmonyPatch(typeof(SaveLoadGameManager), nameof(SaveLoadGameManager.CleanSavePath))]
        private static class CleanPatch
        {
            private static void Prefix(bool gameIsLoaded)
            {
                if (!gameIsLoaded) Set(null, "Left the game");
            }
        }

        [HarmonyPatch(typeof(SaveLoadGamePanel), "SaveGame")]
        private static class ManualSavePatch
        {
            private static void Prefix(TMPro.TMP_InputField ____inputFileName)
            {
                var name = ____inputFileName != null ? ____inputFileName.text?.Trim() : null;
                if (!string.IsNullOrEmpty(name)) Set(name, "Saved from the Save window");
            }
        }

        [HarmonyPatch(typeof(SaveLoadGameManager), nameof(SaveLoadGameManager.SaveDataGameToLastLoaded))]
        private static class SaveToLastPatch
        {
            private static void Prefix(SaveLoadGameManager __instance)
            {
                var name = FromPath(__instance.FilePathToloadOnStart);
                if (name != null) Set(name, "Saved to the last loaded file");
            }
        }
    }
}
