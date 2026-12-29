using BepInEx;
using BepInEx.Configuration;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[BepInPlugin("com.dawidggs.pawsmenu", "PawsMenu", "3.0")]
public class PawsMenuCanvas : BaseUnityPlugin
{
    private readonly CheatInvoker       invoker;
    private readonly HarmonyModuleLoader harmonyLoader; // oddzielny loader dla modułów Harmony
    private readonly MenuBuilder         menu = new();

    private bool  menuOpen;
    private int   selected;
    private bool  uiBuilt;

    private TMP_FontAsset font;
    private Sprite        btnSprite;
    private float         spriteSearchTimer;

    private string[] activeMethods;

    public PawsMenuCanvas()
    {
        invoker       = new CheatInvoker();
        harmonyLoader = new HarmonyModuleLoader(); // patchery aplikowane tu, raz
    }

    // --- Lifecycle ---

    void Awake()
    {
        Logger.LogInfo("PawsMenu Loaded");
        activeMethods = LoadConfig();
    }

    void Start()
    {
        font = FindObjectOfType<TextMeshProUGUI>()?.font
             ?? Resources.GetBuiltinResource<TMP_FontAsset>("LiberationSans SDF.asset");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F5))
            ToggleMenu();

        if (menuOpen && menu.Buttons.Count > 0)
            HandleNavigation();

        // CheatInvoker czeka na ConsoleCommands — harmonyLoader nie potrzebuje tego kroku
        if (!invoker.IsReady)
            invoker.TryHookConsole(t => FindObjectOfType(t));

        TryBuildUI();
    }

    // --- Config ---

    private string[] LoadConfig()
    {
        var allKeys = string.Join(", ", CheatData.Methods);

        var entry = Config.Bind(
            section:      "General",
            key:          "EnabledCheats",
            defaultValue: allKeys,
            description:  "Comma-separated list of cheats to show in the menu.\nAvailable keys: " + allKeys
        );

        return entry.Value
            .Split(',')
            .Select(s => s.Trim())
            .Where(s => CheatData.Names.ContainsKey(s))
            .ToArray();
    }

    // --- Dispatch: Harmony loader ma pierwszeństwo, reszta idzie do CheatInvoker ---

    private void DispatchCheat(string name)
    {
        if (harmonyLoader.CanInvoke(name))
            harmonyLoader.Invoke(name);
        else
            invoker.Invoke(name);
    }

    // --- Menu toggle ---

    private void ToggleMenu()
    {
        if (!uiBuilt)
        {
            Logger.LogWarning("[PawsMenu] Menu called before UI was built — ignoring.");
            return;
        }

        menuOpen = !menuOpen;
        menu.Canvas.enabled = menuOpen;

        if (menuOpen)
        {
            if (menu.Events) menu.Events.enabled = true;
            SelectButton(0);
        }
        else if (menu.Events?.currentSelectedGameObject)
        {
            menu.Events.SetSelectedGameObject(null);
        }
    }

    // --- Keyboard navigation ---

    private void HandleNavigation()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
            SelectButton(selected - 1 < 0 ? menu.Buttons.Count - 1 : selected - 1);
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            SelectButton((selected + 1) % menu.Buttons.Count);
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            menu.Buttons[selected].onClick.Invoke();
    }

    private void SelectButton(int idx)
    {
        if (idx < 0 || idx >= menu.Buttons.Count) return;
        selected = idx;
        menu.Events?.SetSelectedGameObject(menu.Buttons[idx].gameObject);
        UpdateScroll(idx);
    }

    private void UpdateScroll(int idx)
    {
        var sr = menu.ScrollRect;
        if (!sr) return;

        float viewH      = sr.viewport.rect.height;
        float contentH   = sr.content.rect.height;
        float scrollable = contentH - viewH;
        if (scrollable <= 0f) return;

        const float itemH      = 64f;
        const float step       = itemH + 8f; // 72
        const float topPadding = 10f;
        float itemTop    = topPadding + idx * step;
        float itemBottom = itemTop + itemH;

        float offset = (1f - sr.verticalNormalizedPosition) * scrollable;

        if (itemTop < offset)
            offset = itemTop;
        else if (itemBottom > offset + viewH)
            offset = itemBottom - viewH;

        sr.verticalNormalizedPosition = 1f - Mathf.Clamp01(offset / scrollable);
    }

    // --- UI initialization ---

    private void TryBuildUI()
    {
        if (uiBuilt) return;

        if (btnSprite == null)
        {
            spriteSearchTimer += Time.deltaTime;
            FindSprites();
        }

        if (btnSprite != null)
        {
            // DispatchCheat jest przekazywane zamiast invoker.Invoke — MenuBuilder bez zmian
            menu.Build(font, btnSprite, activeMethods, DispatchCheat);
            menu.Canvas.enabled = false;
            uiBuilt = true;
            Logger.LogInfo($"[PawsMenu] UI built in {spriteSearchTimer:F1}s ({activeMethods.Length} cheats)");
        }
    }

    private void FindSprites()
    {
        foreach (var img in FindObjectsOfType<Image>())
        {
            if (btnSprite == null && img.sprite?.name == "button small")
                btnSprite = img.sprite;

            if (btnSprite != null) return;
        }
    }
}
