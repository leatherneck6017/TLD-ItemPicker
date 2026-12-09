# Changelog

All notable changes to **Item Picker** will be documented in this file.

## [1.1.0] - 08-Dec-26

### Added

- Lines in `ItemPickerCustomList.txt` can now use `*` as a wildcard, and matching ignores case. For example, `*cattail*` picks up every cattail item and `GEAR_Stone*` picks up anything whose name starts with GEAR_STONE. Names without `*` still have to match exactly, apart from case and the "(Clone)" the game adds. Blank lines and lines starting with `#` are skipped, so you can leave notes in the list.
- After a sweep, the game's own pickup banner now shows one line per item type, like "+6 STICK". You can turn this off with SHOW PICKUP MESSAGES in MOD SETTINGS.

### Changed

- The flat calorie cost is gone. Each item you pick up now costs a base amount plus extra for its weight and for how far away it was: BASE CALORIE COST (default 2) + weight in kg × CALORIE COST PER KG (default 10) + distance in m × CALORIE COST PER METER (default 1). None of the three sliders can go to zero, so picking up always costs at least 1 calorie per item.

- Item Picker has a new maintainer. Digitalzombie handed it over, and it's now looked after by leatherneck6017.
- Updated for The Long Dark v2.61 and MelonLoader v0.7.2.
- The settings page is now called ITEM PICKER, and your settings are saved in `Mods/ItemPicker/ItemPicker.json`. The custom item list now lives in `Mods/ItemPicker/ItemPickerCustomList.txt`. An existing `Mods/ItemPicker.json` and `Mods/ItemPickerCustomList.txt` are moved there the first time you run this version, so your options and list carry over.
- If the settings file ever gets corrupted, it's reset to defaults instead of leaving the mod without settings.

### Fixed

- An item that was both a stick or stone and on your custom list was picked up and counted twice. Each item is now picked up and counted only once per sweep, and that includes items with more than one collider.
- The description for ENABLE CUSTOM ITEM LIST named the wrong file. The list is `ItemPickerCustomList.txt`.
- Pressing the pick-up key on the main menu no longer logs an error.
- The pick-up message is only logged when something was actually picked up.
