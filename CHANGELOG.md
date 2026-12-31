# Changelog

## 0.10.1

- Hold Shift over a piece of furniture to see what it does once you place it: its size, what you can do with it and what that gives you, its power, and its storage. Turn it off with `Placed` in the settings.
- Now in Spanish too. This is a machine translation. For Spanish you need Exiled's Toolkit 0.53.1 or later.
- Made for Survival Log 1.3.26018.
- Needs Exiled's Toolkit 0.53.0 or newer.

## 0.9.0

- Made for Survival Log 1.3.25706.
- New look for every tooltip. It's flat, in the same colors as the new Cooking Hub and Crafting Hub. Names sit on the left and numbers on the right, so they're quick to read.
- A recipe's materials each get a line with a picture and how many you have at home out of how many it takes. The ones you're short of are orange.
- Found in shows a picture of each piece of furniture.
- The home count sits right in the At home heading.
- Long tooltips are a little shorter than before.
- Fixed: most of the tooltip's lines were still in English in Korean, Japanese, Russian and French. They're translated now.

## 0.8.27

- Made for Survival Log 1.2.25264.
- Fixed: moving the mouse over items could make the bag stutter, most of all with long tooltips. A tooltip that follows the mouse now takes much less work.
- Info Pack does much less work while a bag is open and nothing in it changes, and leaves closed screens alone.
- Holding or tapping the detail key redraws the tooltip faster.
- Counting what you have at home no longer goes looking for your storages each time. It only does that after your furniture changes.

## 0.8.26

- Made for Survival Log 1.2.25264.
- Fixed: with AetherStorage installed, Info Pack's lines could be missing from item tooltips on the bag and trade screens.
- AetherStorage swaps the game's bag and trade screens for its own copies and changes their file names. It shouldn't do that. Mods often find a screen by its file name, so renaming it can break any mod that works with that screen. The rename wasn't needed either, because AetherStorage's copy of the shop screen keeps its name. Info Pack now finds these screens even when they have been renamed, as long as you have Exiled's Toolkit 0.50.2 or later.

## 0.8.25

- Made for Survival Log 1.2.25264.
- Fixed: the game's windows could freeze if something else kept changing the same tooltip as Info Pack. One player had a freeze when eating food from a storage with R, and this may be what caused it.

## 0.8.24

- Now in Korean, Japanese, Russian and French too. These are machine translations. They need Exiled's Toolkit 0.47.0 or later.
- Made for Survival Log 1.2.24806.

## 0.8.23

- Made for Survival Log 1.2.24510. Needs Exiled's Toolkit 0.34.0 or newer.
- In Chinese, tooltip times with two parts (days and hours, or hours and minutes) no longer have a space in the middle, and the places under Found in use the Chinese list comma.

## 0.8.22

- Made for Survival Log 1.2.24330.
- Door armor is no longer marked as scrap. Shredding it gives back about what it trades for, but it is meant for your doors.
- Pet food and animal feed no longer show the animal's numbers as your Effects, and the game's lines for what the pet or animal gets stay on the tooltip.
- In the shop and at workstations, a dish or drink with its own numbers, like food from a mixed pot or a cocktail, now shows those under Effects, the same as in the backpack.

## 0.8.21

- Made for Survival Log 1.2.24311.
- An item that makes a brew recipe drink on its own, like corn, now shows that drink and its bottle size under Used in.

## 0.8.20

- Fixed: the days of food on the satiety hover counted only one use of food that has several, like compressed biscuits or oatmeal, so it showed far fewer days than you had.
- Made for Survival Log 1.1.21671.

## 0.8.19

- Clearer wording in the settings, in the brewing lines on tooltips and in the brew panel.
- Made for Survival Log 1.1.20719.

## 0.8.18

- Now uses Exiled's Toolkit for its shared parts, so it needs Exiled's Toolkit 0.19.0 or newer.
- Made for Survival Log 1.1.20719.

## 0.8.17

- Clearer description for the `CookingCodex` setting.
- Made for Survival Log 1.1.20151.

## 0.8.16

