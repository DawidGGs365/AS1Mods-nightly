using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace UnofficialUpdate.Modules.MenuAdBlocker
{
    /// <summary>
    /// Main menu canvas (scene "Main Menu", object with MainMenuUI):
    ///   "DLCs"       - the three DLC store cards (Vet Clinic, Horse Shelter, Puppies and Kittens), each opening a Steam page
    ///   "Game Promo" - the "Available now!" banner for the other game (GamePromoButton.OnButtonClick opens a link)
    /// Both are hidden while the switch is on, and put back as they were when it is switched off.
    /// The small owned-DLC icons under the logo ("DLC Icons Panel") are not ads and stay.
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
                if (t == null) { Plugin.Log.LogWarning($"Main menu object '{name}' not found."); continue; }
                keeper.Add(t.gameObject);
            }
        }
    }

    /// <summary>Menu animations may switch the banners back on, so keep them off while the menu is open and the switch is on.</summary>
    internal sealed class KeepHidden : MonoBehaviour
    {
        private readonly List<GameObject> _objects = new List<GameObject>();
        private readonly List<bool> _wasActive = new List<bool>();

        public void Add(GameObject go)
        {
            _objects.Add(go);
            _wasActive.Add(go.activeSelf);
            if (Cfg.HideMenuAds.Value) go.SetActive(false);
        }

        private void OnEnable() => Cfg.HideMenuAds.SettingChanged += OnSettingChanged;
        private void OnDisable() => Cfg.HideMenuAds.SettingChanged -= OnSettingChanged;

        /// <summary>Fires when the player presses Apply in the Mods tab (works from the main menu's settings).</summary>
        private void OnSettingChanged(object sender, System.EventArgs e)
        {
            bool hide = Cfg.HideMenuAds.Value;
            for (int i = 0; i < _objects.Count; i++)
                if (_objects[i] != null) _objects[i].SetActive(hide ? false : _wasActive[i]);
        }

        private void LateUpdate()
        {
            if (!Cfg.HideMenuAds.Value) return;
            for (int i = 0; i < _objects.Count; i++)
                if (_objects[i] != null && _objects[i].activeSelf) _objects[i].SetActive(false);
        }
    }
}
