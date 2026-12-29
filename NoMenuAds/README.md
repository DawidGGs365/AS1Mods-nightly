[size=6][b]No Menu Ads[/b][/size]

A clean main menu for [b]Animal Shelter[/b]. Removes the DLC store banners and the "Available now!" game promo, so you only see the menu itself.

[list]
[*][b]Version[/b]: 1.0.0
[*][b]Plugin ID[/b]: [font=Courier New]com.dawidggs.nomenuads[/font]
[*][b]Loader[/b]: BepInEx 5.4.23 (Mono)
[*][b]Requires[/b]: nothing else
[/list]

[line]

[size=5][b]Features[/b][/size]

[list]
[*]🧹 Hides the three [b]DLC store cards[/b] (Vet Clinic, Horse Shelter, Puppies & Kittens) that open Steam store pages.
[*]🧹 Hides the [b]"Available now!" promo banner[/b] for the other game.
[*]The small icons under the logo that show which DLCs you [i]own[/i] stay, because they aren't ads.
[*]Your DLCs keep working as before. Only the main menu banners are hidden.
[*]No settings, no changes to your save.
[/list]

[size=5][b]Requirements[/b][/size]

[list=1]
[*]The game itself
[*][url=https://github.com/BepInEx/BepInEx/releases]BepInEx 5.4.23[/url] (x64, Mono). Version 5.4.23.5 is confirmed working.
[/list]

[size=5][b]Installation[/b][/size]

[list=1]
[*]Extract BepInEx into the main game folder.
[*]Put [font=Courier New]NoMenuAds.dll[/font] in [font=Courier New]<game folder>/BepInEx/plugins[/font].
[*]Launch the game.
[/list]

[size=5][b]Compatibility[/b][/size]

Adds to [font=Courier New]MainMenuUI.Start[/font] and hides the [font=Courier New]DLCs[/font] and [font=Courier New]Game Promo[/font] objects of the main menu. It works with other mods.

[size=5][b]Building from source[/b][/size]

Needs the .NET 6 SDK or newer and the [b]NativeModUI[/b] source folder next to this one ([font=Courier New]../NativeModUI[/font]). It provides the shared build settings; there's no runtime dependency. The game is found at [font=Courier New]../../../../SteamLibrary/steamapps/common/Animal Shelter[/font] by default. Point it somewhere else with [font=Courier New]-p:GameDir[/font]:

[code]dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Animal Shelter"[/code]

Add [font=Courier New]-p:DeployToGame=true[/font] to copy the DLL into the game's plugins folder.

[line]

[size=5][b]Changelog[/b][/size]

[size=4][b]1.0.0[/b][/size]
[list]
[*]First release: DLC banners and game promo removed from the main menu.
[/list]
