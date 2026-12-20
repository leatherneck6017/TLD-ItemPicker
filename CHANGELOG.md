# Changelog

All notable changes to **Item Picker** will be documented in this file.

## [1.2.3] - 19-Dec-26

### Fixed

- With SKIP ITEMS YOU'VE CARRIED on, arrows you fired and stones you threw were skipped by the hotkey sweep, because the game treats them as items you've carried. They now count as never owned again, so the sweep picks them back up. Thrown torches and flares are still skipped.

## [1.2.2] - 16-Dec-26

### Added

- New SKIP ITEMS YOU'VE CARRIED setting in MOD SETTINGS (on by default). When it's on, the hotkey sweep leaves items you've had in your inventory alone, like things you've placed or arranged at your base or Item Piles bundles. That goes for sticks, stones and custom list items, so the sweep only picks up items you've never owned and you don't pay calories for your stored stuff. Plants and `!` exclusions aren't affected. Keep in mind that a stick you drop yourself counts as carried too, so the sweep won't pick it back up. Pick it up by hand, or turn the setting off if you'd rather the sweep grab dropped items.
- You can now exclude items in `Mods/ItemPicker/ItemPickerCustomList.txt` by starting a line with `!`, like `!GEAR_Stone`. The hotkey sweep never picks up that exact item, whether it's a stick, a stone or a custom list item, so it isn't counted or charged either. Exclusions use the exact GEAR_ name, ignore case and "(Clone)", always win over the list, and work even when ENABLE CUSTOM ITEM LIST is off. Plants aren't affected.

### Changed

- The setting descriptions in MOD SETTINGS are no longer in all caps, and the SHOW PICKUP MESSAGES description now matches the single banner per sweep.

## [1.2.1] - 14-Dec-26

### Changed

- Custom list lines without `*` now match anywhere in the gear name, so you don't need the GEAR_ part. For example, `casing` picks up rifle and revolver casings. Lines with `*` work like before.

### Fixed

- The settings reset fallback no longer errors when the settings file doesn't exist.

## [1.2.0] - 10-Dec-26

### Added

- New HARVEST PLANTS setting in MOD SETTINGS (off by default). When it's on, the hotkey sweep also harvests plants in your pickup radius that you haven't harvested yet, like reishi mushrooms, rose hips, cattails and old man's beard.
  - It takes as long as harvesting them by hand. The sweep adds up each plant's normal harvest time and runs the game's own progress bar for that long. The plants are harvested when the bar finishes. Press ESC to cancel, or walk away from where you started, and nothing gets harvested. ESC during the harvest cancels it instead of opening the pause menu, and the harvest is also canceled if the pause menu or another screen opens.
  - Plants are harvested with the game's own harvest code, so they refresh and save just like a plant you harvested yourself.
  - If a plant needs a tool you aren't carrying, it's skipped and you get the game's usual error sound and message once for the sweep. Your other items and plants still get picked up.
  - The harvested items go straight into your inventory without the inspection screen, and they show up on the one PICKED UP banner, like "STICK (6), REISHI MUSHROOM (3) (-30 CAL)", instead of the game's own harvest banners.
  - Each plant costs calories like any other item: the base amount, plus extra for the weight you get and for how far away the plant was.
  - The custom item list doesn't apply to plants. HARVEST PLANTS covers every plant in range.

## [1.1.1] - 09-Dec-26

### Added

- If `Mods/ItemPicker/ItemPickerCustomList.txt` doesn't exist, the mod now creates it for you, with a few commented lines explaining how the list works. An existing list is never overwritten.

## [1.1.0] - 09-Dec-26

### Added

- Lines in `ItemPickerCustomList.txt` can now use `*` as a wildcard, and matching ignores case. For example, `*cattail*` picks up every cattail item and `GEAR_Stone*` picks up anything whose name starts with GEAR_STONE. Names without `*` still have to match exactly, apart from case and the "(Clone)" the game adds. Blank lines and lines starting with `#` are skipped, so you can leave notes in the list.
- After a sweep, the game's own pickup banner now shows what you picked up, with the header PICKED UP and one line like "STICK (6), STONE (2) (-30 CAL)" underneath. The calorie amount at the end is the total cost of the sweep. The types are listed from the highest count down, and the icon is the type you picked up the most of. If you picked up more than three types, the line shows the top three and then "+N MORE" for the rest. You can turn the banner off with SHOW PICKUP MESSAGES in MOD SETTINGS.

### Changed

- Picking up items with the hotkey always costs calories now. There's no free option anymore. The old flat calorie cost is gone, and each item you pick up costs a base amount plus extra for its weight and for how far away it was. You pick how much with the new CALORIE COST setting in MOD SETTINGS:
  - LIGHT: 1 base, 5 per kg, 0.5 per meter
  - REALISTIC (default): 2 base, 10 per kg, 1 per meter
  - HARDCORE: 4 base, 20 per kg, 2 per meter
  - CUSTOM: shows the BASE CALORIE COST, CALORIE COST PER KG and CALORIE COST PER METER sliders so you can set your own values. None of the three sliders can go to zero, so picking up always costs at least 1 calorie per item.
- The pickup banner now stays up 6 seconds instead of the usual 4, so you've got a bit more time to read it. This only affects Item Picker's banners. It's also one banner for the whole sweep now, because when several banners are queued the game cuts each one short after about 2 seconds.

- Item Picker has a new maintainer. Digitalzombie handed it over, and it's now looked after by leatherneck6017.
- Updated for The Long Dark v2.61 and MelonLoader v0.7.2.
- The settings page is now called ITEM PICKER, and your settings are saved in `Mods/ItemPicker/ItemPicker.json`. The custom item list now lives in `Mods/ItemPicker/ItemPickerCustomList.txt`. An existing `Mods/ItemPicker.json` and `Mods/ItemPickerCustomList.txt` are moved there the first time you run this version, so your options and list carry over.
- If the settings file ever gets corrupted, it's reset to defaults instead of leaving the mod without settings.

### Fixed

- An item that was both a stick or stone and on your custom list was picked up and counted twice. Each item is now picked up and counted only once per sweep, and that includes items with more than one collider.
- The description for ENABLE CUSTOM ITEM LIST named the wrong file. The list is `ItemPickerCustomList.txt`.
- Pressing the pick-up key on the main menu no longer logs an error.
- The pick-up message is only logged when something was actually picked up.
