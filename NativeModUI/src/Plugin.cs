using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace NativeModUI
{
    /// <summary>Framework plugin: adds a "Mods" tab to the game's Settings menu for every mod registered via <see cref="ModSettings"/>.</summary>
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        /// <summary>Use this in <c>[BepInDependency(NativeModUI.Plugin.Guid)]</c>.</summary>
        public const string Guid = MyPluginInfo.PLUGIN_GUID;
        public const string Version = MyPluginInfo.PLUGIN_VERSION;

        internal static ManualLogSource Log = null!;

        private void Awake()
        {
            Log = Logger;
            new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll(typeof(MenuInjector));
            Log.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded.");
        }
    }
}
