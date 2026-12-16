# Item Picker

[![Total Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-ItemPicker/total.svg?label=total%20downloads)](https://github.com/leatherneck6017/TLD-ItemPicker/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-ItemPicker/latest/total.svg?label=latest%20downloads)](https://github.com/leatherneck6017/TLD-ItemPicker/releases/latest)

<img width="960" height="540" alt="Item Picker" src="imgs/ItemPicker-thumbnail.png" />

Item Picker lets you scoop up sticks, stones and other small items around you with one key press, instead of picking them up one at a time. It can also skip the inspection screen when you pick things up by hand.

> **Heads-up for existing users:** There's no free option anymore. Every item you pick up with the hotkey costs calories, and the cost goes up with the item's weight and how far away it was. You choose how much with the CALORIE COST presets below.

Item Picker was originally made by [DigitalZombie (DZ)](https://github.com/DigitalzombieTLD). He's handed it over, and I'll be maintaining it now.

## Features

- **Hotkey sweep**: Press the PICK UP key (LEFT ALT by default) to pick up every stick, stone or custom list item within a radius around you. The radius goes from 0 to 25 m and defaults to 2 m.
- **Custom item list**: Besides sticks and stones, you can list other items in `Mods/ItemPicker/ItemPickerCustomList.txt`.
  - Put one item name per line, like `GEAR_CattailStalk`.
  - `*` is a wildcard that matches any text, and matching ignores case. For example, `*cattail*` picks up every cattail item, and `GEAR_Stone*` picks up anything whose name starts with GEAR_STONE.
  - A plain word without `*` picks up anything with that word in its gear name. For example, `casing` picks up both rifle and revolver casings, and `arrow` picks up arrows, arrowheads and arrow shafts. You don't need the GEAR_ part.
  - Blank lines and lines starting with `#` are skipped, so you can leave notes in the list.
  - Start a line with `!` to never pick up that exact item, like `!GEAR_Stone`. Exclusions use the exact GEAR_ name, work even when ENABLE CUSTOM ITEM LIST is off, and always win. They apply to sticks, stones and custom list items, but not plants.
- **Harvest plants** (optional): Turn on HARVEST PLANTS and the same key press also harvests plants in range, like reishi mushrooms, rose hips, cattails and old man's beard. It takes as long as harvesting them by hand and needs the usual tool. See Harvesting Plants below.
- **Calorie cost**: Each item picked up with the hotkey costs a base amount, plus extra for its weight and for how far away it was. See the presets below.
- **PICKED UP banner**: After a sweep, the game's pickup banner shows what you got, like "STICK (6), STONE (2) (-30 CAL)".
- **Skip inspection**: Optionally skip the inspection screen when you pick up sticks and stones by hand, or all "GEAR_" items.

## Calorie Cost

The cost for each item is:

**base + weight in kg × per kg + distance in m × per meter**

The CALORIE COST setting in MOD SETTINGS picks the rates (base / per kg / per meter):

| CALORIE COST | Base | Per kg | Per meter |
| :--- | :--- | :--- | :--- |
| LIGHT | 1 | 5 | 0.5 |
| REALISTIC (default) | 2 | 10 | 1 |
| HARDCORE | 4 | 20 | 2 |
| CUSTOM | Uses the sliders | Uses the sliders | Uses the sliders |

CUSTOM shows three sliders: BASE CALORIE COST, CALORIE COST PER KG and CALORIE COST PER METER. None of them can go to zero, so every item costs at least 1 calorie.

## Harvesting Plants

With HARVEST PLANTS turned on, the sweep also looks for plants you can harvest within the pickup radius. It skips any you've already harvested.

- **It takes time.** The sweep adds up the normal harvest time of every plant it found and shows the game's progress bar for that long. The plants are harvested when the bar finishes, and the game clock keeps running while you wait. Press ESC to cancel, or walk more than a couple of meters away, and nothing gets harvested. ESC during the harvest cancels it instead of opening the pause menu. Anything else the sweep already picked up stays picked up.
- **You need the tool.** If a plant needs a tool you aren't carrying, it's skipped and you get the game's usual error sound and message, once per sweep. The rest of the sweep carries on.
- **It's a normal harvest.** The plants are harvested with the game's own code, so they refresh and save like any plant you harvest by hand. The items go straight into your inventory without the inspection screen.
- **Calories.** Each plant costs the base amount plus extra for the weight you get and for how far away the plant was, same as the CALORIE COST presets.
- **The custom item list doesn't apply.** HARVEST PLANTS covers every plant in range, so you don't need to list them.

## PICKED UP Banner

After a sweep, one banner shows up with the header PICKED UP and a line like:

**STICK (6), STONE (2) (-30 CAL)**

Harvested plants show up on it too, and the game's own harvest banners are skipped while the sweep harvests.

- The item types are listed from the highest count down.
- The number in brackets after each name is how many of that item you picked up.
- The calorie amount at the end is the total cost of the sweep.
- The icon is the item type you picked up the most of.
- If you picked up more than three types, the line shows the top three and then "+N MORE" for the rest.
- It stays up for 6 seconds, a bit longer than a vanilla banner.
- You can turn it off with SHOW PICKUP MESSAGES.

## Settings

Open OPTIONS > MOD SETTINGS > ITEM PICKER. Settings are saved in `Mods/ItemPicker/ItemPicker.json`.

- PICK UP (default LEFT ALT): the key for the hotkey sweep.
- WHAT TO PICK (default STICKS AND STONES): STICKS, STONES, or STICKS AND STONES.
- PICKUP RADIUS (default 2 m): how far around you the sweep looks. From 0 to 25.
- CALORIE COST (default REALISTIC): LIGHT, REALISTIC, HARDCORE or CUSTOM. See Calorie Cost above.
- BASE CALORIE COST, CALORIE COST PER KG, CALORIE COST PER METER: your own rates. Only show up when CALORIE COST is set to CUSTOM.
- ENABLE CUSTOM ITEM LIST (default off): also picks up the items listed in `Mods/ItemPicker/ItemPickerCustomList.txt`.
- SKIP ITEMS YOU'VE CARRIED (default on): leaves items you've had in your inventory alone, like things you've placed or arranged at your base or Item Piles bundles, so the sweep only picks up items you've never owned. For example, it won't pick up curing items such as pine needles or saplings. A stick you drop yourself won't be swept back up, so pick it up by hand or turn this off.
- HARVEST PLANTS (default off): also harvests plants in range, like reishi mushrooms, rose hips, cattails and old man's beard. See Harvesting Plants above.
- SKIP INSPECTION ON PICK UP (default off): skips the inspection screen when you pick up sticks and stones by hand.
- SHOW PICKUP MESSAGES (default on): shows the PICKED UP banner after a sweep.
- SKIP EVERY ITEM INSPECTION (default off): skips the inspection screen for all "GEAR_" items. This one is untested.

If you used an older version, your old `Mods/ItemPicker.json` and `Mods/ItemPickerCustomList.txt` are moved into the `Mods/ItemPicker` folder the first time you run this version, so your settings and list carry over.

## Requirements

- The Long Dark (tested on v2.61)
- MelonLoader 0.7.2
- [ModSettings](https://github.com/DigitalzombieTLD/ModSettings)

## Installation

<details><summary>Instructions</summary>

1. Download the latest release and extract it.
2. Copy `ItemPicker.dll` into your game's `Mods` folder (for example, `E:\SteamLibrary\steamapps\common\TheLongDark\Mods`). If you already have an older `ItemPicker.dll` there, replace it. The mod creates its `Mods/ItemPicker` folder and `ItemPicker.json` the first time it runs. If you want to pick up other items, add them to `ItemPickerCustomList.txt` in that folder. The mod creates that file for you, with a few commented instructions, if it doesn't exist yet. It looks like this:

   ```
   TheLongDark
   └── Mods
       ├── ItemPicker.dll
       └── ItemPicker
           ├── ItemPicker.json
           └── ItemPickerCustomList.txt
   ```

3. Make sure ModSettings is installed too.
4. Launch the game and set your options under OPTIONS > MOD SETTINGS > ITEM PICKER.

</details>

## Credits

- [DigitalZombie (DZ)](https://github.com/DigitalzombieTLD) for creating Item Picker and handing it over
- Hinterland Studio for creating this amazing game
- Other TLD modders for inspiration and reference materials
- The TLD Modding Discord server for guidance, testing, and feedback
- Modding Framework and Libraries: MelonLoader, Harmony (HarmonyLib), Il2CppInterop, and ModSettings

## Building from Source

<details><summary>Instructions</summary>

1. Clone or open the project in Visual Studio / .NET SDK targeting `net6.0`.
2. Update `TLDPath` in `src/ItemPicker/ItemPicker.csproj` to point to your The Long Dark installation directory (currently set to `E:\SteamLibrary\steamapps\common\TheLongDark`).
3. Build the project so references from `$(TLDPath)\MelonLoader\net6\*.dll`, `$(TLDPath)\MelonLoader\Il2CppAssemblies\*.dll` and `$(TLDPath)\Mods\ModSettings.dll` resolve.
4. On a successful build, `BuildActions.targets` copies `ItemPicker.dll` into `Mods\` automatically.

</details>

## Issues

If you encounter any, please report them on the [GitHub Issues](https://github.com/leatherneck6017/TLD-ItemPicker/issues) page or contact me directly on the [TLD Modding Discord](https://discord.gg/tldmodding) (@leatherneck6017).

## AI Disclaimer

AI tools were consulted during the development of this mod as part of my learning process for exploring The Long Dark's IL2CPP APIs and troubleshooting. All code was tested and verified in-game.

## License

This project is open source and available under the [MIT License](LICENSE.txt).
