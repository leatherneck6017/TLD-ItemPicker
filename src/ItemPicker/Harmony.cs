using System;
using MelonLoader;
using HarmonyLib;
using UnityEngine;
using Il2Cpp;

namespace ItemPicker
{
	[HarmonyPatch(typeof(PlayerManager), "InteractiveObjectsProcessInteraction")]
	public class ExecuteInteractAction
	{
		public static bool Prefix(ref PlayerManager __instance)
		{
			if(Settings.options.skipInspect && __instance.HasInteractiveObjectUnderCrossHair())
			{
				GameObject objectUnderCrosshair = __instance.GetInteractiveObjectUnderCrosshairs(20f);

                if (Settings.options.skipInspectAll)
				{
					if(objectUnderCrosshair.name.Contains("GEAR_") && !objectUnderCrosshair.name.Contains("CardGame"))
					{
						GameManager.GetPlayerManagerComponent().ProcessPickupItemInteraction(objectUnderCrosshair.GetComponent<GearItem>(), false, false, false);
						return false;
					}
				}
				else
				{
					if(objectUnderCrosshair.name.Contains("GEAR_Stick")|| objectUnderCrosshair.name.Contains("GEAR_Stone"))
					{
						GameManager.GetPlayerManagerComponent().ProcessPickupItemInteraction(objectUnderCrosshair.GetComponent<GearItem>(), false, false, false);
						return false;
					}
				}
			}

			// if object is not the cardgame             
			return true;
		}
	}

	// while Item Picker harvests, the items go straight into the inventory instead of the inspect screen
	[HarmonyPatch(typeof(Harvestable), nameof(Harvestable.EnterInspectMode))]
	internal static class HarvestableEnterInspectMode
	{
		internal static bool Prefix(Harvestable __instance, GearItem gearPrefab)
		{
			if (!ItemPickerMain.harvesting) return true;

			ItemPickerMain.DeliverHarvest(__instance, gearPrefab);
			return false;
		}
	}

	// the sweep shows its own banner, so skip the game's one per harvested item
	[HarmonyPatch(typeof(Harvestable), nameof(Harvestable.ShowItemMessage))]
	internal static class HarvestableShowItemMessage
	{
		internal static bool Prefix()
		{
			return !ItemPickerMain.harvesting;
		}
	}

	// ESC cancels a running plant harvest instead of opening the pause menu
	[HarmonyPatch(typeof(InputManager), nameof(InputManager.CanInvokePauseMenu))]
	internal static class InputManagerCanInvokePauseMenu
	{
		internal static bool Prefix(ref bool __result)
		{
			if (!ItemPickerMain.BlockPauseMenu) return true;

			__result = false;
			return false;
		}
	}
}