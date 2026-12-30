# No Menu Ads

A clean main menu for **Animal Shelter**. Removes the DLC store banners and the "Available now!" game promo, so you only see the menu itself.

- **Version:** 1.0.0
- **Plugin ID:** `com.dawidggs.nomenuads`
- **Loader:** BepInEx 5.4.23 (Mono)
- **Requires:** Nothing else

---

## Features

- 🧹 Hides the three **DLC store cards** (Vet Clinic, Horse Shelter, Puppies & Kittens) that open Steam store pages.
- 🧹 Hides the **"Available now!" promo banner** for the other game.
- The small icons under the logo that show which DLCs you *own* stay, because they aren't ads.
- Your DLCs keep working as before. Only the main menu banners are hidden.
- No settings, no changes to your save.

## Requirements

1. The game itself.
2. [BepInEx 5.4.23](https://github.com/BepInEx/BepInEx/releases) (x64, Mono). Version 5.4.23.5 is confirmed working.

## Installation

1. Extract BepInEx into the main game folder.
2. Put `NoMenuAds.dll` in `/BepInEx/plugins`.
3. Launch the game.

## Compatibility

Adds to `MainMenuUI.Start` and hides the `DLCs` and `Game Promo` objects of the main menu. It works with other mods.

## Building from source

Needs the .NET 6 SDK or newer and the **NativeModUI** source folder next to this one (`../NativeModUI`). It provides the shared build settings; there's no runtime dependency.

The game is found at `../../../../SteamLibrary/steamapps/common/Animal Shelter` by default. Point it somewhere else with `-p:GameDir`:

```bash
dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Animal Shelter"
```

Add `-p:DeployToGame=true` to copy the DLL into the game's plugins folder.

---

## Changelog

### 1.0.0

- First release: DLC banners and game promo removed from the main menu.
