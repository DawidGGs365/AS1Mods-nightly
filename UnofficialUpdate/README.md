# Unofficial Update

All of the individual Animal Shelter mods fused into one BepInEx plugin (`UnofficialUpdate.dll`).
All settings are in one **Extras** section of the game's **Settings → Mods** tab (NativeModUI). Edits are a draft until you press **Apply**.

Plugin ID `com.dawidggs.unofficialupd` · needs BepInEx 5.4.23 (Mono). **NativeModUI is built in** (src/Frameworks/NativeModUI), so the Mods tab works with just this DLL. A standalone `NativeModUI.dll` is optional: if installed (other mods use it), it loads first and Unofficial Update adds its pages to *its* Mods tab, so there is only ever one Mods tab (see `NatUiBridge`). If the standalone is too old for one of the rows, a warning is logged and the built-in tab is used instead.

## Settings (Settings → Mods → Extras)

| Setting | Replaces | Takes effect |
|---|---|---|
| Jump (Space) + Jump force | PlayerBooster / PlayerJump | immediately |
| Walking speed boost + Walking speed multiplier (1 = vanilla) | PlayerBooster / SpeedModifier | immediately (vanilla speed is restored when off) |
| Unlock all non-seasonal DLCs, or one checkbox per DLC (stored as the `SpecificDLCs` list in the cfg) | DLCUnlocker | after restarting the game |
| Seasonal DLC: Default / None / one named season | DLCUnlocker | after restarting the game |
| Show save popup, Save when quitting, Save to loaded save, Save file name, **Save game now** button | AutoSaveTools | immediately |
| Enable skilled and expert workers, Expert medicine mode | SkilledHelpers | immediately for new candidates / behaviour |
| Pets keep photo-table outfits | PetClothing | immediately |
| Dosage tracker on the Tab cards | DosageTracker | next time the Tab card opens |
| Refill canister at water tanks | UsefulWaterTanks | immediately |
| Hide main menu ads | NoMenuAds | immediately (in the main menu) |
| Bypass building mode rules | (new) | immediately |
| Bypass animal limit | (new) | immediately |
| Reuse Tweezers | (new) | next time the tweezers are put away |

Always on, no switch: the AutoSave tools, the pet turning-animation fix and the natural head look (MovementAnimationFix).
The Loan mod is gone. Skilled / expert chances depend on the main shelter's reputation level (skilled 10–30 %, expert 0–15 %; tables in `Patch_RollTier`).

Defaults reproduce having every old mod installed. Settings are also in `BepInEx/config/com.dawidggs.unofficialupd.cfg`
(old per-mod config files are not read; the old `Speed` entry is replaced by `SpeedMultiplier`).

## What "off" means

* **Off = vanilla behaviour** for the optional functions (every such patch checks its switch when it runs).
* **Seasonal DLC:** *Default* leaves seasonal DLCs exactly as the game has them; *None* blocks all of them; a name activates only that one.
  With *Unlock all* off and an empty list, non-seasonal DLCs are untouched as well.
* **Bypass building mode rules** also lets you move or demolish buildings and cages with animals in them, and makes all furniture count as outside.
  Back up your save before relying on it.
* **Skilled Helpers off:** hired skilled/expert helpers act as normal helpers until switched back on.
  If an expert has both jobs assigned, re-check their assignment on the computer while it is off.
* **Pet outfits off:** costumes are not kept after the photo table and are **not written to new saves**.
  Outfits already in a save are only restored while the switch is on, so don't save with it off if you want to keep them.

## Install

1. Remove the old mod DLLs from `BepInEx/plugins`: `AutoSaveTools`, `DLCUnlocker`, `DosageTracker`,
   `MovementAnimationFix`, `NoMenuAds`, `PetClothing`, `PlayerBooster` / `PlayerJump` / `SpeedModifier`, `SkilledHelpers`, `UsefulWaterTanks`.
   (Keeping any of them, or any other plugin that does the same as a setting above, next to this one patches the same methods twice.)
2. Add `UnofficialUpdate.dll`. `NativeModUI.dll` is not needed (keep it only if other mods use it).

Existing data carries over: Pet Clothing's outfits inside your saves keep working.

## Build

The project is self-contained (no NativeModUI folder needed):

```
dotnet build -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\Animal Shelter" -p:DeployToGame=true
```

(`GameDir` defaults to `../../../../SteamLibrary/steamapps/common/Animal Shelter`.)

Needs the .NET 6 SDK or newer.

## Layout

```
src/Plugin.cs      entry point: binds config, patches each class (a broken patch is skipped, not fatal), registers the Mods tab
src/Cfg.cs         every config entry
src/ModuleManager.cs     the Mods tab: the single Extras section (class ModMenu)
src/Frameworks/NativeModUI/   built-in Mods tab framework + NatUiBridge (hands our pages to a standalone NativeModUI if present)
src/Loc.cs, Strings.cs   shared translations (13 languages)
src/Modules/<Module>/    one folder per original mod, code unchanged except for the switch checks
```
