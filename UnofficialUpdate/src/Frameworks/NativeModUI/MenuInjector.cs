using System;
using System.Collections.Generic;
using HarmonyLib;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using Object = UnityEngine.Object;
using GameSettings = global::Settings;

namespace UnofficialUpdate.Frameworks.NativeModUI
{
    /// <summary>
    /// Injects the "Mods" tab into every <c>Settings</c> menu (the main menu and each gameplay scene have one).
    ///
    /// Game internals (Assembly-CSharp + level1 prefab, see CLAUDE.md):
    ///   Settings is one hard-coded MonoBehaviour; its tabs are plain prefab wiring: each "Menu buttons/*" Button
    ///   has persistent onClick calls GameObject.SetActive(true/false) on every "Content *" page.
    ///   Bottom bar: Cancel -> Settings.Cancel + RefreshChanges, Default -> "Are you sure?" -> Settings.SetDefaultSettings,
    ///   Apply -> GameplayCustomizationWindow.Save + Settings.ApplyChanges + close animation. Escape -> Settings.Cancel.
    ///   => our page hooks those Settings methods, so the game's own Apply/Cancel/Default drive the Mods rows too.
    /// </summary>
    [HarmonyPatch]
    internal static class MenuInjector
    {
        private const string TabLabel = "Mods";
        private const string PageName = "Content Mods";
        private static readonly List<ModsTab> Tabs = new();

        [HarmonyPostfix, HarmonyPatch(typeof(GameSettings), nameof(GameSettings.Initialize))]
        private static void Initialize_Postfix(GameSettings __instance) => TryInject(__instance);

        [HarmonyPostfix, HarmonyPatch(typeof(GameSettings), nameof(GameSettings.Open))]
        private static void Open_Postfix(GameSettings __instance)
        {
            TryInject(__instance);   // fallback if Initialize wasn't reached
            ForMenu(__instance, t => t.OnOpen());
        }

        [HarmonyPostfix, HarmonyPatch(typeof(GameSettings), nameof(GameSettings.RefreshChanges))]
        private static void RefreshChanges_Postfix(GameSettings __instance) => ForMenu(__instance, t => t.Revert(clearNotes: true));

        [HarmonyPostfix, HarmonyPatch(typeof(GameSettings), nameof(GameSettings.SetDefaultSettings))]
        private static void SetDefaultSettings_Postfix(GameSettings __instance) => ForMenu(__instance, t => t.ResetToDefaults());

        [HarmonyPostfix, HarmonyPatch(typeof(GameSettings), nameof(GameSettings.ApplyChanges))]
        private static void ApplyChanges_Postfix(GameSettings __instance) => ForMenu(__instance, t => t.Apply());

        private static void ForMenu(GameSettings menu, Action<ModsTab> act)
        {
            Tabs.RemoveAll(t => !t.Alive);
            foreach (var t in Tabs)
            {
                if (!ReferenceEquals(t.Menu, menu)) continue;
                try { act(t); }
                catch (Exception ex) { Framework.Log.LogError($"Mods tab: {ex}"); }
            }
        }

        private static void TryInject(GameSettings menu)
        {
            try
            {
                Tabs.RemoveAll(t => !t.Alive);
                if (ModSettings.Pages.Count == 0) return;   // nobody registered: leave the menu untouched
                if (NatUiBridge.Forwarded) return;           // the standalone NativeModUI shows our pages in its Mods tab
                foreach (var t in Tabs) if (ReferenceEquals(t.Menu, menu)) return;
                Inject(menu);
            }
            catch (Exception ex) { Framework.Log.LogError($"Mods tab injection failed (settings menu still works): {ex}"); }
        }

