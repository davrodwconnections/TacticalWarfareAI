using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(BehaviorRegroup))]
internal class OverrideBehaviorRegroup
{
	[HarmonyPrefix]
	[HarmonyPatch("GetAiWeight")]
	private static bool PrefixGetAiWeight(ref BehaviorRegroup __instance, ref float __result)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (((BehaviorComponent)__instance).Formation.AI != null && ((BehaviorComponent)__instance).Formation.AI.ActiveBehavior != null && (((object)((BehaviorComponent)__instance).Formation.AI.ActiveBehavior).GetType() == typeof(BehaviorHoldHighGround) || ((object)((BehaviorComponent)__instance).Formation.AI.ActiveBehavior).GetType() == typeof(BehaviorDefend)))
		{
			__result = 0f;
			return false;
		}
		if (((BehaviorComponent)__instance).Formation != null)
		{
			FormationQuerySystem querySystem = ((BehaviorComponent)__instance).Formation.QuerySystem;
			if (((BehaviorComponent)__instance).Formation.AI.ActiveBehavior == null || querySystem.IsRangedFormation)
			{
				__result = 0f;
				return false;
			}
			__result = MBMath.Lerp(0.1f, 1.2f, MBMath.ClampFloat(((BehaviorComponent)__instance).BehaviorCoherence * (querySystem.Formation.CachedFormationIntegrityData.DeviationOfPositionsExcludeFarAgents + 1f) / (querySystem.IdealAverageDisplacement + 1f), 0f, 3f) / 3f, 1E-05f);
			return false;
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("CalculateCurrentOrder")]
	private static bool PrefixCalculateCurrentOrder(ref BehaviorRegroup __instance, ref MovementOrder ____currentOrder, ref FacingOrder ___CurrentFacingOrder)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (((BehaviorComponent)__instance).Formation != null && ((BehaviorComponent)__instance).Formation.QuerySystem.IsInfantryFormation && ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null)
		{
			((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			Formation val = Utilities.FindSignificantEnemy(((BehaviorComponent)__instance).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
			if (val != null)
			{
				WorldPosition cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
				____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
				WorldPosition cachedMedianPosition2 = val.QuerySystem.Formation.CachedMedianPosition;
				Vec2 val2 = ((WorldPosition)(ref cachedMedianPosition2)).AsVec2 - ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition;
				Vec2 val3 = ((Vec2)(ref val2)).Normalized();
				___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val3);
				return false;
			}
		}
		return true;
	}

	[HarmonyPostfix]
	[HarmonyPatch("TickOccasionally")]
	private static void PrefixTickOccasionally(ref BehaviorRegroup __instance)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
	}
}
