using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace UnofficialUpdate.Frameworks.NativeModUI
{
    /// <summary>Helpers for cloning and re-purposing the game's own UI objects.</summary>
    internal static class UiUtil
    {
        /// <summary>
        /// Game scripts that only add the native feel (hover cursor, click/hover sounds, gamepad scroll).
        /// They're kept on clones and Zenject-injected; every other game script is stripped.
        /// </summary>
        private static readonly HashSet<string> Keep = new()
        {
            "ChangeCursorOnOver", "UIElementSounds", "ToggleGamepadClick", "ScrollByGamepad",
        };

        /// <summary>
        /// Removes every game-side script (global namespace: Settings, ChangeColorButton, QualitySettingsBlocker...)
        /// except the <see cref="Keep"/> list, and I2 Localize unless kept (it would overwrite our labels).
        /// Always strip clones while they sit under an INACTIVE parent so the game scripts never Awake.
        /// </summary>
        public static void StripGameScripts(GameObject root, bool keepLocalize)
        {
            var removed = new HashSet<string>();
            for (int pass = 0; pass < 2; pass++)   // a component may be required by one listed after it
            {
                foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (mb == null) continue;
                    var t = mb.GetType();
                    string ns = t.Namespace ?? "";
                    bool game = ns.Length == 0 && !Keep.Contains(t.Name);
                    if (game || (!keepLocalize && ns.StartsWith("I2")))
                    {
                        removed.Add(t.Name);
                        Object.DestroyImmediate(mb);
                    }
                }
            }
            if (removed.Count > 0)
                Framework.Log.LogDebug($"Stripped from clone '{root.name}': {string.Join(", ", removed)}");
        }

        /// <summary>
        /// Fills the [Inject] fields of the kept native-feel scripts (they aren't serialized, so every clone starts null).
        /// Call while the object is still under an inactive parent, i.e. before their Start runs.
        /// Without a container (or if injection fails) the scripts are removed instead, so they can't throw.
        /// </summary>
        public static void Inject(GameObject root, DiContainer? container)
        {
            foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null || !Keep.Contains(mb.GetType().Name) || (mb.GetType().Namespace ?? "").Length != 0) continue;
                try
                {
                    if (container == null) throw new InvalidOperationException("no Zenject container");
                    container.Inject(mb);
                }
                catch (Exception ex)
                {
                    Framework.Log.LogDebug($"Could not inject {mb.GetType().Name} on '{mb.name}' ({ex.Message}); removing it.");
                    Object.DestroyImmediate(mb);
                }
            }
        }

        public static Transform? FindDeep(Transform root, string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        public static Transform? Child(Transform root, string name)
        {
            for (int i = 0; i < root.childCount; i++)
                if (root.GetChild(i).name == name) return root.GetChild(i);
            return null;
        }

        public static void SetFirstText(GameObject go, string text)
        {
            var t = go.GetComponentInChildren<TMP_Text>(true);
            if (t != null) t.text = text;
        }

        /// <summary>
        /// Activated copy of a (stripped) template, placed at the end of <paramref name="parent"/>.
        /// Instantiated under the inactive <paramref name="holder"/> and injected first, so the kept scripts Start ready.
        /// </summary>
        public static Transform Spawn(Transform template, Transform holder, Transform parent, DiContainer? container, string name)
        {
            var go = Object.Instantiate(template.gameObject, holder);
            go.name = name;
            Inject(go, container);
            go.transform.SetParent(parent, false);
            go.SetActive(true);
            return go.transform;
        }

        public static Color Hex(int rgb, float a = 1f)
            => new(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, a);
    }
}
