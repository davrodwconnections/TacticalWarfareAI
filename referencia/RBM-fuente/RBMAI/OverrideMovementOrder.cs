using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(MovementOrder))]
internal class OverrideMovementOrder
{
	internal enum MovementOrderEnum
	{
		Invalid,
		Attach,
		AttackEntity,
		Charge,
		ChargeToTarget,
		Follow,
		FollowEntity,
		Guard,
		Move,
		Retreat,
		Stop,
		Advance,
		FallBack
	}

	public static Dictionary<Formation, WorldPosition> positionsStorage = new Dictionary<Formation, WorldPosition>();

	[HarmonyPrefix]
	[HarmonyPatch("GetSubstituteOrder")]
	private static bool PrefixGetSubstituteOrder(MovementOrder __instance, ref MovementOrder __result, Formation formation)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (formation != null && (formation.QuerySystem.IsInfantryFormation || formation.QuerySystem.IsRangedFormation) && (int)((MovementOrder)(ref __instance)).OrderType == 5)
		{
			if (formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null)
			{
				__result = MovementOrder.MovementOrderChargeToTarget(formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation);
			}
			else
			{
				__result = MovementOrder.MovementOrderCharge;
			}
			return false;
		}
		return true;
	}

	[HarmonyPostfix]
	[HarmonyPatch("GetPositionAux")]
	private static void GetPositionAuxPostfix(ref MovementOrder __instance, ref WorldPosition __result, ref Formation f, ref WorldPositionEnforcedCache worldPositionEnforcedCache)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		WorldPosition cachedMedianPosition;
		Vec2 val2;
		if ((int)__instance.OrderEnum == 11)
		{
			FormationQuerySystem querySystem = f.QuerySystem;
			FormationQuerySystem closestSignificantlyLargeEnemyFormation = querySystem.ClosestSignificantlyLargeEnemyFormation;
			Vec2 val;
			if (closestSignificantlyLargeEnemyFormation == null)
			{
				val = Vec2.One;
			}
			else
			{
				cachedMedianPosition = closestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition;
				val2 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2 - querySystem.Formation.CachedAveragePosition;
				val = ((Vec2)(ref val2)).Normalized();
			}
			WorldPosition cachedMedianPosition2 = f.QuerySystem.Formation.CachedMedianPosition;
			((WorldPosition)(ref cachedMedianPosition2)).SetVec2(f.QuerySystem.Formation.CachedAveragePosition - val * 0.35f);
			__result = cachedMedianPosition2;
		}
		else
		{
			if ((int)__instance.OrderEnum != 10)
			{
				return;
			}
			Formation val3 = Utilities.FindSignificantEnemy(f, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
			FormationQuerySystem querySystem2 = f.QuerySystem;
			FormationQuerySystem val4 = ((val3 == null) ? querySystem2.ClosestSignificantlyLargeEnemyFormation : val3.QuerySystem);
			if (val4 == null)
			{
				__result = f.CreateNewOrderWorldPosition(worldPositionEnforcedCache);
				return;
			}
			WorldPosition cachedMedianPosition3 = val4.Formation.CachedMedianPosition;
			WorldPosition cachedMedianPosition4 = val4.Formation.CachedMedianPosition;
			if (querySystem2.IsRangedFormation || querySystem2.IsRangedCavalryFormation)
			{
				float num = querySystem2.MissileRangeAdjusted / 2.25f;
				val2 = ((WorldPosition)(ref cachedMedianPosition4)).AsVec2;
				if (!(((Vec2)(ref val2)).DistanceSquared(querySystem2.Formation.CachedAveragePosition) > num * num))
				{
					cachedMedianPosition = val4.Formation.CachedMedianPosition;
					Vec2 asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					cachedMedianPosition = querySystem2.Formation.CachedMedianPosition;
					val2 = asVec - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					Vec2 val5 = ((Vec2)(ref val2)).Normalized();
					((WorldPosition)(ref cachedMedianPosition4)).SetVec2(((WorldPosition)(ref cachedMedianPosition4)).AsVec2 - val5 * num);
				}
				val2 = ((WorldPosition)(ref cachedMedianPosition3)).AsVec2;
				if (((Vec2)(ref val2)).Distance(((WorldPosition)(ref cachedMedianPosition4)).AsVec2) > 7f)
				{
					positionsStorage[f] = cachedMedianPosition4;
					__result = cachedMedianPosition4;
					return;
				}
				WorldPosition value = WorldPosition.Invalid;
				if (positionsStorage.TryGetValue(f, out value))
				{
					__result = value;
				}
				else
				{
					__result = cachedMedianPosition3;
				}
				return;
			}
			val2 = val4.Formation.CachedAveragePosition - f.QuerySystem.Formation.CachedAveragePosition;
			Vec2 val6 = ((Vec2)(ref val2)).Normalized();
			val2 = val4.Formation.CachedAveragePosition;
			float num2 = ((Vec2)(ref val2)).Distance(f.QuerySystem.Formation.CachedAveragePosition);
			float num3 = 5f;
			if (val4.FormationPower < f.QuerySystem.FormationPower * 0.2f)
			{
				num3 = 0.1f;
			}
			((WorldPosition)(ref cachedMedianPosition4)).SetVec2(((WorldPosition)(ref cachedMedianPosition4)).AsVec2 - val6 * num3);
			if (num2 > 7f)
			{
				positionsStorage[f] = cachedMedianPosition4;
				__result = cachedMedianPosition4;
				return;
			}
			WorldPosition value2 = WorldPosition.Invalid;
			if (positionsStorage.TryGetValue(f, out value2))
			{
				__result = value2;
			}
			else
			{
				__result = cachedMedianPosition3;
			}
		}
	}
}
