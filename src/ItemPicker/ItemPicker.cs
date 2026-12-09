using MelonLoader;
using MelonLoader.Utils;
using UnityEngine;
using Il2Cpp;
using System.Text;
using System.Text.RegularExpressions;
using Il2CppTLD.IntBackedUnit;


namespace ItemPicker
{
	public class ItemPickerMain : MelonMod
	{
        public static GameObject playerObject;
        public static int layerMask = 0;

        private const string CloneSuffix = "(Clone)";

        // custom list patterns, compiled once when the list loads
        private static readonly List<Regex> customPatterns = new List<Regex>();

        private class PickedType
        {
            public string prefabName;
            public string displayName;
            public int count;
        }

        public override void OnInitializeMelon()
		{
            layerMask |= 1 << 17; // gear layer		
            Settings.OnLoad();

            loadCustomItemList();
        }

		
        public override void OnUpdate()
		{
            if (InputManager.GetKeyDown(InputManager.m_CurrentContext, Settings.options.buttonPickSticks))
            {
                // no player in the main menu or while loading
                vp_FPSPlayer player = GameManager.GetVpFPSPlayer();
                if (player == null || player.Controller == null || player.Controller.m_Controller == null) return;

                Vector3 playerPosition = player.transform.position;
                RaycastHit[] sphereTargethit;
                sphereTargethit = Physics.SphereCastAll(playerPosition, Settings.options.pickupRadius, player.transform.TransformDirection(Vector3.down), player.Controller.m_Controller.height * 0.8f, layerMask);

                PlayerManager playerManager = GameManager.GetPlayerManagerComponent();
                bool pickSticks = Settings.options.pickupChoice == 0 || Settings.options.pickupChoice == 2;
                bool pickStones = Settings.options.pickupChoice == 1 || Settings.options.pickupChoice == 2;
                bool pickCustom = Settings.options.pickUpAdditionalItems && customPatterns.Count > 0;
                Settings.options.GetCalorieRates(out float calorieCostBase, out float calorieCostPerKg, out float calorieCostPerMeter);

                // an item with several colliders shows up more than once in the hits
                HashSet<int> seen = new HashSet<int>();
                List<PickedType> pickedTypes = new List<PickedType>();
                int stickCounter = 0, stoneCounter = 0, customCounter = 0;
                float calorieCost = 0f;

                foreach (RaycastHit hit in sphereTargethit)
                {
                    GearItem foundItem = hit.transform.gameObject.GetComponent<GearItem>();

                    if (!foundItem || !foundItem.enabled || foundItem.m_InPlayerInventory) continue;
                    if (!seen.Add(foundItem.GetInstanceID())) continue;

                    string prefabName = StripCloneSuffix(foundItem.name);
                    bool isStick = pickSticks && prefabName.Contains("GEAR_Stick");
                    bool isStone = !isStick && pickStones && prefabName.Contains("GEAR_Stone");
                    bool isCustom = !isStick && !isStone && pickCustom && MatchesCustomList(prefabName);
                    if (!isStick && !isStone && !isCustom) continue;

                    // read weight and distance before the item moves into the inventory
                    float weightKg = GetWeightKg(foundItem);
                    float distance = Vector3.Distance(playerPosition, foundItem.transform.position);
                    // the basic name adds the stack size, like "STONE (1)", so use the plain name
                    string displayName = foundItem.DisplayName;

                    playerManager.ProcessPickupItemInteraction(foundItem, false, false, false);

                    if (isStick) stickCounter++;
                    else if (isStone) stoneCounter++;
                    else customCounter++;

                    float itemCost = calorieCostBase + weightKg * calorieCostPerKg + distance * calorieCostPerMeter;
                    calorieCost += itemCost;

                    AddToPickedTypes(pickedTypes, prefabName, displayName);
                }

                int itemCount = stickCounter + stoneCounter + customCounter;
                if (itemCount == 0) return;

                int calories = Mathf.RoundToInt(calorieCost);
                Hunger hunger = GameManager.GetHungerComponent();
                if (calories > 0 && hunger != null)
                {
                    hunger.RemoveReserveCalories(calories);
                }

                MelonLogger.Msg("Picked up " + stickCounter + " sticks, " + stoneCounter + " stones and " + customCounter + " custom list items in radius of " + Settings.options.pickupRadius + " meter and spent " + calories + " calories.");

                if (Settings.options.showPickupMessages)
                {
                    ShowPickupMessage(pickedTypes, calories);
                }
            }
        }

