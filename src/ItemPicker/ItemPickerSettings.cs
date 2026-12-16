using System.IO;
using System.Reflection;
using UnityEngine;
using MelonLoader;
using MelonLoader.Utils;
using ModSettings;

namespace ItemPicker
{
    internal class ItemPickerSettingsMain : JsonModSettings
    {
        // keep the json in Mods/ItemPicker instead of the Mods root
        public ItemPickerSettingsMain() : base(Path.Combine("ItemPicker", "ItemPicker")) { }

        [Section("Keybind")]

		[Name("Pick up")]
		[Description("Pick up items in radius around you")]
		public KeyCode buttonPickSticks = KeyCode.LeftAlt;

		[Section("General")]

		[Name("What to pick")]
		[Description("Choose between stick, stones or sticks & stones")]
		[Choice("Sticks", "Stones", "Sticks and stones")]
		public int pickupChoice = 2;

		[Name("Pickup radius")]
		[Description("Choose the radius (sphere) around the player which gets searched for objects")]
		[Slider(0f, 25f)]
		public float pickupRadius = 2.0f;

		[Name("CALORIE COST")]
		[Description("Calories per item, as base / per kg / per meter. Light 1/5/0.5, Realistic 2/10/1, Hardcore 4/20/2. Custom uses the sliders below.")]
		[Choice("Light", "Realistic", "Hardcore", "Custom")]
		public int calorieCostPreset = PresetRealistic;

		[Name("BASE CALORIE COST")]
		[Description("Calories spent for each item you pick up, before weight and distance.")]
		[Slider(1f, 25f)]
		public float calorieCostBase = 2f;

		[Name("CALORIE COST PER KG")]
		[Description("Extra calories for each kg the picked up item weighs.")]
		[Slider(0.1f, 50f)]
		public float calorieCostPerKg = 10f;

		[Name("CALORIE COST PER METER")]
		[Description("Extra calories for each meter between you and the picked up item.")]
		[Slider(0.1f, 10f)]
		public float calorieCostPerMeter = 1f;

		[Name("Enable custom item list")]
		[Description("Picks up any (valid) item listed in the ItemPickerCustomList.txt")]
		public bool pickUpAdditionalItems = false;

		[Name("SKIP ITEMS YOU'VE CARRIED")]
		[Description("Leaves items you've had in your inventory alone, like things you've placed or arranged at your base or Item Piles bundles, so the sweep only picks up items you've never owned.")]
		public bool skipCarriedItems = true;

		[Name("HARVEST PLANTS")]
		[Description("Also harvests plants in the radius, like reishi mushrooms, rose hips, cattails and old man's beard. It takes as long as harvesting them by hand and needs the usual tool.")]
		public bool harvestPlants = false;

		[Section("Other")]

		[Name("Skip inspection on pick up")]
		[Description("Skips inspection on (manual) pick up and puts item directly into your inventory (sticks/stones)")]
		public bool skipInspect = false;

		[Name("SHOW PICKUP MESSAGES")]
		[Description("Shows the game's pickup banner after a sweep, like STICK (6), STONE (2) (-30 CAL).")]
		public bool showPickupMessages = true;

		[Name("Skip every item inspection")]
		[Description("Skips inspection on (manual) pick up for all \"GEAR_\" items (Warning: untested!)")]
		public bool skipInspectAll = false;

		internal const int PresetLight = 0;
		internal const int PresetRealistic = 1;
		internal const int PresetHardcore = 2;
		internal const int PresetCustom = 3;

		// base, per kg, per meter for LIGHT, REALISTIC and HARDCORE
		private static readonly float[,] presetValues =
		{
			{ 1f, 5f, 0.5f },
			{ 2f, 10f, 1f },
			{ 4f, 20f, 2f },
		};

		internal void GetCalorieRates(out float baseCost, out float perKg, out float perMeter)
		{
			if (calorieCostPreset >= PresetLight && calorieCostPreset <= PresetHardcore)
			{
				baseCost = presetValues[calorieCostPreset, 0];
				perKg = presetValues[calorieCostPreset, 1];
				perMeter = presetValues[calorieCostPreset, 2];
			}
			else
			{
				baseCost = calorieCostBase;
				perKg = calorieCostPerKg;
				perMeter = calorieCostPerMeter;
			}
		}

		protected override void OnChange(FieldInfo field, object oldValue, object newValue)
		{
			if (field.Name == nameof(calorieCostPreset))
			{
				RefreshFields((int)newValue);
				RefreshGUI();
			}
		}

		internal void RefreshFields() => RefreshFields(calorieCostPreset);

		private void RefreshFields(int preset)
		{
			bool custom = preset == PresetCustom;
			SetFieldVisible(nameof(calorieCostBase), custom);
			SetFieldVisible(nameof(calorieCostPerKg), custom);
			SetFieldVisible(nameof(calorieCostPerMeter), custom);
		}

		protected override void OnConfirm()
        {
            base.OnConfirm();
			ItemPickerMain.loadCustomItemList();
		}
    }

    internal static class Settings
    {
        private static readonly string[] customListTemplate =
        {
            "# Item Picker custom list",
            "# One item per line. A plain word picks up anything with it in the gear name,",
            "# so casing picks up rifle and revolver casings.",
            "# Use * for more control: GEAR_Cattail* only matches names starting with GEAR_Cattail.",
            "# Start a line with ! to never pick up that exact item, e.g. !GEAR_Stone",
            "# Not case sensitive. Lines starting with # are ignored.",
            "# Turn on ENABLE CUSTOM ITEM LIST in OPTIONS > MOD SETTINGS > ITEM PICKER.",
        };

        // write a starter list with instructions only, never over an existing one
        private static void CreateCustomListTemplate(string path)
        {
            try
            {
                if (File.Exists(path)) return;
                File.WriteAllLines(path, customListTemplate);
            }
            catch (Exception e)
            {
                MelonLogger.Warning("Couldn't create ItemPickerCustomList.txt: " + e.GetBaseException().Message);
            }
        }

        public static ItemPickerSettingsMain options;

        public static void OnLoad()
        {
            string dir = Path.Combine(MelonEnvironment.ModsDirectory, "ItemPicker");
            string dest = Path.Combine(dir, "ItemPicker.json");
            string legacy = Path.Combine(MelonEnvironment.ModsDirectory, "ItemPicker.json");
            Directory.CreateDirectory(dir);
            // move the old Mods/ItemPicker.json into the folder if we haven't already
            if (File.Exists(legacy) && !File.Exists(dest))
                File.Move(legacy, dest);
            // same for the custom item list
            string listDest = Path.Combine(dir, "ItemPickerCustomList.txt");
            string listLegacy = Path.Combine(MelonEnvironment.ModsDirectory, "ItemPickerCustomList.txt");
            if (File.Exists(listLegacy) && !File.Exists(listDest))
                File.Move(listLegacy, listDest);
            CreateCustomListTemplate(listDest);
            try
            {
                options = new ItemPickerSettingsMain();
            }
            catch (Exception e)
            {
                // an unreadable json would leave us with no settings, so start fresh
                MelonLogger.Warning("Couldn't read ItemPicker.json, resetting to defaults: " + e.GetBaseException().Message);
                if (File.Exists(dest))
                    File.Delete(dest);
                options = new ItemPickerSettingsMain();
            }
            options.AddToModSettings("Item Picker");
            options.RefreshFields();
            ItemPickerMain.loadCustomItemList();
		}
    }
}
