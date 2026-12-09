using MelonLoader;

[assembly: MelonInfo(typeof(ItemPicker.ItemPickerMain), "Item Picker", "1.1.0", "leatherneck6017")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
// ModSettings has to load first so its settings page can be created
[assembly: MelonAdditionalDependencies("ModSettings")]