- Info Pack's tooltips over another mod's window now match the UI size that window has in Exiled's Toolkit 0.10.0 or newer, and follow a change right away.
- Tooltips on the game's screens keep their normal size.
- Made for Survival Log 1.1.19611.

## 0.8.15

- Less stutter while you play: Info Pack does much less work each frame and skips its updates when nothing has changed.
- No more hitch when a save loads or you change the game's language. Info Pack now gathers its item information a little at a time.
- Tooltips and the stat bars are redrawn only when what they show has changed.
- Made for Survival Log 1.1.19611.

## 0.8.14

- Less stutter. Info Pack counts your home half as often, spreads its work over more frames and stops checking foods you have already eaten.
- Made for Survival Log 1.1.19611.

## 0.8.13

- Other mods can now add a line under the item's name in Info Pack's tooltips. Neighbor Basket uses this to show how much progress an item adds.
- Made for Survival Log 1.1.19611.

## 0.8.12

- The Effects section on backpack and trade tooltips now shows the same numbers the game does.
- When Info Pack shows its Effects or At home section, the game's effect rows and home lines on the same tooltip are hidden. With a section set to Off, the game's lines show as before.
- The game's category, description and uses rows are restyled to match Info Pack's sections.
- Made for Survival Log 1.1.19611.

## 0.8.11

- The At home section shows on every tooltip again, without holding Shift or Ctrl. Ctrl still adds the per-storage list.
- Made for Survival Log 1.1.19131.

## 0.8.10

- The At home count, the Used in counts and the days of food on the satiety bar no longer include what you have put in the neighbor's basket.
- Made for Survival Log 1.1.19131.

## 0.8.9

- Fixed: on the workbench and in other mods' panels, an item with nothing to show until Shift was held got a tooltip with an empty middle. It now shows the item's name and the Shift hint only.
- Made for Survival Log 1.1.19131.

## 0.8.8

- Shorter tooltips: only Effects and Freshness show at first. Holding Shift or Ctrl shows the rest (At home, Used in, Growing and the notes now need the key too). Ctrl still adds the per-storage list. Each section can be set back to `Always` in the settings.
- Made for Survival Log 1.1.19131.

## 0.8.7

- Item tooltips show in Storage Hub's panel too (its item list, detail, rotting and keep lists), and show above the panel instead of under it.
- Made for Survival Log 1.1.19131.

## 0.8.6

- On the cooking screen, recipe and food tooltips now open with the name in gold, with the game's other lines (ingredients, what is missing, click hints) dimmed under it. The game's plain stat line is left out because the Effects section already shows those stats.
- Made for Survival Log 1.1.19131.

## 0.8.5

- Fixed: holding Shift or Ctrl did not expand or change a tooltip on Storage Hub's Home tab.
- Other mods can now add a tooltip to any button or label, with plain text or an item's details. Crafting Hub uses this for its materials, bell and amount buttons.
- Made for Survival Log 1.1.19131.

## 0.8.4

- Item tooltips show when you hover an item on Storage Hub's Home tab, beside a station or the bag. Other mods can get the same tooltip on their own item lists.
- Made for Survival Log 1.1.19131.

## 0.8.3

- New tooltip look, matching New Loop Plus, More Rewards and Cooking Hub: a warm brown panel with an amber line along the top, amber section headings, and round green and red stat chips.
- Freshness shows a bar of how much fresh time is left, coloured green, amber or red.
- Dishes under Used in show their stats as chips instead of a line of text.
- Fixed: fuel burn times and brewing numbers ignored your talents when a save was loaded before your character appeared.
- Fixed: polluted food showed its time left twice.
- Fixed: station tooltips could stay hidden after letting go of the mouse outside the window.
- Made for Survival Log 1.1.19131.

## 0.8.2

- Item tooltips now work while a station is open: the fuel generator, heater, brewing barrel, workbench, shredder, compressor, dye vat, material rack and rat cage. Items the station shows no tooltip for get one of their own.
- The HUD stat bar lines (how fast a stat drops, when it runs out, how long the food at home lasts) also show when the Stats UI mod replaces the game's stat tooltip.
- Made for Survival Log 1.1.19131.

## 0.8.1

