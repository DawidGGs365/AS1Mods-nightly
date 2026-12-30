# NativeModUI

A small framework for **Animal Shelter** that adds a native-looking **Mods** tab to the game's own Settings menu. Any mod can put its options there with a few lines of code.

No custom windows, no IMGUI: rows are built from the game's own setting templates (with the game's hover cursor and click sounds), and they follow the game's own **Apply**, **Cancel** and **Default** buttons.

- **Version:** 1.0.0
- **Plugin ID:** `com.dawidggs.nativemodui`
- **Loader:** BepInEx 5.4.23 (Mono)
- **Animal Shelter 2:** A separate build of NativeModUI with the same API exists.

---

## For players

### Requirements

1. The game itself.
2. [BepInEx 5.4.23](https://github.com/BepInEx/BepInEx/releases) (x64).

### Installation

1. Extract BepInEx into the main game folder.
2. Put `NativeModUI.dll` in `/BepInEx/plugins`, together with any mod that uses it. Don't install the `NativeModUI.Example.dll` demo.
3. Launch the game. The **Mods** tab only appears when at least one installed mod registers settings.

### How the Mods tab works

- It's the last tab in Settings, both in the main menu and in game.
- Edits are a draft until you press **Apply**, just like the other tabs.
- **Cancel** (or Escape) discards unapplied edits.
- **Default** fills in each mod's default values together with the game's own; press **Apply** to keep them.
- Buttons in the list (for example "Save game now") act immediately.

---

## For modders

### 1. Reference the framework

Add a reference to `NativeModUI.dll` (don't ship it inside your mod; it's its own plugin):

```xml
<Reference Include="NativeModUI">
    <HintPath>path\to\NativeModUI.dll</HintPath>
    <Private>false</Private>
</Reference>
```

Or, next to this repository, reference the project (see `Example/ExampleMod.csproj`, which also imports `GameRefs.props`):

```xml
<ProjectReference Include="..\NativeModUI\NativeModUI.csproj" />
```

### 2. Depend on it and register in `Awake()`

```csharp
using NativeModUI;

public static class MyPluginInfo
{
    public const string PLUGIN_GUID = "com.dawidggs.mymod";
    public const string PLUGIN_NAME = "My Mod";
    public const string PLUGIN_VERSION = "1.0.0";
}

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency(NativeModUI.Plugin.Guid)]
public class MyPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        var enabled = Config.Bind("General", "Enabled", true, "Master switch.");
        var speed = Config.Bind("General", "Speed", 1.5f, "Speed multiplier.");
        var mode = Config.Bind("General", "Mode", MyEnum.Normal, "Mode.");

        ModSettings.Register(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME)
            .Toggle("Enabled", enabled)
            .Slider("Speed", speed, 0.5f, 5f, step: 0.5f, format: "0.0x")
            .Dropdown("Mode", mode);
    }
}
```

Register in `Awake()`, so the section exists before the first settings menu is created. The main menu and every gameplay scene have their own settings menu, and each one gets the tab.

### API

All methods return the same `ModPage`, so they can be chained. Each one also has an overload that takes `get` / `set` / `default` delegates instead of a `ConfigEntry`, for values that aren't stored in a BepInEx config.

| Method | Description |
|---|---|
| `Toggle(label, ConfigEntry)` | Row: on/off (the game's toggle) |
| `Slider(label, ConfigEntry, min, max, step = 0, format = "0.##")` | Row: slider with the value shown next to the label |
| `Slider(label, ConfigEntry, min, max, step = 1)` | Row: whole-number slider |
| `Dropdown(label, ConfigEntry)` | Row: options are the enum names |
| `Dropdown(label, ConfigEntry, options)` / `Dropdown(label, ConfigEntry, options)` | Row: stores the index or the text |
| `Text(label, ConfigEntry, validate = null, maxLength = 64)` | Row: text box; `validate` returns an error message or `null` |
| `Button(label, buttonText, Func<string?> onClick)` | Row: immediate action; the returned text is shown next to the label |
| `Header(text)` | Row: sub-header inside your section (your mod title header is automatic) |
| `EnabledWhen(toggleEntry, value = true)` | Modifier: greys out the row added just before it unless that toggle is `value` (follows unapplied edits live) |

`ModSettings.Unregister(id)` removes a section; open menus rebuild their rows the next time the settings are opened.

### Notes

- Labels are plain strings: the framework doesn't do localization.
- Values are written only on **Apply**. `ConfigEntry.SettingChanged` fires then, so react to it if needed.
- If a text value fails validation, it isn't saved and the row shows the reason in red the next time Settings is opened.
- Exceptions in your getters, setters or buttons are caught and logged, so a broken row can't break the menu.
- The framework doesn't modify game files and doesn't touch the game's own settings data. See `CLAUDE.md` for how it works.

## Building

```bash
dotnet build -c Release
dotnet build Example -c Release
dotnet build -c Release -p:DeployToGame=true
dotnet build -p:GameDir="D:\Steam\steamapps\common\Animal Shelter"
```

You need the .NET 6 SDK. `GameRefs.props` holds the default `GameDir` and every game reference.

---

## Changelog

### 1.0.0

- First release, ported from the Animal Shelter 2 version (same API).
- Adds one **Mods** tab to the game's Settings menu (main menu and in game), built from the game's own setting rows.
- Row types: header, toggle, slider, dropdown, text field with validation, and button.
- Works with the game's own Apply / Cancel / Default buttons.
