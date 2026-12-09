using MelonLoader;

[assembly: MelonInfo(typeof(ItemPicker.ItemPickerMain), "ItemPicker", "1.1.0", "Digitalzombie, leatherneck6017")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
// ModSettings has to load first so its settings page can be created
[assembly: MelonAdditionalDependencies("ModSettings")]
