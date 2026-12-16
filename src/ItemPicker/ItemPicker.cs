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

        // exact gear names from ! lines in the custom list, never picked up by the sweep
        private static readonly HashSet<string> customExclusions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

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

		
        // everything one sweep collects, so the banner and calories can wait for the plant harvest
        private class SweepState
        {
            public List<PickedType> pickedTypes = new List<PickedType>();
            public int stickCounter, stoneCounter, customCounter, plantCounter;
            public float calorieCost;
            public float calorieCostBase, calorieCostPerKg, calorieCostPerMeter;
            public Vector3 startPosition;
            public List<Harvestable> targets = new List<Harvestable>();
            public float duration, elapsed;
        }

        // a plant harvest that is still running its progress bar
        private static SweepState pending;

        // true only while we call Harvestable.Harvest() ourselves, the patches in Harmony.cs check it
        internal static bool harvesting;
        private static bool harvestingSecondary;
        private static SweepState harvestState;
        private static float harvestDistance;

        // walking further than this from where the harvest started cancels it
        private const float MaxHarvestMoveMeters = 2f;

        // a harvest ends a bit early when the game's bar and our timer drift apart by a frame or two
        private const float BarDriftSeconds = 0.25f;

        public override void OnUpdate()
		{
            if (pending != null)
            {
                UpdatePendingHarvest();
                return;
            }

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

                SweepState state = new SweepState();
                state.startPosition = playerPosition;
                Settings.options.GetCalorieRates(out state.calorieCostBase, out state.calorieCostPerKg, out state.calorieCostPerMeter);

                // an item with several colliders shows up more than once in the hits
                HashSet<int> seen = new HashSet<int>();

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
                    if (customExclusions.Contains(prefabName)) continue;

                    if (Settings.options.skipStacks && IsStack(foundItem)) continue;

                    // read weight and distance before the item moves into the inventory
                    float weightKg = GetWeightKg(foundItem);
                    float distance = Vector3.Distance(playerPosition, foundItem.transform.position);
                    // the basic name adds the stack size, like "STONE (1)", so use the plain name
                    string displayName = foundItem.DisplayName;

                    playerManager.ProcessPickupItemInteraction(foundItem, false, false, false);

                    if (isStick) state.stickCounter++;
                    else if (isStone) state.stoneCounter++;
                    else state.customCounter++;

                    state.calorieCost += state.calorieCostBase + weightKg * state.calorieCostPerKg + distance * state.calorieCostPerMeter;

                    AddToPickedTypes(state.pickedTypes, prefabName, displayName, 1);
                }

                if (Settings.options.harvestPlants) FindHarvestTargets(state, playerPosition);

                if (state.targets.Count > 0 && StartHarvestBar(state))
                {
                    // the banner and calories wait until the harvest is done or canceled
                    pending = state;
                    return;
                }

                FinishSweep(state);
            }
        }

        // bundles from Item Piles or Stack Manager are one item with more than one unit
        private static bool IsStack(GearItem item)
        {
            StackableItem stack = item.GetComponent<StackableItem>();
            return stack && stack.m_Units > 1;
        }

        // the sweep's last step: spend the calories, log it and show the one banner
        private static void FinishSweep(SweepState state)
        {
            int itemCount = state.stickCounter + state.stoneCounter + state.customCounter + state.plantCounter;
            if (itemCount == 0) return;

            int calories = Mathf.RoundToInt(state.calorieCost);
            Hunger hunger = GameManager.GetHungerComponent();
            if (calories > 0 && hunger != null)
            {
                hunger.RemoveReserveCalories(calories);
            }

            MelonLogger.Msg("Picked up " + state.stickCounter + " sticks, " + state.stoneCounter + " stones, " + state.customCounter + " custom list items and " + state.plantCounter + " plants in radius of " + Settings.options.pickupRadius + " meter and spent " + calories + " calories.");

            if (Settings.options.showPickupMessages && state.pickedTypes.Count > 0)
            {
                ShowPickupMessage(state.pickedTypes, calories);
            }
        }

        // Harvestables in range that aren't harvested yet and that you carry the tool for
        private static void FindHarvestTargets(SweepState state, Vector3 playerPosition)
        {
            var all = HarvestableManager.m_Harvestables;
            if (all == null) return;

            float radius = Settings.options.pickupRadius;
            List<string> missingToolTexts = new List<string>();
            bool missingTool = false;

            for (int i = 0; i < all.Count; i++)
            {
                Harvestable harvestable = all[i];
                if (!harvestable || harvestable.IsHarvested() || !harvestable.gameObject.activeInHierarchy) continue;
                if (Vector3.Distance(playerPosition, harvestable.transform.position) > radius) continue;

                // same check the game's hold interaction does before it lets you start
                if (!harvestable.HasToolRequired())
                {
                    missingTool = true;
                    string text = RequiredToolMessage(harvestable);
                    if (!missingToolTexts.Contains(text)) missingToolTexts.Add(text);
                    continue;
                }

                state.targets.Add(harvestable);
                state.duration += GetHoldSeconds(harvestable);
            }

            if (missingTool) ShowMissingToolError(missingToolTexts);
        }

        // the plant's own hold time, the one the game's progress bar uses
        private static float GetHoldSeconds(Harvestable harvestable)
        {
            HarvestableInteraction interaction = harvestable.GetComponent<HarvestableInteraction>();
            if (!interaction) return 0f;
            return interaction.HoldTime > 0f ? interaction.HoldTime : interaction.m_DefaultHoldTime;
        }

        private static string RequiredToolMessage(Harvestable harvestable)
        {
            string key = harvestable.m_RequiredToolText;
            string text = string.IsNullOrEmpty(key) ? null : Localization.Get(key);
            return string.IsNullOrEmpty(text) ? "YOU DON'T HAVE THE TOOL TO HARVEST THIS" : text;
        }

        // the error sound and HUD message the game gives when you try to harvest without the tool, once per sweep
        private static void ShowMissingToolError(List<string> texts)
        {
            GameAudioManager.PlayGUIError();
            foreach (string text in texts)
            {
                HUDMessage.AddMessage(text, false, false);
            }
        }

        // the game's own item progress bar, as long as the harvests would take if you did them one by one
        private static bool StartHarvestBar(SweepState state)
        {
            if (!InterfaceManager.TryGetPanel<Panel_HUD>(out Panel_HUD hud) || !hud)
            {
                MelonLogger.Warning("Couldn't find the HUD to show the harvest progress, skipping plants.");
                return false;
            }

            string label = null;
            foreach (Harvestable harvestable in state.targets)
            {
                HarvestableInteraction interaction = harvestable.GetComponent<HarvestableInteraction>();
                if (interaction && !string.IsNullOrEmpty(interaction.HoldText))
                {
                    label = interaction.HoldText;
                    break;
                }
            }
            if (string.IsNullOrEmpty(label)) label = "HARVESTING";

            state.elapsed = 0f;
            hud.StartItemProgressBar(state.duration, label, null, null);
            return true;
        }

        // after ESC cancels a harvest, keep the pause menu away until ESC is released, in case the game reads it after us
        private static bool blockPauseUntilEscapeReleased;

        internal static bool BlockPauseMenu
        {
            get
            {
                if (pending != null) return true;
                if (!blockPauseUntilEscapeReleased) return false;
                if (EscapeHeld()) return true;
                blockPauseUntilEscapeReleased = false;
                return false;
            }
        }

        private static bool EscapePressed()
        {
            return InputManager.GetEscapePressed(InputManager.m_CurrentContext) || InputManager.GetPauseMenuTogglePressed(InputManager.m_CurrentContext);
        }

        private static bool EscapeHeld()
        {
            return Input.GetKey(KeyCode.Escape);
        }

        private static void UpdatePendingHarvest()
        {
            SweepState state = pending;

            vp_FPSPlayer player = GameManager.GetVpFPSPlayer();
            bool cancel = player == null;

            if (!cancel)
            {
                cancel = Vector3.Distance(player.transform.position, state.startPosition) > MaxHarvestMoveMeters;
            }

            // ESC, the pause menu or any other screen that takes over the game cancels the harvest
            if (!cancel && (EscapePressed() || GameManager.m_IsPaused || InterfaceManager.IsOverlayActiveImmediate()))
            {
                cancel = true;
                if (EscapePressed()) blockPauseUntilEscapeReleased = true;
            }

            // the game's bar goes away if something else cancels it
            if (!cancel && state.duration - state.elapsed > BarDriftSeconds)
            {
                cancel = !InterfaceManager.TryGetPanel<Panel_HUD>(out Panel_HUD hud) || !hud || !hud.IsItemProgressBarActive();
            }

            if (cancel)
            {
                pending = null;
                CancelHarvestBar();
                FinishSweep(state);
                return;
            }

            // the game's own hold timer uses the same clock, so it stops while the game is paused
            state.elapsed += Time.deltaTime;
            if (state.elapsed < state.duration) return;

            pending = null;
            CancelHarvestBar();
            HarvestTargets(state);
            FinishSweep(state);
        }

        private static void CancelHarvestBar()
        {
            if (InterfaceManager.TryGetPanel<Panel_HUD>(out Panel_HUD hud) && hud && hud.IsItemProgressBarActive())
            {
                hud.CancelItemProgressBar();
            }
        }

        // run the game's own Harvest() for each plant, so refresh time, saving and achievements stay vanilla
        private static void HarvestTargets(SweepState state)
        {
            vp_FPSPlayer player = GameManager.GetVpFPSPlayer();
            if (player == null) return;
            Vector3 playerPosition = player.transform.position;

            List<string> missingToolTexts = new List<string>();

            foreach (Harvestable harvestable in state.targets)
            {
                // gone, already harvested or on the way to being unloaded
                if (!harvestable || harvestable.IsHarvested() || !harvestable.gameObject.activeInHierarchy) continue;

                if (!harvestable.HasToolRequired())
                {
                    string text = RequiredToolMessage(harvestable);
                    if (!missingToolTexts.Contains(text)) missingToolTexts.Add(text);
                    continue;
                }

                harvestDistance = Vector3.Distance(playerPosition, harvestable.transform.position);
                state.calorieCost += state.calorieCostBase + harvestDistance * state.calorieCostPerMeter;
                state.plantCounter++;

                harvestState = state;
                harvesting = true;
                try
                {
                    harvestable.Harvest();
                }
                catch (Exception e)
                {
                    MelonLogger.Warning("Couldn't harvest " + harvestable.name + ": " + e.Message);
                }
                finally
                {
                    harvesting = false;
                    harvestingSecondary = false;
                    harvestState = null;
                }
            }

            if (missingToolTexts.Count > 0) ShowMissingToolError(missingToolTexts);
        }

        // Harmony.cs sends Harvestable.EnterInspectMode here while we harvest: put the items straight into the inventory instead of opening the inspect screen
        internal static void DeliverHarvest(Harvestable harvestable, GearItem gearPrefab)
        {
            SweepState state = harvestState;
            if (state == null) return;

            bool secondary = harvestingSecondary;
            GearItem prefab = null;
            int count = 0;

            if (!secondary && harvestable.m_InspectItem)
            {
                // the game spawns the one inspect item in place of the primary
                prefab = harvestable.m_InspectItem;
                count = 1;
            }
            else if (gearPrefab)
            {
                prefab = gearPrefab;
                count = secondary ? harvestable.m_NumSecondary : harvestable.m_NumPrimary;
            }

            if (prefab && count > 0)
            {
                PlayerManager playerManager = GameManager.GetPlayerManagerComponent();
                GearItem item = playerManager.InstantiateItemAtPlayersFeet(prefab.name, count);
                if (item)
                {
                    item.m_HarvestedByPlayer = true;

                    // read these before the item moves into the inventory
                    string prefabName = StripCloneSuffix(item.name);
                    string displayName = item.DisplayName;
                    float weightKg = GetWeightKg(item);

                    playerManager.ProcessPickupItemInteraction(item, false, false, false);

                    state.calorieCost += weightKg * state.calorieCostPerKg;
                    AddToPickedTypes(state.pickedTypes, prefabName, displayName, count);
                }
                else
                {
                    MelonLogger.Warning("Couldn't spawn " + prefab.name + " for the harvest.");
                }
            }

            // the second item has its own inspect step in the game, so run it right after the first
            if (!secondary)
            {
                harvestingSecondary = true;
                try
                {
                    harvestable.MaybeShowSecondaryItem();
                }
                finally
                {
                    harvestingSecondary = false;
                }
            }
        }

        private static void AddToPickedTypes(List<PickedType> pickedTypes, string prefabName, string displayName, int count)
        {
            foreach (PickedType type in pickedTypes)
            {
                if (string.Equals(type.prefabName, prefabName, StringComparison.OrdinalIgnoreCase))
                {
                    type.count += count;
                    return;
                }
            }
            pickedTypes.Add(new PickedType { prefabName = prefabName, displayName = displayName, count = count });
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
            customExclusions.Clear();

            string listPath = Path.Combine(MelonEnvironment.ModsDirectory, "ItemPicker", "ItemPickerCustomList.txt");

            // exclusions are read even when the custom list is off
            if (File.Exists(listPath))
            {
                foreach (string rawLine in File.ReadAllLines(listPath))
                {
                    string line = StripCloneSuffix(rawLine);
                    if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal)) continue;

                    if (line.StartsWith("!", StringComparison.Ordinal))
                    {
                        string excluded = StripCloneSuffix(line.Substring(1));
                        if (excluded.Length > 0) customExclusions.Add(excluded);
                        continue;
                    }

                    if (!Settings.options.pickUpAdditionalItems) continue;

                    // * matches any text; a line without * matches anywhere in the name
                    string pattern = line.Contains("*")
                        ? "^" + Regex.Escape(line).Replace("\\*", ".*") + "$"
                        : Regex.Escape(line);
                    customPatterns.Add(new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant));
                }

                if (Settings.options.pickUpAdditionalItems)
                    MelonLogger.Msg("Loaded custom list with " + customPatterns.Count + " items");
            }
        }
    }
}
