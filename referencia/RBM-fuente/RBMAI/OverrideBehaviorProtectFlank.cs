using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(BehaviorProtectFlank))]
internal class OverrideBehaviorProtectFlank
{
	private enum BehaviorState
	{
		HoldingFlank,
		Charging,
		Returning
	}

	[HarmonyPrefix]
	[HarmonyPatch("CalculateCurrentOrder")]
	private static bool PrefixCalculateCurrentOrder(ref BehaviorProtectFlank __instance, ref BehaviorSide ___FlankSide, ref FacingOrder ___CurrentFacingOrder, ref MovementOrder ____currentOrder, ref MovementOrder ____chargeToTargetOrder, ref MovementOrder ____movementOrder, ref BehaviorState ____protectFlankState, ref Formation ____mainFormation, ref BehaviorSide ____behaviorSide)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		WorldPosition cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
		float num = 90f;
		float num2 = 30f;
		float num3 = 55f;
		if (((BehaviorComponent)__instance).Formation != null && ((BehaviorComponent)__instance).Formation.QuerySystem.IsInfantryFormation)
		{
			num = 30f;
			num2 = 10f;
			num3 = 30f;
		}
		if (____mainFormation == null || ((BehaviorComponent)__instance).Formation == null || ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation == null)
		{
			____currentOrder = MovementOrder.MovementOrderStop;
			___CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
		}
		else if (____protectFlankState == BehaviorState.HoldingFlank || ____protectFlankState == BehaviorState.Returning)
		{
			Vec2 direction = ____mainFormation.Direction;
			WorldPosition val = ((BehaviorComponent)__instance).Formation.QuerySystem.Team.MedianTargetFormationPosition;
			Vec2 asVec = ((WorldPosition)(ref val)).AsVec2;
			val = ____mainFormation.QuerySystem.Formation.CachedMedianPosition;
			Vec2 val2 = asVec - ((WorldPosition)(ref val)).AsVec2;
			Vec2 val3 = ((Vec2)(ref val2)).Normalized();
			if ((int)____behaviorSide == 2 || (int)___FlankSide == 2)
			{
				Vec2 currentPosition = ____mainFormation.CurrentPosition;
				val2 = ((Vec2)(ref val3)).RightVec();
				Vec2 val4 = currentPosition + ((Vec2)(ref val2)).Normalized() * (____mainFormation.Width / 2f + ((BehaviorComponent)__instance).Formation.Width / 2f + num);
				val4 -= val3 * (____mainFormation.Depth + ((BehaviorComponent)__instance).Formation.Depth);
				val4 += ____mainFormation.Direction * (____mainFormation.Depth / 2f + ((BehaviorComponent)__instance).Formation.Depth / 2f + num3);
				((WorldPosition)(ref cachedMedianPosition)).SetVec2(val4);
				if (((WorldPosition)(ref cachedMedianPosition)).GetNavMesh() == UIntPtr.Zero || !Mission.Current.IsPositionInsideBoundaries(val4) || ((BehaviorComponent)__instance).Formation.QuerySystem.UnderRangedAttackRatio > 0.1f)
				{
					Vec2 currentPosition2 = ____mainFormation.CurrentPosition;
					val2 = ((Vec2)(ref val3)).RightVec();
					val4 = currentPosition2 + ((Vec2)(ref val2)).Normalized() * (____mainFormation.Width / 2f + ((BehaviorComponent)__instance).Formation.Width / 2f + num2);
					val4 -= val3 * (____mainFormation.Depth + ((BehaviorComponent)__instance).Formation.Depth);
					val4 += ____mainFormation.Direction;
					((WorldPosition)(ref cachedMedianPosition)).SetVec2(val4);
					if (((WorldPosition)(ref cachedMedianPosition)).GetNavMesh() == UIntPtr.Zero || !Mission.Current.IsPositionInsideBoundaries(val4))
					{
						Vec2 currentPosition3 = ____mainFormation.CurrentPosition;
						val2 = ((Vec2)(ref val3)).RightVec();
						val4 = currentPosition3 + ((Vec2)(ref val2)).Normalized();
						val4 -= ____mainFormation.Direction * 5f;
						((WorldPosition)(ref cachedMedianPosition)).SetVec2(val4);
					}
				}
			}
			else if ((int)____behaviorSide == 0 || (int)___FlankSide == 0)
			{
				Vec2 currentPosition4 = ____mainFormation.CurrentPosition;
				val2 = ((Vec2)(ref val3)).LeftVec();
				Vec2 val4 = currentPosition4 + ((Vec2)(ref val2)).Normalized() * (____mainFormation.Width / 2f + ((BehaviorComponent)__instance).Formation.Width / 2f + num);
				val4 -= val3 * (____mainFormation.Depth + ((BehaviorComponent)__instance).Formation.Depth);
				val4 += ____mainFormation.Direction * (____mainFormation.Depth / 2f + ((BehaviorComponent)__instance).Formation.Depth / 2f + num3);
				((WorldPosition)(ref cachedMedianPosition)).SetVec2(val4);
				if (((WorldPosition)(ref cachedMedianPosition)).GetNavMesh() == UIntPtr.Zero || !Mission.Current.IsPositionInsideBoundaries(val4) || ((BehaviorComponent)__instance).Formation.QuerySystem.UnderRangedAttackRatio > 0.1f)
				{
					Vec2 currentPosition5 = ____mainFormation.CurrentPosition;
					val2 = ((Vec2)(ref val3)).LeftVec();
					val4 = currentPosition5 + ((Vec2)(ref val2)).Normalized() * (____mainFormation.Width / 2f + ((BehaviorComponent)__instance).Formation.Width / 2f + num2);
					val4 -= val3 * (____mainFormation.Depth + ((BehaviorComponent)__instance).Formation.Depth);
					val4 += ____mainFormation.Direction;
					((WorldPosition)(ref cachedMedianPosition)).SetVec2(val4);
					if (((WorldPosition)(ref cachedMedianPosition)).GetNavMesh() == UIntPtr.Zero || !Mission.Current.IsPositionInsideBoundaries(val4))
					{
						Vec2 currentPosition6 = ____mainFormation.CurrentPosition;
						val2 = ((Vec2)(ref val3)).LeftVec();
						val4 = currentPosition6 + ((Vec2)(ref val2)).Normalized();
						val4 -= ____mainFormation.Direction * 10f;
						((WorldPosition)(ref cachedMedianPosition)).SetVec2(val4);
					}
				}
			}
			else
			{
				Vec2 val4 = ____mainFormation.CurrentPosition + val3 * ((____mainFormation.Depth + ((BehaviorComponent)__instance).Formation.Depth) * 0.5f + 10f);
				((WorldPosition)(ref cachedMedianPosition)).SetVec2(val4);
			}
			____movementOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
			____currentOrder = ____movementOrder;
			___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(direction);
		}
		return false;
	}

	[HarmonyPrefix]
	[HarmonyPatch("CheckAndChangeState")]
	private static bool PrefixCheckAndChangeState(ref BehaviorProtectFlank __instance, ref BehaviorSide ___FlankSide, ref FacingOrder ___CurrentFacingOrder, ref MovementOrder ____currentOrder, ref MovementOrder ____chargeToTargetOrder, ref MovementOrder ____movementOrder, ref BehaviorState ____protectFlankState, ref Formation ____mainFormation, ref BehaviorSide ____behaviorSide)
	{
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		Vec2 val;
		if (((BehaviorComponent)__instance).Formation != null && ((BehaviorComponent)__instance).Formation.QuerySystem.IsInfantryFormation)
		{
			if (((BehaviorComponent)__instance).Formation != null)
			{
				Vec2 position = ((MovementOrder)(ref ____movementOrder)).GetPosition(((BehaviorComponent)__instance).Formation);
				switch (____protectFlankState)
				{
				case BehaviorState.HoldingFlank:
				{
					FormationQuerySystem closestSignificantlyLargeEnemyFormation = ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation;
					if (closestSignificantlyLargeEnemyFormation != null && closestSignificantlyLargeEnemyFormation.Formation != null && !closestSignificantlyLargeEnemyFormation.Formation.QuerySystem.IsInfantryFormation && !closestSignificantlyLargeEnemyFormation.Formation.QuerySystem.IsRangedFormation && !closestSignificantlyLargeEnemyFormation.Formation.QuerySystem.IsCavalryFormation)
					{
					}
					break;
				}
				case BehaviorState.Charging:
				{
					FormationQuerySystem closestSignificantlyLargeEnemyFormation2 = ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation;
					if (closestSignificantlyLargeEnemyFormation2 == null || closestSignificantlyLargeEnemyFormation2.Formation == null)
					{
						____currentOrder = ____movementOrder;
						____protectFlankState = BehaviorState.Returning;
						break;
					}
					float num = 40f + (((BehaviorComponent)__instance).Formation.Depth + closestSignificantlyLargeEnemyFormation2.Formation.Depth) / 2f;
					val = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition;
					if (((Vec2)(ref val)).DistanceSquared(position) > num * num)
					{
						____currentOrder = ____movementOrder;
						____protectFlankState = BehaviorState.Returning;
					}
					break;
				}
				case BehaviorState.Returning:
					val = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition;
					if (((Vec2)(ref val)).DistanceSquared(position) < 400f)
					{
						____protectFlankState = BehaviorState.HoldingFlank;
					}
					break;
				}
				return false;
			}
		}
		else if (((BehaviorComponent)__instance).Formation != null)
		{
			Vec2 position2 = ((MovementOrder)(ref ____movementOrder)).GetPosition(((BehaviorComponent)__instance).Formation);
			switch (____protectFlankState)
			{
			case BehaviorState.HoldingFlank:
			{
				FormationQuerySystem closestSignificantlyLargeEnemyFormation3 = ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation;
				if (closestSignificantlyLargeEnemyFormation3 != null && closestSignificantlyLargeEnemyFormation3.Formation != null && (closestSignificantlyLargeEnemyFormation3.Formation.QuerySystem.IsCavalryFormation || closestSignificantlyLargeEnemyFormation3.Formation.QuerySystem.IsRangedCavalryFormation))
				{
					float num2 = 110f + (((BehaviorComponent)__instance).Formation.Depth + closestSignificantlyLargeEnemyFormation3.Formation.Depth) / 2f;
					WorldPosition cachedMedianPosition = closestSignificantlyLargeEnemyFormation3.Formation.QuerySystem.Formation.CachedMedianPosition;
					val = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					if (((Vec2)(ref val)).DistanceSquared(position2) < num2 * num2 || ((BehaviorComponent)__instance).Formation.QuerySystem.UnderRangedAttackRatio > 0.1f)
					{
						____chargeToTargetOrder = MovementOrder.MovementOrderChargeToTarget(closestSignificantlyLargeEnemyFormation3.Formation);
						____currentOrder = ____chargeToTargetOrder;
						____protectFlankState = BehaviorState.Charging;
					}
				}
				break;
			}
			case BehaviorState.Charging:
			{
				FormationQuerySystem closestSignificantlyLargeEnemyFormation4 = ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation;
				if (closestSignificantlyLargeEnemyFormation4 == null || closestSignificantlyLargeEnemyFormation4.Formation == null)
				{
					____currentOrder = ____movementOrder;
					____protectFlankState = BehaviorState.Returning;
					break;
				}
				float num3 = 80f + (((BehaviorComponent)__instance).Formation.Depth + closestSignificantlyLargeEnemyFormation4.Formation.Depth) / 2f;
				val = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition;
				if (((Vec2)(ref val)).DistanceSquared(position2) > num3 * num3)
				{
					____currentOrder = ____movementOrder;
					____protectFlankState = BehaviorState.Returning;
				}
				break;
			}
			case BehaviorState.Returning:
				val = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition;
				if (((Vec2)(ref val)).DistanceSquared(position2) < 400f)
				{
					____protectFlankState = BehaviorState.HoldingFlank;
				}
				break;
			}
			return false;
		}
		return true;
	}

	[HarmonyPostfix]
	[HarmonyPatch("OnBehaviorActivatedAux")]
	private static void PostfixOnBehaviorActivatedAux(ref BehaviorProtectFlank __instance)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (((BehaviorComponent)__instance).Formation != null && ((BehaviorComponent)__instance).Formation.QuerySystem.IsInfantryFormation)
		{
			((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
		}
	}

	[HarmonyPrefix]
	[HarmonyPatch("GetAiWeight")]
	private static bool PrefixGetAiWeight(ref BehaviorProtectFlank __instance, ref float __result, ref Formation ____mainFormation)
	{
		if (____mainFormation == null || !____mainFormation.AI.IsMainFormation)
		{
			____mainFormation = ((IEnumerable<Formation>)((BehaviorComponent)__instance).Formation.Team.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).FirstOrDefault((Formation f) => f.AI.IsMainFormation);
		}
		if (____mainFormation == null || ((BehaviorComponent)__instance).Formation.AI.IsMainFormation)
		{
			__result = 0f;
			return false;
		}
		__result = 10f;
		return false;
	}
}
