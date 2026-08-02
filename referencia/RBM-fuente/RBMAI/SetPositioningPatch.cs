using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(Formation))]
internal class SetPositioningPatch
{
	[HarmonyPrefix]
	[HarmonyPatch("SetPositioning")]
	private static bool PrefixSetPositioning(ref Formation __instance, ref int? unitSpacing)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.ArrangementOrder == ArrangementOrder.ArrangementOrderScatter)
		{
			unitSpacing = 2;
			if (__instance.QuerySystem != null && __instance.QuerySystem.IsRangedFormation)
			{
				unitSpacing = 4;
			}
		}
		return true;
	}
}
