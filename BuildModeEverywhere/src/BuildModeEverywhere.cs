using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace BuildModeEverywhere
{
    [BepInPlugin("com.dawidggs.buildmodeeverywhere", "Build Mode Everywhere", "0.1")]
    public class BuildModeEverywhere : BaseUnityPlugin
    {
        private static ManualLogSource _log;
        private static SetBuildModeState _buildModeSetter;

        private void Awake()
        {
            _log = Logger;
            new Harmony("com.dawidggs.buildmodeeverywhere").PatchAll();
            _log.LogInfo("Build Mode Everywhere loaded. Press F7 to enter Build Mode.");
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F7))
                TryEnterBuildMode();
        }

        private static void TryEnterBuildMode()
        {
            if (_buildModeSetter == null)
                _buildModeSetter = FindObjectOfType<SetBuildModeState>();

            if (_buildModeSetter == null)
            {
                _log.LogError("SetBuildModeState not found in scene.");
                return;
            }

            _buildModeSetter.SetState(BuildModeState.Buildings);
            _log.LogInfo("Build Mode activated.");
        }
    }
}