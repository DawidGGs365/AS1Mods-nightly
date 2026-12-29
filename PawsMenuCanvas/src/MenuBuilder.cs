using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

internal class MenuBuilder
{
    // #dce9b6 — fully opaque
    private static readonly Color WinColor = new(0.863f, 0.914f, 0.714f, 1.0f);
    private static readonly Color BtnTint  = new(0.46f,  0.66f,  0.32f,  1.0f);

    // Outputs — set after Build()
    public Canvas       Canvas     { get; private set; }
    public ScrollRect   ScrollRect { get; private set; }
    public EventSystem  Events     { get; private set; }
    public List<Button> Buttons    { get; } = new();

    private RectTransform  content;
    private TMP_FontAsset  font;
    private Sprite         btnSprite;
    private string[]       activeMethods;
    private Action<string> onCheat;

    // Generated once, reused forever — never recreated across Build() calls
    private static Sprite cachedWinSprite;
    private static Sprite cachedBtnShadowSprite;

    // winSprite is generated here; btnSprite comes from the game
    public void Build(TMP_FontAsset font, Sprite btnSprite, string[] activeMethods, Action<string> onCheat)
    {
        this.font          = font;
        this.btnSprite     = btnSprite;
        this.activeMethods = activeMethods;
        this.onCheat       = onCheat;

        cachedWinSprite       ??= CreateRoundedSprite(24f);
        cachedBtnShadowSprite ??= CreateRoundedSprite(95f); // <-- TU regulujesz zaokrąglenie cienia przycisku

        var go = new GameObject("PawsMenuCanvas");
        UnityEngine.Object.DontDestroyOnLoad(go);

        Canvas = go.AddComponent<Canvas>();
        Canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        Canvas.sortingOrder = 9999;

        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        go.AddComponent<GraphicRaycaster>();

        Events = SetupEventSystem();

        var window = MakeImage("WindowContainer", Canvas.transform, cachedWinSprite,
                               WinColor, new Vector2(350, 600), new Vector2(0, 1), new Vector2(20, -20));

        CreateTitle(window.transform);
        CreateScrollView(window.transform);
        CreateButtons();

        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
    }

    // --- Rounded sprite generation ---

