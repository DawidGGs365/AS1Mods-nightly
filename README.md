# Animal Shelter Mods

Mods for **Animal Shelter** (the first game), built on BepInEx 5 (Mono).

This is an unofficial community project. It is not affiliated with, endorsed by or supported by the game's developer or publisher.

## Mods

| Mod | What it does |
| --- | --- |
| [Unofficial Update](UnofficialUpdate) | Fixes and quality-of-life features in one plugin: jumping, walking speed, save tools, skilled and expert workers, dosage tracker, refilling at water tanks, pet outfits, building rule bypass and more. Configured in **Settings → Mods**. |
| [DLCUnlocker](SeasonSwitcher) | Change seasons, unlock dlcs, play however you want. |
| [NativeModUI](NativeModUI) | Framework that adds a native-looking **Mods** tab to the game's Settings. |
| [PawsMenu](PawsMenuCanvas) | Cheat menu (**F5**): money, reputation, animal spawning, healing and more. Navigate with the mouse, or the arrow keys and Enter. |
| [Build Mode Everywhere](BuildModeEverywhere) | Press **F7** to enter Build Mode. |
| [No Menu Ads](NoMenuAds) | Removes the store banners and game promo from the main menu. |

Unofficial Update already includes NativeModUI and No Menu Ads, so you don't need to install those separately with it.

> **Back up your save** before using cheats or bypassing building rules.

## Installation

1. Install [BepInEx 5.4.23](https://github.com/BepInEx/BepInEx/releases) (x64) into the game folder.
2. Launch the game once, then close it.
3. Download a mod from [Releases](../../releases) and extract the DLL into `Animal Shelter/BepInEx/plugins/`.

Nightly builds are made automatically. They're experimental and not necessarily tested, so expect the occasional bug.

## Building

You need the **.NET SDK** (6 or newer) and the DLLs from the game's `Animal Shelter_Data/Managed` folder. These are not included in this repository.

Copy `refs_local.props_example` to `refs_local.props` and set `GameDir` in it.

Then build a mod:

```bash
dotnet build <ModFolder>/<Project>.csproj -c Release -p:RestoreAdditionalProjectSources=https://nuget.bepinex.dev/v3/index.json
```

With `refs_local.props`, add `-p:DeployToGame=true` to copy the DLL into the game's plugins folder.

## License

MIT, see [LICENSE](LICENSE).

## AI notice

**All mods in this repo were written with heavy AI assistance. I run basic tests before pushing and they mostly work. If you don't like that, just don't use my mods.**

## Support

My mods are and always will be free and open source. If you'd like to support them:

[![Buy Me a Coffee](https://img.buymeacoffee.com/button-api/?text=Buy%20me%20a%20coffee&emoji=&slug=DawidGGs&button_colour=FFDD00&font_colour=000000&font_family=Cookie&outline_colour=000000&coffee_colour=ffffff)](https://buymeacoffee.com/DawidGGs)
