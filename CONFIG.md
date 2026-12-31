# Info Pack settings

Settings live in `BepInEx\config\com.dev.survivallog.infopack.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, where they take effect at once, or edit the file while the game is closed. Delete the file to get the defaults back.

## Features

| Setting | Default | What it does |
| --- | --- | --- |
| `BaseCounts` | `true` | Item tooltips in the backpack, storage, trade and cooking windows get an `At home` section with how many of that item are in your backpack, every storage at home and the workbench drawer. Turn it off if you also use the ItemTotals mod, so tooltips don't show two counts. |
| `TradeStats` | `true` | Hovering an item the trader sells shows what it does to satiety, mood, energy, health and life. |
| `AlcoholQuality` | `true` | A brewed drink's tooltip shows its tier, like `Brew quality: 2 of 3` (1 is the lowest). While you set up a brew, the brew panel also shows the batch's quality score and the score each better tier needs. |
| `ScrapOnly` | `true` | Items only worth shredding get an `Only useful as scrap` line in their tooltip, a `Scrap` chip on their backpack slot and a `Scrap` tag in the pickup list. |
| `CookingCodex` | `true` | Hovering an ingredient in the cooking window adds its description and stats to the tooltip. Hovering a recipe does the same for the dish it makes. |
| `PlanningBadges` | `true` | Cards on the Survival Planning screen get a small badge on their picture. A timed card shows how long it lasts, like `3d` or `24h`. A card that takes effect once shows `1x`. Permanent cards get no badge. |
| `Wanted` | `true` | An item's tooltip says when it is the food you are craving, or how many more of it a relief request still needs. Items a relief request needs also get a star on their backpack slot. |
| `NeverTried` | `true` | Food and drink you have never had get a `Never tried` line in their tooltip. |
| `StatRates` | `true` | Hovering a stat bar on the HUD shows how much it drops per game hour and about how long until it is empty. The rate shows after about half a game hour of play. |
| `FoodForecast` | `true` | Hovering the satiety bar on the HUD shows about how many days the food at home lasts you, from the satiety of every food item at home and how fast you get hungry. Spoiling and cooking are left out. |

## Tooltip

| Setting | Default | What it does |
| --- | --- | --- |
| `DetailKey` | `LeftShift` | Hold this key over an item to see the sections set to `Detail`, and all the rows of long lists. The tooltip shows a hint like `Shift: more` when there is more to see. Either side of Shift, Ctrl or Alt works. |
| `WhereKey` | `LeftControl` | Hold this key over an item to see the whole tooltip, as `DetailKey` does, and which storages at home hold it and how many each one has, under the home count. Needs `BaseCounts`. Either side of Shift, Ctrl or Alt works. |
| `KeepOnScreen` | `true` | A tooltip that would run past an edge of the window, such as a tall one near the bottom, is moved back inside it. |
| `SpoilBadges` | `true` | Food in backpack and storage slots gets a small coloured corner when it is about to spoil: red when it spoils within a day, amber when it spoils within three days and half its shelf life is gone. |
| `Order` | `Effects, Fresh, Placed, Notes, Home, UsedIn, Grow, Value, MadeFrom, Breaks, Fuel, FoundIn, About` | The order of the sections in the Info Pack part of item tooltips, as section names separated by commas. Sections you leave out go after the ones you name, in their usual order. Unknown or repeated names are ignored. |

One setting per section says when it shows: `Always`, `Detail` (only while `DetailKey` or `WhereKey` is held) or `Off`. A section with nothing to say about an item is never drawn.

| Setting | Default | Section |
| --- | --- | --- |
| `Effects` | `Always` | Effects: what the item does to satiety, mood, energy, health and life. |
| `Fresh` | `Always` | Freshness: time left before the item spoils, how long it keeps when fresh and what it rots into. |
| `Placed` | `Detail` | When placed, for furniture: its size, what you can do with it, and its power and storage. |
| `Notes` | `Detail` | Info Pack's short notes, like `Only useful as scrap` and a brewed drink's quality. |
| `Home` | `Always` | At home: how many you have at home, with the per-storage list while `WhereKey` is held. Needs `BaseCounts`. |
| `UsedIn` | `Detail` | Used in: workbench recipes, dishes and brewing that use the item. |
| `Grow` | `Detail` | How it grows, for seeds: grow time, harvest window, light need, cold resistance, yield and seed chance. |
| `Value` | `Detail` | Value: trade value, weight, trade value per kg and satiety per kg. |
| `MadeFrom` | `Detail` | Made from: the recipes, plants and shredding that give the item. |
| `Breaks` | `Detail` | Breaks down into: what shredding, cutting or rotting turns the item into. |
| `Fuel` | `Detail` | Fuel: the item's burn value as fuel, and how long one burns in a cooking pot, a heater and a fuel generator. |
| `FoundIn` | `Detail` | Found in: the furniture the item can turn up in while searching, and where that furniture stands. |
| `About` | `Detail` | About: the item's description. |

On the Mod Manager's Mods screen, `Order` and the per-section settings are under the advanced settings.

Each piece works on its own, so turn off any you don't want and the rest keep working.

With every feature `false`, every section `Off` and `KeepOnScreen` and `SpoilBadges` `false`, the mod draws nothing and the log says every feature is off.
