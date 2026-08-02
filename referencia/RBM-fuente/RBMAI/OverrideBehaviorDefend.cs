using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(BehaviorDefend))]
internal class OverrideBehaviorDefend
{
	public static Dictionary<Formation, WorldPosition> positionsStorage = new Dictionary<Formation, WorldPosition>();

	[HarmonyPostfix]
	[HarmonyPatch("CalculateCurrentOrder")]
	private static void PostfixCalculateCurrentOrder(ref BehaviorDefend __instance, ref MovementOrder ____currentOrder, ref bool ___IsCurrentOrderChanged, ref FacingOrder ___CurrentFacingOrder)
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
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		if (((BehaviorComponent)__instance).Formation == null || ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation == null)
		{
			return;
		}
		WorldPosition cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
		((WorldPosition)(ref cachedMedianPosition)).SetVec2(((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition);
		Formation val = Utilities.FindSignificantEnemy(((BehaviorComponent)__instance).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
		if (val != null)
		{
			WorldPosition cachedMedianPosition2 = val.QuerySystem.Formation.CachedMedianPosition;
			Vec2 asVec = ((WorldPosition)(ref cachedMedianPosition2)).AsVec2;
			cachedMedianPosition2 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
			Vec2 val2 = asVec - ((WorldPosition)(ref cachedMedianPosition2)).AsVec2;
			float num = ((Vec2)(ref val2)).Normalize();
			if (num < 200f)
			{
				WorldPosition value = WorldPosition.Invalid;
				positionsStorage.TryGetValue(((BehaviorComponent)__instance).Formation, out value);
				____currentOrder = MovementOrder.MovementOrderMove(value);
				___IsCurrentOrderChanged = true;
				___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val2);
			}
			else if (((WorldPosition)(ref __instance.DefensePosition)).IsValid)
			{
				WorldPosition defensePosition = __instance.DefensePosition;
				((WorldPosition)(ref defensePosition)).SetVec2(((WorldPosition)(ref defensePosition)).AsVec2 + ((BehaviorComponent)__instance).Formation.Direction * 10f);
				____currentOrder = MovementOrder.MovementOrderMove(defensePosition);
				positionsStorage[((BehaviorComponent)__instance).Formation] = defensePosition;
				___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val2);
			}
			else
			{
				WorldPosition value2 = cachedMedianPosition;
				((WorldPosition)(ref value2)).SetVec2(((WorldPosition)(ref value2)).AsVec2 + ((BehaviorComponent)__instance).Formation.Direction * 10f);
				positionsStorage[((BehaviorComponent)__instance).Formation] = value2;
				___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val2);
			}
		}
	}
}