        private static void Inject(GameSettings menu)
        {
            // ---- locate the vanilla pieces ----
            Transform? bar = null;
            foreach (var tr in menu.GetComponentsInChildren<Transform>(true))
                if (tr.name == "Menu buttons" && tr.parent != null && UiUtil.Child(tr.parent, "Apply Button") != null) { bar = tr; break; }
            if (bar == null) { Framework.Log.LogWarning("Settings tab bar not found - Mods tab not added."); return; }
            var content = bar.parent;
            if (UiUtil.Child(content, PageName) != null) return;

            var srcButton = UiUtil.Child(bar, "Audio button") ?? (bar.childCount > 0 ? bar.GetChild(0) : null);
            var tabButtons = bar.GetComponentsInChildren<Button>(true);
            var pages = new List<GameObject>();
            if (srcButton != null)
            {
                var ev = srcButton.GetComponent<Button>().onClick;
                for (int i = 0; i < ev.GetPersistentEventCount(); i++)
                    if (ev.GetPersistentTarget(i) is GameObject g && !pages.Contains(g)) pages.Add(g);
            }

            var video = UiUtil.Child(content, "Content Video") ?? content;
            var access = UiUtil.Child(content, "Content Accesibility") ?? content;
            var srcPage = UiUtil.Child(content, "Content Accesibility");
            var srcTitle = srcPage != null ? FirstTitle(srcPage) : null;
            var src = new
            {
                Toggle = UiUtil.FindDeep(video, "Vsync"),
                Slider = UiUtil.FindDeep(video, "Drawing Shadows"),
                Dropdown = UiUtil.FindDeep(video, "Screen Mode"),
                Input = UiUtil.FindDeep(video, "FPS Limiter"),
                Button = UiUtil.FindDeep(access, "No interactive color"),
                SubHeader = UiUtil.FindDeep(access, "Cursor settings"),
            };
            if (srcButton == null || pages.Count == 0 || srcPage == null || srcTitle == null || src.Toggle == null || src.Slider == null
                || src.Dropdown == null || src.Input == null || src.Button == null || src.SubHeader == null)
            {
                Framework.Log.LogWarning($"Settings templates not found - Mods tab not added. (button={srcButton != null}, pages={pages.Count}, " +
                    $"page={srcPage != null}, title={srcTitle != null}, toggle={src.Toggle != null}, slider={src.Slider != null}, " +
                    $"dropdown={src.Dropdown != null}, input={src.Input != null}, button={src.Button != null}, header={src.SubHeader != null})");
                return;
            }

            var container = FindContainer(menu);
            if (container == null) Framework.Log.LogWarning("No Zenject container found: Mods tab works, but without hover cursor and click sounds.");

            // Clone under an inactive holder: the game scripts we strip never get Awake/OnEnable.
            var holder = new GameObject("NativeModUI_CloneHolder");
            holder.SetActive(false);
            try
            {
                // ---- page: the Accessibility scroll view with its rows removed ----
                var pageGO = Object.Instantiate(srcPage.gameObject, holder.transform);
                pageGO.name = PageName;
                UiUtil.StripGameScripts(pageGO, keepLocalize: false);
                var scroll = pageGO.GetComponent<ScrollRect>();
                var list = scroll != null && scroll.content != null ? scroll.content : FirstTitle(pageGO.transform)!.parent;
                for (int i = list.childCount - 1; i >= 0; i--) Object.DestroyImmediate(list.GetChild(i).gameObject);

                // ---- row templates: stripped clones kept under an inactive child of the page ----
                var tplRoot = new GameObject("NativeModUI Templates", typeof(RectTransform)).transform;
                tplRoot.SetParent(pageGO.transform, false);
                tplRoot.gameObject.SetActive(false);
                Transform Tpl(Transform s)
                {
                    var c = Object.Instantiate(s.gameObject, tplRoot);
                    c.name = s.name;
                    UiUtil.StripGameScripts(c, keepLocalize: false);
                    return c.transform;
                }
                var t = new Templates
                {
                    Title = Tpl(srcTitle),
                    SubHeader = Tpl(src.SubHeader),
                    Toggle = Tpl(src.Toggle),
                    Slider = Tpl(src.Slider),
                    Dropdown = Tpl(src.Dropdown),
                    Input = Tpl(src.Input),
                    Button = Tpl(src.Button),
                    Holder = tplRoot,
                    Container = container,
                };
                UiUtil.Inject(pageGO, container);   // ScrollByGamepad on the page itself

                // ---- tab button ----
                var btnGO = Object.Instantiate(srcButton.gameObject, holder.transform);
                btnGO.name = TabLabel + " button";
                UiUtil.StripGameScripts(btnGO, keepLocalize: false);
                UiUtil.Inject(btnGO, container);
                var tabButton = btnGO.GetComponent<Button>();
                tabButton.onClick = new Button.ButtonClickedEvent();
                tabButton.interactable = true;

                var tab = new ModsTab(menu, btnGO, pageGO, list, t);
                tabButton.onClick.AddListener(() =>
                {
                    foreach (var p in pages) if (p != null) p.SetActive(false);
                    if (pageGO != null) pageGO.SetActive(true);
                });
                // the vanilla buttons only know their own pages: make each of them hide ours too
                foreach (var b in tabButtons)
                    b.onClick.AddListener(() => { if (pageGO != null) pageGO.SetActive(false); });

                // ---- move into the real menu ----
                pageGO.SetActive(false);
                pageGO.transform.SetParent(content, false);
                pageGO.transform.SetSiblingIndex(srcPage.GetSiblingIndex() + 1);
                btnGO.transform.SetParent(bar, false);
                btnGO.transform.SetAsLastSibling();

                tab.Render();
                Tabs.Add(tab);
                Framework.Log.LogInfo($"Mods tab added to settings menu in scene '{menu.gameObject.scene.name}' ({ModSettings.Pages.Count} mod(s)).");
            }
            finally
            {
                Object.Destroy(holder);
            }
        }

