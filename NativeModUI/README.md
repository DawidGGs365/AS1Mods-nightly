[size=6][b]NativeModUI[/b][/size]

A small framework for [b]Animal Shelter[/b] that adds a native-looking [b]Mods[/b] tab to the game's own Settings menu. Any mod can put its options there with a few lines of code.

No custom windows, no IMGUI: rows are built from the game's own setting templates (with the game's hover cursor and click sounds), and they follow the game's own [b]Apply[/b], [b]Cancel[/b] and [b]Default[/b] buttons.

[list]
[*][b]Version[/b]: 1.0.0
[*][b]Plugin ID[/b]: [font=Courier New]com.dawidggs.nativemodui[/font]
[*][b]Loader[/b]: BepInEx 5.4.23 (Mono)
[*][b]Animal Shelter 2[/b]: a separate build of NativeModUI with the same API exists
[/list]

[line]

[size=5][b]For players[/b][/size]

[size=4][b]Requirements[/b][/size]
[list=1]
[*]The game itself
[*][url=https://github.com/BepInEx/BepInEx/releases]BepInEx 5.4.23[/url] (x64)
[/list]

[size=4][b]Installation[/b][/size]
[list=1]
[*]Extract BepInEx into the main game folder.
[*]Put [font=Courier New]NativeModUI.dll[/font] in [font=Courier New]<game folder>/BepInEx/plugins[/font], together with any mod that uses it. Don't install the [font=Courier New]NativeModUI.Example.dll[/font] demo.
[*]Launch the game. The [b]Mods[/b] tab only appears when at least one installed mod registers settings.
[/list]

[size=4][b]How the Mods tab works[/b][/size]
[list]
[*]It's the last tab in Settings, both in the main menu and in game.
[*]Edits are a draft until you press [b]Apply[/b], just like the other tabs.
[*][b]Cancel[/b] (or Escape) discards unapplied edits.
[*][b]Default[/b] fills in each mod's default values together with the game's own; press [b]Apply[/b] to keep them.
[*]Buttons in the list (for example "Save game now") act immediately.
[/list]

[line]

[size=5][b]For modders[/b][/size]

[size=4][b]1. Reference the framework[/b][/size]

Add a reference to [font=Courier New]NativeModUI.dll[/font] (don't ship it inside your mod; it's its own plugin):

[code]<Reference Include="NativeModUI">
  <HintPath>path\to\NativeModUI.dll</HintPath>
  <Private>false</Private>
</Reference>[/code]

Or, next to this repository, reference the project (see [font=Courier New]Example/ExampleMod.csproj[/font], which also imports [font=Courier New]GameRefs.props[/font]):

[code]<ProjectReference Include="..\NativeModUI\NativeModUI.csproj" Private="false"
                  SetConfiguration="Configuration=$(Configuration)"
                  GlobalPropertiesToRemove="DeployToGame" />[/code]

[size=4][b]2. Depend on it and register in [font=Courier New]Awake()[/font][/b][/size]

[code]using NativeModUI;

public static class MyPluginInfo
{
    public const string PLUGIN_GUID    = "com.dawidggs.mymod";
    public const string PLUGIN_NAME    = "My Mod";
    public const string PLUGIN_VERSION = "1.0.0";
}

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency(NativeModUI.Plugin.Guid)]
public class MyPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        var enabled = Config.Bind("General", "Enabled", true, "Master switch.");
        var speed   = Config.Bind("General", "Speed", 1.5f, "Speed multiplier.");
        var mode    = Config.Bind("General", "Mode", MyEnum.Normal, "Mode.");

        ModSettings.Register(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME)
            .Toggle("Enabled", enabled)
            .Slider("Speed", speed, 0.5f, 5f, step: 0.5f, format: "0.0x")
            .Dropdown("Mode", mode);
    }
}[/code]

Register in [font=Courier New]Awake()[/font], so the section exists before the first settings menu is created. The main menu and every gameplay scene have their own settings menu, and each one gets the tab.

[size=4][b]API[/b][/size]

All methods return the same [font=Courier New]ModPage[/font], so they can be chained. Each one also has an overload that takes [font=Courier New]get[/font] / [font=Courier New]set[/font] / [font=Courier New]default[/font] delegates instead of a [font=Courier New]ConfigEntry[/font], for values that aren't stored in a BepInEx config.

[list]
[*][b][font=Courier New]Toggle(label, ConfigEntry<bool>)[/font][/b] - Row: on/off (the game's toggle)
[*][b][font=Courier New]Slider(label, ConfigEntry<float>, min, max, step = 0, format = "0.##")[/font][/b] - Row: slider with the value shown next to the label
[*][b][font=Courier New]Slider(label, ConfigEntry<int>, min, max, step = 1)[/font][/b] - Row: whole-number slider
[*][b][font=Courier New]Dropdown(label, ConfigEntry<TEnum>)[/font][/b] - Row: options are the enum names
[*][b][font=Courier New]Dropdown(label, ConfigEntry<int>, options)[/font] / [font=Courier New](label, ConfigEntry<string>, options)[/font][/b] - Row: stores the index or the text
[*][b][font=Courier New]Text(label, ConfigEntry<string>, validate = null, maxLength = 64)[/font][/b] - Row: text box; [font=Courier New]validate[/font] returns an error message or [font=Courier New]null[/font]
[*][b][font=Courier New]Button(label, buttonText, Func<string?> onClick)[/font][/b] - Row: immediate action; the returned text is shown next to the label
[*][b][font=Courier New]Header(text)[/font][/b] - Row: sub-header inside your section (your mod title header is automatic)
[*][b][font=Courier New]EnabledWhen(toggleEntry, value = true)[/font][/b] - Modifier: greys out the row added just before it unless that toggle is [font=Courier New]value[/font] (follows unapplied edits live)
[/list]

[font=Courier New]ModSettings.Unregister(id)[/font] removes a section; open menus rebuild their rows the next time the settings are opened.

[size=4][b]Notes[/b][/size]

[list]
[*]Labels are plain strings: the framework doesn't do localization.
[*]Values are written only on [b]Apply[/b]. [font=Courier New]ConfigEntry.SettingChanged[/font] fires then, so react to it if needed.
[*]If a text value fails validation, it isn't saved and the row shows the reason in red the next time Settings is opened.
[*]Exceptions in your getters, setters or buttons are caught and logged, so a broken row can't break the menu.
[*]The framework doesn't modify game files and doesn't touch the game's own settings data. See [font=Courier New]CLAUDE.md[/font] for how it works.
[/list]

[size=5][b]Building[/b][/size]

[code]dotnet build -c Release                         # framework
dotnet build Example -c Release                 # example mod
dotnet build -c Release -p:DeployToGame=true    # also copy the dll into <GameDir>/BepInEx/plugins
dotnet build -p:GameDir="D:\Steam\steamapps\common\Animal Shelter"[/code]

You need the .NET 6 SDK. [font=Courier New]GameRefs.props[/font] holds the default [font=Courier New]GameDir[/font] and every game reference.

[line]

[size=5][b]Changelog[/b][/size]

[size=4][b]1.0.0[/b][/size]
[list]
[*]First release, ported from the Animal Shelter 2 version (same API).
[*]Adds one [b]Mods[/b] tab to the game's Settings menu (main menu and in game), built from the game's own setting rows.
[*]Row types: header, toggle, slider, dropdown, text field with validation, and button.
[*]Works with the game's own Apply / Cancel / Default buttons.
[/list]
