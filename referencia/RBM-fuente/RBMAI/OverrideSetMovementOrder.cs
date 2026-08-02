using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(Formation))]
internal class OverrideSetMovementOrder
{
	[HarmonyPrefix]
	[HarmonyPatch("SetMovementOrder")]
	private static bool PrefixSetOrder(Formation __instance, ref MovementOrder input)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (__instance == null || __instance.IsDeployment || __instance.QuerySystem == null || Mission.Current == null)
			{
				return true;
			}
			if (Mission.Current.IsFieldBattle && (int)((MovementOrder)(ref input)).OrderType == 4 && __instance.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null)
			{
				input = MovementOrder.MovementOrderChargeToTarget(__instance.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation);
			}
			return true;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
