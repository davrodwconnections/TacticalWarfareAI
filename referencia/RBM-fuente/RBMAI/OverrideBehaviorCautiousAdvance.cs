using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(BehaviorCautiousAdvance))]
internal class OverrideBehaviorCautiousAdvance
{
	private enum BehaviorState
	{
		Approaching,
		Shooting,
		PullingBack
	}

	public static Dictionary<Formation, int> waitCountShootingStorage = new Dictionary<Formation, int>();

	public static Dictionary<Formation, int> waitCountApproachingStorage = new Dictionary<Formation, int>();

	[HarmonyPostfix]
	[HarmonyPatch("CalculateCurrentOrder")]
	private static void PostfixCalculateCurrentOrder(ref Vec2 ____shootPosition, ref Formation ____archerFormation, BehaviorCautiousAdvance __instance, ref BehaviorState ____behaviorState, ref MovementOrder ____currentOrder, ref FacingOrder ___CurrentFacingOrder)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		if (((BehaviorComponent)__instance).Formation == null || ____archerFormation == null || ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation == null)
		{
			return;
		}
		Formation val = Utilities.FindSignificantEnemy(((BehaviorComponent)__instance).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false, unitCountMatters: false);
		if (val == null)
		{
			return;
		}
		int value = 0;
		int value2 = 0;
		if (!waitCountShootingStorage.TryGetValue(((BehaviorComponent)__instance).Formation, out value))
		{
			waitCountShootingStorage[((BehaviorComponent)__instance).Formation] = 0;
		}
		if (!waitCountApproachingStorage.TryGetValue(((BehaviorComponent)__instance).Formation, out value2))
		{
			waitCountApproachingStorage[((BehaviorComponent)__instance).Formation] = 0;
		}
		WorldPosition cachedMedianPosition = val.QuerySystem.Formation.CachedMedianPosition;
		Vec2 asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
		cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
		Vec2 val2 = asVec - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
		float num = ((Vec2)(ref val2)).Normalize();
		switch (____behaviorState)
		{
		case BehaviorState.Shooting:
			if (waitCountShootingStorage[((BehaviorComponent)__instance).Formation] > 70)
			{
				if (num > 100f)
				{
					WorldPosition cachedMedianPosition4 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
					((WorldPosition)(ref cachedMedianPosition4)).SetVec2(((WorldPosition)(ref cachedMedianPosition4)).AsVec2 + val2 * 5f);
					____shootPosition = ((WorldPosition)(ref cachedMedianPosition4)).AsVec2 + val2 * 5f;
					____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition4);
				}
				___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val2);
				waitCountShootingStorage[((BehaviorComponent)__instance).Formation] = 0;
				waitCountApproachingStorage[((BehaviorComponent)__instance).Formation] = 0;
			}
			else
			{
				if (num > 100f)
				{
					waitCountShootingStorage[((BehaviorComponent)__instance).Formation] = waitCountShootingStorage[((BehaviorComponent)__instance).Formation] + 2;
				}
				else
				{
					waitCountShootingStorage[((BehaviorComponent)__instance).Formation] = waitCountShootingStorage[((BehaviorComponent)__instance).Formation] + 1;
				}
				___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val2);
			}
			break;
		case BehaviorState.Approaching:
			if (num > 160f)
			{
				WorldPosition cachedMedianPosition5 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
				((WorldPosition)(ref cachedMedianPosition5)).SetVec2(((WorldPosition)(ref cachedMedianPosition5)).AsVec2 + val2 * 10f);
				____shootPosition = ((WorldPosition)(ref cachedMedianPosition5)).AsVec2 + val2 * 10f;
				____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition5);
				___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val2);
			}
			else if (waitCountApproachingStorage[((BehaviorComponent)__instance).Formation] > 35)
			{
				if (num < 150f)
				{
					WorldPosition cachedMedianPosition6 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
					((WorldPosition)(ref cachedMedianPosition6)).SetVec2(((WorldPosition)(ref cachedMedianPosition6)).AsVec2 + val2 * 5f);
					____shootPosition = ((WorldPosition)(ref cachedMedianPosition6)).AsVec2 + val2 * 5f;
					____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition6);
				}
				waitCountApproachingStorage[((BehaviorComponent)__instance).Formation] = 0;
			}
			else
			{
				if (num < 150f)
				{
					WorldPosition cachedMedianPosition7 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
					((WorldPosition)(ref cachedMedianPosition7)).SetVec2(____shootPosition);
					____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition7);
				}
				waitCountApproachingStorage[((BehaviorComponent)__instance).Formation] = waitCountApproachingStorage[((BehaviorComponent)__instance).Formation] + 1;
			}
			break;
		case BehaviorState.PullingBack:
			if (waitCountApproachingStorage[((BehaviorComponent)__instance).Formation] > 30)
			{
				if (num < 150f)
				{
					WorldPosition cachedMedianPosition2 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
					((WorldPosition)(ref cachedMedianPosition2)).SetVec2(((WorldPosition)(ref cachedMedianPosition2)).AsVec2 - val2 * 10f);
					____shootPosition = ((WorldPosition)(ref cachedMedianPosition2)).AsVec2 + val2 * 5f;
					____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition2);
				}
				___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val2);
				waitCountApproachingStorage[((BehaviorComponent)__instance).Formation] = 0;
			}
			else
			{
				if (num < 150f)
				{
					WorldPosition cachedMedianPosition3 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
					((WorldPosition)(ref cachedMedianPosition3)).SetVec2(____shootPosition);
					____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition3);
				}
				___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val2);
				waitCountApproachingStorage[((BehaviorComponent)__instance).Formation] = waitCountApproachingStorage[((BehaviorComponent)__instance).Formation] + 1;
			}
			break;
		}
	}
}
