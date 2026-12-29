using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnofficialUpdate.Frameworks.NativeModUI;

namespace UnofficialUpdate
{
    /// <summary>
    /// All of the author's Animal Shelter mods in one plugin, configurable in one "Extras" section of Settings -> Mods (NativeModUI).
    /// The Mods tab is the embedded NativeModUI framework (src/Frameworks/NativeModUI). Optional functions check their switch when they run, so there is nothing to patch or unpatch at runtime.
    /// </summary>
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    // The framework is built in. A standalone NativeModUI.dll (other mods use it) is optional: it loads first, and our pages go
    // into its Mods tab (NatUiBridge), so the game gets one Mods tab instead of two.
    [BepInDependency(Framework.StandaloneGuid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log = null!;

        private void Awake()
        {
            Log = Logger;
            Cfg.Bind(Config);

            // One class at a time: a patch that no longer fits the game must not take the others down with it.
            var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            int failed = 0;
            foreach (var type in typeof(Plugin).Assembly.GetTypes())
            {
                if (type.GetCustomAttributes(typeof(HarmonyPatch), false).Length == 0) continue;
                try { harmony.PatchAll(type); }
                catch (Exception ex) { failed++; Log.LogError($"Patch class {type.FullName} failed and was skipped: {ex}"); }
            }

            ModMenu.Register();

            // One Mods tab: with a standalone NativeModUI installed, our pages go into its tab.
            try { NatUiBridge.TryForward(); }
            catch (Exception e) { Log.LogError("Couldn't add the settings to the standalone NativeModUI's Mods tab, showing them in our own tab: " + e.Message); }

            Log.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded.");
        }
    }
}