        private static void AddToPickedTypes(List<PickedType> pickedTypes, string prefabName, string displayName)
        {
            foreach (PickedType type in pickedTypes)
            {
                if (string.Equals(type.prefabName, prefabName, StringComparison.OrdinalIgnoreCase))
                {
                    type.count++;
                    return;
                }
            }
            pickedTypes.Add(new PickedType { prefabName = prefabName, displayName = displayName, count = 1 });
        }

        // vanilla banners stay up 4 seconds, ours get 1.5x that
        private const float BannerSeconds = 6f;

        // how many item types fit on the one banner line before the rest become "+N MORE"
        private const int MaxBannerTypes = 3;

        // one banner per sweep, like "STICK (6), STONE (2) (-30 CAL)", with the icon of the type we picked up the most of
        private static void ShowPickupMessage(List<PickedType> pickedTypes, int calories)
        {
            // highest count first, ties keep the order they were picked up in
            List<PickedType> sorted = pickedTypes.OrderByDescending(type => type.count).ToList();

            StringBuilder text = new StringBuilder();
            int shown = Math.Min(sorted.Count, MaxBannerTypes);
            for (int i = 0; i < shown; i++)
            {
                if (i > 0) text.Append(", ");
                string name = string.IsNullOrEmpty(sorted[i].displayName) ? sorted[i].prefabName : sorted[i].displayName;
                text.Append(name.ToUpperInvariant()).Append(" (").Append(sorted[i].count).Append(")");
            }
            if (sorted.Count > shown) text.Append(" +").Append(sorted.Count - shown).Append(" MORE");
            text.Append(" (-").Append(calories).Append(" CAL)");

            GearMessage.AddMessage(sorted[0].prefabName, "PICKED UP", text.ToString(), BannerSeconds);
        }

        private static float GetWeightKg(GearItem item)
        {
            try
            {
                ItemWeight weight = item.GetItemWeightKG(false);
                return Mathf.Max(0f, weight.ToQuantity(1f));
            }
            catch (Exception e)
            {
                MelonLogger.Warning("Couldn't read the weight of " + item.name + ": " + e.Message);
                return 0f;
            }
        }

        private static bool MatchesCustomList(string prefabName)
        {
            foreach (Regex pattern in customPatterns)
            {
                if (pattern.IsMatch(prefabName)) return true;
            }
            return false;
        }

        internal static string StripCloneSuffix(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            name = name.Trim();
            while (name.EndsWith(CloneSuffix, StringComparison.Ordinal))
            {
                name = name.Substring(0, name.Length - CloneSuffix.Length).TrimEnd();
            }
            return name;
        }

        public static void loadCustomItemList()
        {
            customPatterns.Clear();

            string listPath = Path.Combine(MelonEnvironment.ModsDirectory, "ItemPicker", "ItemPickerCustomList.txt");

            if (File.Exists(listPath) && Settings.options.pickUpAdditionalItems)
            {
                foreach (string rawLine in File.ReadAllLines(listPath))
                {
                    string line = StripCloneSuffix(rawLine);
                    if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal)) continue;

                    // * in a line matches any text, everything else is literal
                    string pattern = "^" + Regex.Escape(line).Replace("\\*", ".*") + "$";
                    customPatterns.Add(new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant));
                }

                MelonLogger.Msg("Loaded custom list with " + customPatterns.Count + " items");
            }
        }
    }
}
