using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(BehaviorScreenedSkirmish))]
internal class OverrideBehaviorScreenedSkirmish
{
	private static readonly MethodInfo CalculateCurrentOrderMethod = typeof(BehaviorScreenedSkirmish).GetMethod("CalculateCurrentOrder", BindingFlags.Instance | BindingFlags.NonPublic);

	[HarmonyPostfix]
	[HarmonyPatch("CalculateCurrentOrder")]
	private static void PostfixCalculateCurrentOrder(ref Formation ____mainFormation, ref BehaviorScreenedSkirmish __instance, ref MovementOrder ____currentOrder, ref FacingOrder ___CurrentFacingOrder)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		if (____mainFormation != null && (____mainFormation.CountOfUnits == 0 || !____mainFormation.QuerySystem.IsInfantryFormation))
		{
			____mainFormation = ((IEnumerable<Formation>)((BehaviorComponent)__instance).Formation.Team.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).FirstOrDefault((Formation f) => f.AI.IsMainFormation);
		}
		if (____mainFormation != null && ((BehaviorComponent)__instance).Formation != null && ____mainFormation.CountOfUnits > 0 && ____mainFormation.QuerySystem.IsInfantryFormation)
		{
			___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(____mainFormation.Direction);
			WorldPosition cachedMedianPosition = ____mainFormation.QuerySystem.Formation.CachedMedianPosition;
			Vec2 direction;
			Vec2 val;
			if (((BehaviorComponent)__instance).Formation.QuerySystem.IsRangedCavalryFormation)
			{
				Vec2 asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
				direction = ____mainFormation.Direction;
				val = asVec - ((Vec2)(ref direction)).Normalized() * (____mainFormation.Depth / 2f + ((BehaviorComponent)__instance).Formation.Depth / 2f + 15f);
			}
			else
			{
				Vec2 asVec2 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
				direction = ____mainFormation.Direction;
				val = asVec2 - ((Vec2)(ref direction)).Normalized() * (____mainFormation.Depth / 2f + ((BehaviorComponent)__instance).Formation.Depth / 2f + 5f);
			}
			((WorldPosition)(ref cachedMedianPosition)).SetVec2(val);
			if (!Mission.Current.IsPositionInsideBoundaries(val) || ((WorldPosition)(ref cachedMedianPosition)).GetNavMesh() == UIntPtr.Zero)
			{
				cachedMedianPosition = ____mainFormation.QuerySystem.Formation.CachedMedianPosition;
			}
			____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
		}
	}

	[HarmonyPrefix]
	[HarmonyPatch("TickOccasionally")]
	private static bool PrefixTickOccasionally(Formation ____mainFormation, BehaviorScreenedSkirmish __instance, ref MovementOrder ____currentOrder, ref FacingOrder ___CurrentFacingOrder)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		CalculateCurrentOrderMethod.Invoke(__instance, new object[0]);
		((BehaviorComponent)__instance).Formation.SetMovementOrder(____currentOrder);
		((BehaviorComponent)__instance).Formation.SetFacingOrder(___CurrentFacingOrder);
		return false;
	}

	[HarmonyPostfix]
	[HarmonyPatch("OnBehaviorActivatedAux")]
	private static void PostfixOnBehaviorActivatedAux(ref BehaviorScreenedSkirmish __instance)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
	}
}