    private static Sprite CreateRoundedSprite(float cornerRadius512)
    {
        const int size = 128;
        int r = Mathf.Max(Mathf.RoundToInt(cornerRadius512 * size / 512f), 2);

        var tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
        tex.filterMode = FilterMode.Bilinear;

        // Color32 avoids float→byte conversion Unity would do internally with SetPixels
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                pixels[y * size + x] = RoundedPixel32(x, y, r, size);

        tex.SetPixels32(pixels);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f),
                             100f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
    }

    private static Color32 RoundedPixel32(int x, int y, int r, int size)
    {
        bool leftEdge  = x < r;
        bool rightEdge = x >= size - r;
        bool botEdge   = y < r;
        bool topEdge   = y >= size - r;

        if (!(leftEdge || rightEdge) || !(botEdge || topEdge))
            return new Color32(255, 255, 255, 255);

        float cx = leftEdge ? r : size - r;
        float cy = botEdge  ? r : size - r;

        float dist  = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy)) - r;
        float alpha = 1f - Mathf.Clamp01((dist + 0.5f) / 1.5f);
        return new Color32(255, 255, 255, (byte)(alpha * 255));
    }

    // --- Event system ---

    private static EventSystem SetupEventSystem()
    {
        var existing = UnityEngine.Object.FindObjectOfType<EventSystem>();
        if (existing) return existing;

        var go = new GameObject("PawsMenuEventSystem");
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.AddComponent<StandaloneInputModule>();
        return go.AddComponent<EventSystem>();
    }

    // --- UI elements ---

    private void CreateTitle(Transform parent)
    {
        var rt = CreateRect("Title", parent);
        rt.anchorMin        = new Vector2(0, 1);
        rt.anchorMax        = new Vector2(1, 1);
        rt.pivot            = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(0, -10);
        rt.sizeDelta        = new Vector2(-20, 50);

        var txt       = rt.gameObject.AddComponent<TextMeshProUGUI>();
        txt.text      = "PawsMenu";
        txt.fontSize  = 36;
        txt.alignment = TextAlignmentOptions.Center;
        txt.fontStyle = FontStyles.Bold;
        txt.font      = font;
    }

    private void CreateScrollView(Transform parent)
    {
        var svRt = CreateRect("ScrollView", parent);
        svRt.anchorMin = Vector2.zero;
        svRt.anchorMax = Vector2.one;
        svRt.pivot     = new Vector2(0.5f, 0.5f);
        svRt.offsetMin = new Vector2(10, 10);
        svRt.offsetMax = new Vector2(-10, -70);

        ScrollRect = svRt.gameObject.AddComponent<ScrollRect>();

        var vrt = CreateRect("Viewport", svRt);
        vrt.anchorMin = Vector2.zero;
        vrt.anchorMax = Vector2.one;
        vrt.offsetMin = vrt.offsetMax = Vector2.zero;
        vrt.pivot     = new Vector2(0, 1);

        vrt.gameObject.AddComponent<Image>();
        vrt.gameObject.AddComponent<Mask>().showMaskGraphic = false;

        content           = CreateRect("Content", vrt);
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = new Vector2(1, 1);
        content.pivot     = new Vector2(0.5f, 1);
        content.anchoredPosition = Vector2.zero;

        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childForceExpandHeight = layout.childForceExpandWidth = false;
        layout.childControlHeight     = layout.childControlWidth     = false;
        layout.childAlignment         = TextAnchor.UpperCenter;
        layout.spacing = 8;
        layout.padding = new RectOffset(10, 10, 10, 10);

        var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit   = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect.content           = content;
        ScrollRect.viewport          = vrt;
        ScrollRect.horizontal        = false;
        ScrollRect.vertical          = true;
        ScrollRect.movementType      = ScrollRect.MovementType.Clamped;
        ScrollRect.scrollSensitivity = 20f;
    }

    private void CreateButtons()
    {
        foreach (var method in activeMethods)
            CreateButton(method);
    }

    private void CreateButton(string method)
    {
        // Wrapper carries the LayoutElement; shadow and button are siblings inside it
        var wrapper = CreateRect(method + "_Wrapper", content);
        wrapper.sizeDelta = new Vector2(310, 64);

        // Shadow — sibling index 0, renders below button
        var srt = CreateRect("Shadow", wrapper);
        srt.anchorMin = Vector2.zero;
        srt.anchorMax = Vector2.one;
        srt.offsetMin = new Vector2( 2, -2);
        srt.offsetMax = new Vector2( 2, -2);
        var simg      = srt.gameObject.AddComponent<Image>();
        simg.sprite   = cachedBtnShadowSprite;
        simg.type     = Image.Type.Sliced;
        simg.color    = new Color(0f, 0f, 0f, 0.6f);

        // Button — sibling index 1, renders above shadow
        var btnGO = MakeImage(method, wrapper, btnSprite,
                              BtnTint, new Vector2(310, 64), new Vector2(0.5f, 0.5f), Vector2.zero);
        var img = btnGO.GetComponent<Image>();

        var btn           = btnGO.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.navigation    = new Navigation { mode = Navigation.Mode.None };
        btn.onClick.AddListener(() => onCheat(method));

        var colors              = btn.colors;
        colors.normalColor      = Color.white;
        colors.highlightedColor = new Color(0.60f, 0.60f, 0.60f, 1f);
        colors.pressedColor     = new Color(0.40f, 0.40f, 0.40f, 1f);
        colors.selectedColor    = new Color(0.60f, 0.60f, 0.60f, 1f);
        colors.colorMultiplier  = 1f;
        colors.fadeDuration     = 0.08f;
        btn.colors              = colors;
        Buttons.Add(btn);

        var trt = CreateRect("Text", (RectTransform)btnGO.transform);
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(15, 0);
        trt.offsetMax = new Vector2(-15, 0);

        var txt               = trt.gameObject.AddComponent<TextMeshProUGUI>();
        txt.text              = CheatData.Names.TryGetValue(method, out var label) ? label : method;
        txt.fontSize          = 28;
        txt.alignment         = TextAlignmentOptions.Left;
        txt.enableWordWrapping = false;
        txt.overflowMode      = TextOverflowModes.Ellipsis;
        txt.font              = font;

        var le             = wrapper.gameObject.AddComponent<LayoutElement>();
        le.minHeight       = le.preferredHeight = 64;
        le.minWidth        = le.preferredWidth  = 310;
    }

    // --- Helpers ---

    private static GameObject MakeImage(string name, Transform parent, Sprite sprite,
                                        Color color, Vector2 size, Vector2 anchor, Vector2 pos)
    {
        var rt              = CreateRect(name, parent);
        rt.sizeDelta        = size;
        rt.anchorMin        = rt.anchorMax = anchor;
        rt.pivot            = anchor;
        rt.anchoredPosition = pos;

        var img    = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color  = color;
        img.type   = Image.Type.Sliced;
        return rt.gameObject;
    }

    // Returns RectTransform directly — callers no longer need GetComponent<RectTransform>()
    private static RectTransform CreateRect(string name, RectTransform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    // Overload for Transform (Canvas.transform, window.transform etc.)
    private static RectTransform CreateRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }
}
