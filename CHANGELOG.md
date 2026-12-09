# Changelog

All notable changes to **Item Picker** will be documented in this file.

## [1.1.0] - 08-Dec-26

### Changed

- Item Picker has a new maintainer. Digitalzombie handed it over, and it's now looked after by leatherneck6017.
- Updated for The Long Dark v2.61 and MelonLoader v0.7.2.
- The settings page is now called ITEM PICKER, and your settings are saved in `Mods/ItemPicker/ItemPicker.json`. The custom item list now lives in `Mods/ItemPicker/ItemPickerCustomList.txt`. An existing `Mods/ItemPicker.json` and `Mods/ItemPickerCustomList.txt` are moved there the first time you run this version, so your options and list carry over.
- If the settings file ever gets corrupted, it's reset to defaults instead of leaving the mod without settings.

### Fixed

- The description for ENABLE CUSTOM ITEM LIST named the wrong file. The list is `ItemPickerCustomList.txt`.
- Pressing the pick-up key on the main menu no longer logs an error.
- The pick-up message is only logged when something was actually picked up.