- Dishes under Used in are sorted by what eating them gives in total (satiety, mood, energy, health and life added up), best first, so the three rows shown by default are the best dishes.
- Made for Survival Log 1.1.19131.

## 0.8.0

- Dishes under Used in: each dish an item cooks into now shows its cook time, like `Cooking, 15m`, and what eating it does on a second line, like `+30 Satiety, +5 Mood`.
- How long fuel burns: under Fuel, an item that burns shows how long one lasts in a cooking pot, a heater and a fuel generator, like `Cooks for 1h 51m` and `Runs a generator for 2d 2h`. When different models burn at different rates, it shows the range. Fuel saving talents count as they were when the world loaded.
- The Chinese brewing lines now use the game's word for mood.
- Made for Survival Log 1.1.19131.

## 0.7.0

- Brewing under Used in: an item that goes in a brewing barrel now shows the drink a barrel of only that item makes and its quality, like `Brewed alone, quality 0.10`, and what each one adds to any brew, like `In a barrel: 10 satiety, +1 mood each; 3 per bottle`. Quality is the batch's total mood over its total satiety, so a high-mood item lifts a mix and a negative-mood one drags it down. The thresholds and bottle size include your brewing talents as they were when the world loaded.
- Made for Survival Log 1.1.19131.

## 0.6.0

Info Pack now tells you what the game wants from you, and how long your stats and food last:

- Craving: the tooltip of the food you are craving says `You're craving this`.
- Relief requests: an item a relief request still needs says how many more, like `Relief request needs 3 more`, and gets a small gold star on its backpack slot.
- Never tried: food and drink you have never had say `Never tried`.
- Robot modules and trap bait: a robot module's tooltip shows its level, and a bait item shows what kind of bait it is, under Used in.
- Stat bars: hovering a stat bar on the HUD shows how much it drops per game hour and about how long until it is empty. It shows after about half a game hour of play.
- Food forecast: hovering the satiety bar also shows about how many days the food at home lasts you.

Other changes:

- Items a relief request asks for are no longer marked as scrap.
- New Features settings: `Wanted`, `NeverTried`, `StatRates` and `FoodForecast`, all on by default.
- Made for Survival Log 1.1.19131.

## 0.5.0

Item tooltips work like a small wiki now. Below the game's lines, Info Pack adds one block split into sections, each with a short heading:

- Effects: what the item does to satiety, mood, energy, health and life, green for gains and red for losses.
- Freshness: how long until it spoils, how long it keeps when fresh and what it rots into.
- At home: how many you have at home. Hold Ctrl to see which storages hold them.
- Used in: the workbench recipes, dishes and brewing that use it, and how many you can make now with what you have at home.
- Growing: for seeds, the grow time, harvest window, light need, cold resistance, yield and seed chance.
- Hold Shift for more: value and weight, what it is made from, what it breaks down into, its burn value as fuel, where it can be found and its description.

Other changes:

- New Tooltip settings: when each section shows (always, only while Shift is held, or never), the order of the sections, the two keys, keeping tooltips on screen and spoil badges.
- Tall tooltips no longer run off the bottom of the window.
- Food that spoils within a day gets a small coloured corner on its slot.
- Made for Survival Log 1.1.19131.

## 0.4.1

- After a game update, Mod Manager can tell you if this mod may need an update.
- Made for Survival Log 1.1.19131.

## 0.4.0

- Mod Manager's Mods screen links to this changelog.
- Settings changed on the Mod Manager's Mods screen take effect at once. Turning a feature off takes away what it drew on screen.
- Mod Manager's Mods screen shows the mod's name, description, category and links.
- Exiled's Toolkit 0.4.0 or newer is optional. With it, settings you change on the Mods screen take effect right away. Without it, they take effect the next time you start the game.

## 0.3.2

- The mod no longer touches container outlines, because the game's grey outline for searched containers works better.
- The `HideLootedHighlights` setting is removed. If your config file still lists it, it does nothing and can be deleted.

## 0.3.1

- First release.
- Shows what the game knows but never puts on screen: how many of an item you have at home, a trader's food stats, brew quality, scrap-only loot, ingredient info while cooking and how long planning cards last.
- Emptied containers stop staying highlighted.
