using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(BehaviorHoldHighGround))]
internal class OverrideBehaviorHoldHighGround
{
	public static Dictionary<Formation, WorldPosition> positionsStorage = new Dictionary<Formation, WorldPosition>();

	[HarmonyPostfix]
	[HarmonyPatch("CalculateCurrentOrder")]
	private static void PostfixCalculateCurrentOrder(ref BehaviorHoldHighGround __instance, ref MovementOrder ____currentOrder, ref bool ___IsCurrentOrderChanged, ref FacingOrder ___CurrentFacingOrder)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		if (((BehaviorComponent)__instance).Formation == null || ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation == null)
		{
			return;
		}
		WorldPosition cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
		((WorldPosition)(ref cachedMedianPosition)).SetVec2(((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition);
		Formation val = Utilities.FindSignificantEnemy(((BehaviorComponent)__instance).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
		if (val == null)
		{
			return;
		}
		WorldPosition cachedMedianPosition2 = val.QuerySystem.Formation.CachedMedianPosition;
		Vec2 asVec = ((WorldPosition)(ref cachedMedianPosition2)).AsVec2;
		cachedMedianPosition2 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
		Vec2 val2 = asVec - ((WorldPosition)(ref cachedMedianPosition2)).AsVec2;
		float num = ((Vec2)(ref val2)).Normalize();
		Vec2 val3;
		if (num < 200f)
		{
			WorldPosition value = WorldPosition.Invalid;
			positionsStorage.TryGetValue(((BehaviorComponent)__instance).Formation, out value);
			Vec2 asVec2 = ((WorldPosition)(ref value)).AsVec2;
			Vec2 closestBoundaryPosition = Mission.Current.GetClosestBoundaryPosition(asVec2);
			float num2 = ((Vec2)(ref closestBoundaryPosition)).Distance(asVec2);
			if (num2 <= 70f)
			{
				val3 = asVec2 - closestBoundaryPosition;
				Vec2 val4 = ((Vec2)(ref val3)).Normalized();
				((WorldPosition)(ref value)).SetVec2(asVec2 + val4 * (100f - num2));
				positionsStorage[((BehaviorComponent)__instance).Formation] = value;
			}
			____currentOrder = MovementOrder.MovementOrderMove(value);
			___IsCurrentOrderChanged = true;
			___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val2);
			return;
		}
		WorldPosition val5 = cachedMedianPosition;
		((WorldPosition)(ref val5)).SetVec2(((WorldPosition)(ref val5)).AsVec2 + ((BehaviorComponent)__instance).Formation.Direction * 10f);
		Vec2 asVec3 = ((WorldPosition)(ref val5)).AsVec2;
		Vec2 closestBoundaryPosition2 = Mission.Current.GetClosestBoundaryPosition(asVec3);
		float num3 = ((Vec2)(ref closestBoundaryPosition2)).Distance(asVec3);
		if (num3 <= 70f)
		{
			val3 = asVec3 - closestBoundaryPosition2;
			Vec2 val6 = ((Vec2)(ref val3)).Normalized();
			((WorldPosition)(ref val5)).SetVec2(asVec3 + val6 * (100f - num3));
			____currentOrder = MovementOrder.MovementOrderMove(val5);
			___IsCurrentOrderChanged = true;
			positionsStorage[((BehaviorComponent)__instance).Formation] = val5;
		}
		else if (num3 > 100f)
		{
			positionsStorage[((BehaviorComponent)__instance).Formation] = val5;
		}
		___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val2);
	}
}
