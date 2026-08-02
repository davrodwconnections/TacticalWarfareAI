using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(BehaviorSkirmishLine))]
internal class OverrideBehaviorSkirmishLine
{
	[HarmonyPostfix]
	[HarmonyPatch("CalculateCurrentOrder")]
	private static void PostfixCalculateCurrentOrder(Formation ____mainFormation, ref FacingOrder ___CurrentFacingOrder)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (____mainFormation != null)
		{
			___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(____mainFormation.Direction);
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch("OnBehaviorActivatedAux")]
	private static void PostfixOnBehaviorActivatedAux(ref BehaviorSkirmishLine __instance)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
		((BehaviorComponent)__instance).Formation.SetFormOrder(FormOrder.FormOrderCustom(110f), true);
	}
}