        /// <summary>The page-title text ("Accessibility Text"): first child of the scroll content that is a plain label.</summary>
        private static Transform? FirstTitle(Transform page)
        {
            var scroll = page.GetComponent<ScrollRect>();
            if (scroll == null || scroll.content == null) return null;
            var c = scroll.content;
            for (int i = 0; i < c.childCount; i++)
            {
                var ch = c.GetChild(i);
                if (ch.childCount == 0 && ch.GetComponent<TMPro.TMP_Text>() != null) return ch;
            }
            return null;
        }

        /// <summary>The Zenject container of the menu's scene (it binds the UI sound databases), else the project one.</summary>
        private static DiContainer? FindContainer(GameSettings menu)
        {
            foreach (var sc in Object.FindObjectsOfType<SceneContext>())
                if (sc.gameObject.scene == menu.gameObject.scene) return sc.Container;
            return ProjectContext.HasInstance ? ProjectContext.Instance.Container : null;
        }
    }

    /// <summary>The Mods page inside one Settings menu instance.</summary>
    internal sealed class ModsTab
    {
        public readonly GameSettings Menu;

        private readonly GameObject _button;
        private readonly GameObject _page;
        private string _language = "";
        private readonly Transform _list;
        private readonly Templates _t;
        private readonly List<Row> _rows = new();
        private int _renderedVersion = -1;

        public ModsTab(GameSettings menu, GameObject button, GameObject page, Transform list, Templates t)
        {
            Menu = menu; _button = button; _page = page; _list = list; _t = t;
        }

        public bool Alive => Menu != null && _page != null;

        public void OnOpen()
        {
            if (_renderedVersion != ModSettings.Version || _language != LocalizationManager.CurrentLanguage) Render();
            Revert(clearNotes: false);   // keep "not applied" notes from the last Apply visible
        }

        public void Render()
        {
            _language = LocalizationManager.CurrentLanguage;
            UiUtil.SetFirstText(_button, Loc.T("Mods"));
            _rows.Clear();
            for (int i = _list.childCount - 1; i >= 0; i--) Object.Destroy(_list.GetChild(i).gameObject);

            foreach (var mod in ModSettings.Pages)
            {
                Add(new TitleDef(mod.Title), mod.Id);
                foreach (var def in mod.Rows) Add(def, mod.Id);
            }
            _renderedVersion = ModSettings.Version;
            Revert(clearNotes: true);
        }

        private void Add(RowDef def, string modId)
        {
            try
            {
                var row = Row.Create(def, _t, _list, UpdateEnabled);
                if (row != null) { row.Def = def; _rows.Add(row); }
            }
            catch (Exception ex) { Framework.Log.LogError($"[{modId}] row '{def.Label}' could not be built: {ex}"); }
        }

        public void Revert(bool clearNotes)
        {
            foreach (var r in _rows)
            {
                try { r.Load(); if (clearNotes) r.ShowNote(null); }
                catch (Exception ex) { Framework.Log.LogError($"Mods tab: '{r.Def?.Label}' could not be loaded: {ex}"); }
            }
            UpdateEnabled();
        }

        public void ResetToDefaults()
        {
            foreach (var r in _rows) { r.LoadDefault(); r.ShowNote(null); }
            UpdateEnabled();
        }

        public void Apply()
        {
            var errors = new Dictionary<Row, string>();
            foreach (var r in _rows)
            {
                try
                {
                    var err = r.Commit();
                    if (err != null) errors[r] = err;
                }
                catch (Exception ex)
                {
                    Framework.Log.LogError($"Applying a mod setting failed: {ex}");
                    errors[r] = Loc.T("error - see log");
                }
            }
            Revert(clearNotes: true);
            foreach (var kv in errors)
            {
                kv.Key.ShowNote(kv.Value, error: true);
                Framework.Log.LogWarning($"Mods tab: '{kv.Key.Def?.Label}' not applied: {kv.Value}");
            }
        }

        /// <summary>Applies EnabledWhen conditions from the toggles' current (draft) values.</summary>
        private void UpdateEnabled()
        {
            foreach (var r in _rows)
            {
                var src = r.Def?.EnableSource;
                if (src == null) continue;
                try
                {
                    bool? draft = null;
                    foreach (var c in _rows)
                        if (c.Def != null && ReferenceEquals(c.Def.Source, src)) { draft = c.BoolDraft; break; }
                    r.SetEnabled((draft ?? src.Value) == r.Def!.EnableValue);
                }
                catch { /* a broken getter must not break the page */ }
            }
        }
    }
}
