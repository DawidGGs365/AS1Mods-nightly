using BepInEx.Logging;

namespace UnofficialUpdate.Frameworks.NativeModUI
{
    /// <summary>
    /// Built-in settings framework (NativeModUI's source, embedded): adds a "Mods" tab to the game's Settings menu for every page
    /// registered via <see cref="ModSettings"/>. When the standalone NativeModUI.dll is also installed (other mods ship against it),
    /// <see cref="NatUiBridge"/> hands our pages to it instead, so there is only ever one Mods tab.
    /// </summary>
    internal static class Framework
    {
        /// <summary>Plugin GUID of the standalone NativeModUI.dll, used to find it at run time.</summary>
        internal const string StandaloneGuid = "com.dawidggs.nativemodui";

        internal static ManualLogSource Log => Plugin.Log;
    }
}
