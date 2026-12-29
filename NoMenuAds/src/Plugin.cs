using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace NoMenuAds
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class NoMenuAdsPlugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log = null!;

        private void Awake()
        {
            Log = Logger;
            new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();
            Log.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded.");
        }
    }

    /// <summary>
    /// Main menu canvas (scene "Main Menu", object with MainMenuUI):
    ///   "DLCs"       - the three DLC store cards (Vet Clinic, Horse Shelter, Puppies and Kittens), each opening a Steam page
    ///   "Game Promo" - the "Available now!" banner for the other game (GamePromoButton.OnButtonClick opens a link)
    /// Both are hidden. The small owned-DLC icons under the logo ("DLC Icons Panel") are not ads and stay.
    /// </summary>
    [HarmonyPatch(typeof(MainMenuUI), "Start")]
    internal static class Patch_MainMenu
    {
        private static readonly string[] Ads = { "DLCs", "Game Promo" };

        private static void Postfix(MainMenuUI __instance)
        {
            var keeper = __instance.gameObject.AddComponent<KeepHidden>();
            foreach (var name in Ads)
            {
                var t = __instance.transform.Find(name);
                if (t == null) { NoMenuAdsPlugin.Log.LogWarning($"Main menu object '{name}' not found."); continue; }
                keeper.Add(t.gameObject);
            }
        }
    }

    /// <summary>Menu animations may switch the banners back on, so keep them off while the menu is open.</summary>
    internal sealed class KeepHidden : MonoBehaviour
    {
        private readonly System.Collections.Generic.List<GameObject> _objects = new System.Collections.Generic.List<GameObject>();

        public void Add(GameObject go)
        {
            _objects.Add(go);
            go.SetActive(false);
        }

        private void LateUpdate()
        {
            for (int i = 0; i < _objects.Count; i++)
                if (_objects[i] != null && _objects[i].activeSelf) _objects[i].SetActive(false);
        }
    }
}
