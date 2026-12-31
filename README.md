# Info Pack

Turns item tooltips into a small wiki: what an item does, how long it keeps, what it is used in and made from, and where it can be found. It also shows how many of an item you have at home, what a trader's food does to you, how good a brew is, which loot is only worth scrapping and how long planning cards last.

Survival Log knows a lot it never puts on screen. You can't see how many planks are already in your storages while you trade, what a trader's food will do to your stats before you buy it, or which brew tier a bottle is. Info Pack adds that to the game's tooltips and windows, and marks junk that is only good for scrap. It only shows things. It never changes an item, a stat or a save.

## Features

- **Tooltip sections**: item tooltips in the backpack, storage, trade and cooking windows get one Info Pack block below the game's lines, split into sections with a short heading each. A section with nothing to say about an item is left out.
  - **Effects**: what the item does to satiety, mood, energy, health and life, green for gains and red for losses. Food or a drink with its own numbers, like food from a mixed pot, shows those. Pet food and animal feed get no Effects, since the game already lists what the pet or animal gets.
  - **Freshness**: how long until it spoils, coloured as it gets close, how long it keeps when fresh and what it rots into.
  - **When placed**: for furniture, while Shift is held: its size, what you can do with it and what that gives you, its power and its storage.
  - **Notes**: the scrap and brew quality lines below.
  - **At home**: the home count. Hold Ctrl to list which storages hold the item and how many each has.
  - **Used in**: workbench recipes, dishes and brewing that use the item, with how many you can make now from what is at home. A dish shows its cook time and what eating it does, and dishes are listed best first by their stats added up. A brewable item shows the drink a barrel of only that item makes and its quality, and the satiety and mood each one adds to a brew (quality is total mood over total satiety). It shows up to three rows. Hold Shift to see all of them.
  - **How it grows**: for seeds, the grow time, harvest window, light need, cold resistance, yield and seed chance.
  - Shown while Shift is held: **Value** (trade value, weight, value and satiety per kg), **Made from** (recipes, plants and shredding that give the item), **Breaks down into** (shredding, cutting and rotting), **Fuel** (burn value, and how long one burns in a cooking pot, a heater and a fuel generator), **Found in** (furniture it turns up in while searching, and where) and **About** (the item's description). A `Shift: more` hint shows when there is more to see.
- **Cravings and relief requests**: the food you are craving says `You're craving this`, and an item a relief request still needs says how many more, like `Relief request needs 3 more`, with a small gold star on its backpack slot. Food and drink you have never had say `Never tried`. Under Used in, a robot module shows its level and a bait item shows what kind of bait it is.
- **Stat bars**: hover a stat bar on the HUD to see how much it drops per game hour and about how long until it is empty. The satiety bar also shows about how many days the food at home lasts you. The numbers show after about half a game hour of play.
- **Spoil badges**: food in backpack and storage slots that is about to spoil gets a small coloured corner: red when it spoils within a day, amber when it spoils within three days and half its shelf life is gone.
- **Tooltips stay on screen**: a tooltip that would run past an edge of the window is moved back inside it.
- **Home counts**: item tooltips in the backpack, storage, trade and cooking windows get an **At home** section: how many of that item are in your bag, in every storage at home (hidden ones included, the neighbor's basket left out) and in the workbench drawer, added together. That is the same pool the game crafts from. The number refreshes every two seconds.
- **Trade stats**: in the trade window, the tooltip of an item on the trader's shelf says what it does to satiety, mood, energy, health and life, in the game's wording (for example `Satiety +12, Energy +3`). Items that change no stat get no line.
- **Brew quality**: the tooltip of a brewed drink says where it sits among what its barrel makes, as `Brew quality: 2 of 3` (1 is the lowest). While you set up a brew, before it starts, the brew panel shows the batch's quality score and the score each better tier needs, for example `Quality 0.62. Normal needs 0.40, Strong needs 0.80`.
- **Scrap only**: items only worth breaking down get a line `Only useful as scrap` in their tooltips, a small `Scrap` chip on their backpack slots and a `Scrap` tag in the pickup list.
- **Cooking codex**: in the cooking window, hovering an ingredient adds its description and stats to the game's tooltip. Hovering a recipe does the same for the dish it makes. Turned off, the cooking window's tooltips stay as the game draws them.
- **Planning badges**: on the Survival Planning screen, each card's picture gets a badge in its corner. A timed card shows how long it lasts in an amber badge, like `3d` (days), `24h` (hours) or `90m` (minutes). A card that takes effect once, like an airdrop, shows `1x` in a blue badge. Permanent cards get no badge.
- **A log file**: what the mod did and anything that went wrong is written to `BepInEx\info-pack.log`.

Every piece has its own setting, so you can turn off the ones you don't want.

There are no buttons. Everything shows up in tooltips and windows the game already has. Two keys, both changeable in the settings:

- **Shift** (`DetailKey`): hold it over an item to see the sections set to show on Shift, and every row of long lists.
- **Ctrl** (`WhereKey`): hold it over an item to see the whole tooltip too, plus which storages at home hold it.

Either side of Shift, Ctrl or Alt works. Which sections show always, only on Shift or never, and their order, are settings too (see [CONFIG.md](CONFIG.md)).

Info Pack adds no data to your save and does not edit game files. You can remove it at any time.

## Replaces ItemTotals

The home count does the job of the separate ItemTotals mod. If you have ItemTotals installed, remove `ItemTotals.dll` from `BepInEx\plugins`, or item tooltips will show two count lines: ItemTotals' `Total: N` and this mod's **At home** section. If you would rather keep ItemTotals, set `BaseCounts` to `false` instead (see [CONFIG.md](CONFIG.md)).

## How it works

**Home counts** add up your bag, every storage on your home map and its home group, hidden ones included, and the workbench drawer. A storage is never counted twice.

**Scrap only** marks an item only when all of these are true:

- the game can shred it
- no workbench or cooking recipe uses it
- it is a material, an electrical part, a daily good or has no category
- it has no other use (not food, not usable, not fuel, not brewable, not a seed, trap or furniture)
- it is worth no more in trade than what shredding it gives back

When the mod isn't sure, it leaves the item unmarked.

**Brew quality** uses the same brew tiers as the game for each barrel. The tier names in the brew panel come from the game, in your language.

**Planning badges** read how long each card's effect lasts from the game's tables. Lengths of two days or more show in days, shorter ones in hours, and anything that is not a whole number of hours in minutes, rounded up. A few cards have a second stage the badge does not count: Knuckle Down gives 3 extra Survival Points a day for five days and then takes 1 a day for five more, and its badge shows `5d`.

**Reloads**: when the game reloads its windows, Info Pack adds its lines back.

## Known issues and limits

- The ingredient lines under a recipe in the cooking window are the game's and get no counts.
- The scrap rule does not know about cravings, robot modules or trap bait, so an item only those ask for can still be marked as scrap. Items a relief request asks for and door armor are never marked. Check before you shred something rare. Anything the game burns as fuel counts as useful and is never marked.
- Items on the trader's side that the game has not loaded yet get no lines in the trade tooltip. Items you sell can take a moment to show their lines the first time.
- The brewing lines under Used in use the brew thresholds and bottle size from when the world loaded. A brewing talent picked later counts after you load the save again. The same goes for fuel saving talents and the burn times under Fuel.
- Burn times are for a fresh item. One that is partly used burns for less.
- The brew panel shows the quality score only while a brew is being set up. Once the barrel is brewing it is hidden.
- A relief request that asks for an amount of any food or material, rather than one item, gets no line or star.
- The food forecast counts only you, not other people at home, and leaves out spoiling and cooking. Cooked dishes in the codex are not marked `Never tried`.
- The mod's own lines and tags follow the game's language: English, Chinese, Korean, Japanese, Russian, French or Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's `Language` setting. The stat wording, item descriptions and brew tier names come from the game, in your language.

## Requirements

- Survival Log 1.3.26018. Built for this version. A game update can break it until the mod is updated.
- The [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12), the BepInEx 6 (IL2CPP) build for the game.
- Optional: [Mod Manager](https://www.nexusmods.com/survivallog/mods/73). With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file.
- Not together with ItemTotals, unless you turn off `BaseCounts` (see [Replaces ItemTotals](#replaces-itemtotals)).
- [Exiled's Toolkit](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit) 0.53.0 or newer. Info Pack does not load without it. It passes messages between Info Pack and its tooltips, applies settings changed on the Mod Manager's Mods screen without a restart, and makes Info Pack's tooltips over another mod's window match that window's UI size.

## Install

1. Install the [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12) (if no other mods were installed before, start the game once so BepInEx finishes setup, then quit).
2. Install Exiled's Toolkit. Download `ExiledToolkit-x.y.z.zip` from [its latest release](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/61), and extract it into the game folder (the folder with `SurvivalLog.exe`).
3. Download `InfoPack-x.y.z.zip` from the [latest release](https://github.com/AnExiledDev/SurvivalLog-InfoPack/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/81).
4. Extract the zip into the game folder (the folder with `SurvivalLog.exe`). It holds a `BepInEx` folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
   `C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\InfoPack.dll`
5. If you use ItemTotals, delete `ItemTotals.dll` from `BepInEx\plugins`.

## Uninstall

Delete `InfoPack.dll` from the `BepInEx\plugins` folder. For a clean slate, also delete `BepInEx\config\com.dev.survivallog.infopack.cfg` and `BepInEx\info-pack.log`.

## Configuration

Settings live in `BepInEx\config\com.dev.survivallog.infopack.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, where they take effect at once, or edit the file while the game is closed. Each setting in the cfg file is explained in English and Simplified Chinese. See [CONFIG.md](CONFIG.md) for every setting.

## Troubleshooting

Built against BepInEx `6.0.0-be.788`.

Check `BepInEx\LogOutput.log` for a line starting `===== Info Pack 0.10.1 started`. The `features` line after it lists which pieces are on, and is written again when a setting changes on the Mods screen. The lines after it say when the item facts were built for a loaded game (how many items, which language, whether the player was found yet, and how long it took). A game table that could not be read or a page piece that failed each get one line.

The same lines are in `BepInEx\info-pack.log`, which survives restarts.

If no lines show up in tooltips, look in the log for a line starting `could not`. If every setting is off, the log says so and the mod does nothing.

## Feedback and bug reports

Found a bug, have an idea, or something feels off? Come say hi in the [unofficial modding Discord for Survival Log](https://discord.gg/pDrQtqbZgb). You can also post in the Posts tab of the mod's Nexus Mods page. When reporting a bug, attach `BepInEx\LogOutput.log` and `BepInEx\info-pack.log`.

To reach me directly, message `exiled.dev` on Discord. You can find me in the [unofficial modding Discord](https://discord.gg/pDrQtqbZgb) and the [official Survival Log Discord](https://discord.gg/MZGg4gQAUe). I'm also on X as [@AnExiledDev](https://x.com/AnExiledDev).

A Survival Log wiki with detailed documentation for all of my mods is coming soon.

## Changelog

- 0.10.1: Hold Shift over a piece of furniture to see what it does once you place it: its size, what you can do with it, its power and its storage. Now in Spanish too, as a machine translation. Needs Exiled's Toolkit 0.53.0 or newer. Made for Survival Log 1.3.26018.
- 0.9.0: New look for every tooltip, in the same colors as the new Cooking Hub and Crafting Hub. Names and numbers line up, a recipe's materials show how many you have out of how many it takes, and the furniture an item is found in shows its picture. The tooltip's lines are now translated into Korean, Japanese, Russian and French. Made for Survival Log 1.3.25706.
- 0.8.27: Fixed: moving the mouse over items could make the bag stutter, most of all with long tooltips. Info Pack now does much less work while a tooltip follows the mouse, while a bag is open and while a screen is closed. Counting what you have at home is lighter too. Made for Survival Log 1.2.25264.
- 0.8.26: Fixed: with AetherStorage installed, Info Pack's lines could be missing from item tooltips on the bag and trade screens. AetherStorage renames those screens' files, which it shouldn't do. Needs Exiled's Toolkit 0.50.2 or later. Made for Survival Log 1.2.25264.
- 0.8.25: Fixed: the game's windows could freeze if something else kept changing the same tooltip as Info Pack. One player had a freeze when eating food from a storage with R, and this may be what caused it. Made for Survival Log 1.2.25264.
- 0.8.24: Now in Korean, Japanese, Russian and French too. These are machine translations. They need Exiled's Toolkit 0.47.0 or later. Made for Survival Log 1.2.24806.
- 0.8.23: In Chinese, tooltip times with two parts no longer have a space in the middle, and the places under Found in use the Chinese list comma. Made for Survival Log 1.2.24510.
- 0.8.22: Door armor is no longer marked as scrap. Pet food and animal feed show the game's lines for the pet or animal in place of Effects. In the shop and at workstations, food and drinks with their own numbers show those. Made for Survival Log 1.2.24330.
- 0.8.21: An item that makes a brew recipe drink on its own, like corn, shows that drink and its bottle size under Used in. Made for Survival Log 1.2.24311.
- 0.8.20: The days of food on the satiety hover now count every use of food like compressed biscuits and oatmeal. Made for Survival Log 1.1.21671.
- 0.8.19: Clearer wording in the settings, in the brewing lines on tooltips and in the brew panel. Made for Survival Log 1.1.20719.
- 0.8.18: Uses Exiled's Toolkit for its shared parts, so it now needs Exiled's Toolkit 0.19.0 or newer. Made for Survival Log 1.1.20719.
- 0.8.17: Clearer description for the CookingCodex setting.
- 0.8.16: Tooltips over another mod's window take that window's UI size (Exiled's Toolkit 0.10.0 or newer).
- 0.8.15: Less stutter, and no hitch when a save loads or the language changes.
- 0.8.14: Less stutter. Info Pack counts your home half as often and stops checking foods you have already eaten.
- 0.8.13: Neighbor Basket's station shows Info Pack tooltips with the progress each item adds.
- 0.8.12: Tooltips use the game's effect numbers, and hide the game's effect and home lines where Info Pack shows them.
- 0.8.11: The At home count shows on every tooltip again, without holding Shift.
- 0.8.10: What is in the neighbor's basket no longer counts as at home.
- 0.8.9: No more empty tooltips on the workbench for items with nothing to show until Shift is held.
- 0.8.8: Tooltips are shorter: only Effects and Freshness show until you hold Shift or Ctrl.
- 0.8.7: Item tooltips show in Storage Hub's panel too.
- 0.8.6: The cooking screen's tooltips start with the name in gold above the details, with no plain copy of the stats.
- 0.8.5: Shift and Ctrl work on Home tab tooltips, and Crafting Hub's buttons and materials get tooltips. See [CHANGELOG.md](CHANGELOG.md).
- 0.8.4: Item tooltips show on Storage Hub's Home tab too, beside a station or the bag.
- 0.8.3: A new look for the tooltip: a warm brown panel, amber section headings, round stat chips, a freshness bar and stat chips under each dish. Talents count in fuel and brew numbers right after a save loads. See [CHANGELOG.md](CHANGELOG.md).
- 0.8.2: Tooltips work while a station is open (generator, heater, brewing barrel, workbench and the rest), and the HUD stat bar lines also show in the Stats UI mod's tooltip. See [CHANGELOG.md](CHANGELOG.md).
- 0.8.1: Dishes under Used in are listed best first, by their stats added up. See [CHANGELOG.md](CHANGELOG.md).
- 0.8.0: Dishes under Used in show their cook time and what eating them does, and fuel shows how long it burns in a cooking pot, a heater and a fuel generator. See [CHANGELOG.md](CHANGELOG.md).
- 0.7.0: Brewable items show, under Used in, the drink and quality a barrel of only that item gives, and the satiety and mood each adds to a brew. See [CHANGELOG.md](CHANGELOG.md).
- 0.6.0: Tooltips say when an item is the food you are craving, how many more a relief request needs (with a star on the slot), and when you have never tried a food. Robot modules show their level and bait its kind. Hover a HUD stat bar to see how fast it drops and when it runs out, and the satiety bar for how many days the food at home lasts. Items relief requests ask for are no longer marked as scrap. See [CHANGELOG.md](CHANGELOG.md).
- 0.5.0: Item tooltips work like a small wiki, split into sections: effects, freshness, home count, what the item is used in, growing, and on Shift its value, what it is made from and breaks down into, its fuel value, where it is found and its description. Hold Ctrl for which storages hold an item. Each section can show always, only on Shift or never, in the order you choose. Tooltips stay on screen, and food about to spoil gets a badge on its slot. See [CHANGELOG.md](CHANGELOG.md).
- 0.4.1: After a game update, Mod Manager can tell you if this mod may need an update. Made for Survival Log 1.1.19131.
- 0.4.0: Settings can be changed on the Mod Manager's Mods screen without a restart, and turning a feature off takes away what it drew. Works with Exiled's Toolkit 0.4.0 or newer, which is optional.
- 0.3.2: The hide looted highlights setting is removed. The game's grey outline for searched containers works better, so the mod no longer touches container outlines. If your config file still lists HideLootedHighlights, it does nothing and can be deleted.
- 0.3.1: The mod's own tooltip lines and tags show in Chinese when the game is in Chinese, and the cfg descriptions use the same words. Built for game version 1.1.18902.
- 0.3.0: New planning badges: cards on the Survival Planning screen show how long they last (`3d`, `24h`) or `1x` for a one-time effect, so timed and permanent cards are easy to tell apart. It is on by default. Set `PlanningBadges` to `false` to turn it off.
- 0.2.2: The setting descriptions are shorter and plainer, and each one now has a Simplified Chinese line. No setting or default changed.
- 0.2.1: Hide looted highlights is turned off by default after a crash on expeditions, and reworked to hook a safer spot. If you used 0.2.0, your settings file still has it on: set `HideLootedHighlights` to `false` to turn it off.

## Build

This is a BepInEx 6 IL2CPP plugin. It compiles against BepInEx, the game's IL2CPP interop assemblies and Exiled's Toolkit, so a game install with BepInEx set up and started once is required. Those assemblies are not part of this repo. The .NET 8 SDK is required.

```
dotnet build src/InfoPack -c Release -p:GameDir="C:\path\to\Survival Log" -p:ToolkitDll="C:\path\to\ExiledToolkit.dll"
```

`GameDir` is the game folder and `ToolkitDll` is a built `ExiledToolkit.dll`. The defaults in the project file are local paths you will almost certainly need to override. The output DLL is at `src\InfoPack\bin\Release\InfoPack.dll`.

The unit tests cover the pure rules (home counts and where items are kept, brew tiers, the scrap rule, the planning badges and the tooltip settings) and need nothing from the game. They use a few files from Exiled's Toolkit's source, found from `ToolkitDll` (the folder its `bin\Release` sits in):

```
dotnet test tests/InfoPack.Tests -p:ToolkitDll="C:\path\to\ExiledToolkit.dll"
```

## License

MIT. Copyright (c) 2026 AnExiledDev. See [LICENSE](LICENSE).
