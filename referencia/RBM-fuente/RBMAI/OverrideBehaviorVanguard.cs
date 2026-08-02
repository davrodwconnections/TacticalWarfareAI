using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(BehaviorVanguard))]
internal class OverrideBehaviorVanguard
{
	private static readonly MethodInfo CalculateCurrentOrderMethod = typeof(BehaviorVanguard).GetMethod("CalculateCurrentOrder", BindingFlags.Instance | BindingFlags.NonPublic);

	[HarmonyPrefix]
	[HarmonyPatch("TickOccasionally")]
	private static bool PrefixTickOccasionally(ref MovementOrder ____currentOrder, ref FacingOrder ___CurrentFacingOrder, BehaviorVanguard __instance)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Invalid comparison between Unknown and I4
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		CalculateCurrentOrderMethod.Invoke(__instance, new object[0]);
		((BehaviorComponent)__instance).Formation.SetMovementOrder(____currentOrder);
		((BehaviorComponent)__instance).Formation.SetFacingOrder(___CurrentFacingOrder);
		if (((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null)
		{
			Vec2 cachedAveragePosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition;
			WorldPosition cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition;
			if (((Vec2)(ref cachedAveragePosition)).DistanceSquared(((WorldPosition)(ref cachedMedianPosition)).AsVec2) > 1600f && ((BehaviorComponent)__instance).Formation.QuerySystem.UnderRangedAttackRatio > 0.2f - (((int)((BehaviorComponent)__instance).Formation.ArrangementOrder.OrderEnum == 3) ? 0.1f : 0f))
			{
				((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderSkein);
				goto IL_00f5;
			}
		}
		((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderSkein);
		goto IL_00f5;
		IL_00f5:
		return false;
	}

	[HarmonyPrefix]
	[HarmonyPatch("OnBehaviorActivatedAux")]
	private static void PostfixOnBehaviorActivatedAux(ref MovementOrder ____currentOrder, ref FacingOrder ___CurrentFacingOrder, BehaviorVanguard __instance)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		((BehaviorComponent)__instance).Formation.SetFormOrder(FormOrder.FormOrderDeep, true);
		((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderSkein);
	}
}
