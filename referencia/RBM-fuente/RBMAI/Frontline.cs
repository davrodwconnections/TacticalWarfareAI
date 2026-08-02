using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RBMConfig;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

public static class Frontline
{
	public class AIMindset
	{
		public enum AIDecision
		{
			Attack,
			BackStep,
			FindAlly,
			FlankAllyLeft,
			FlankAllyRight,
			Rest
		}

		public Timer AIDecisionTimer = null;

		public AIDecision currentDecision = AIDecision.Attack;

		public bool shouldClearTargetFrame = false;

		public float fallback = 0f;

		public float attack = 50f;

		public float findAlly = 0f;

		public float flankAllyLeft = 0f;

		public float flankAllyRight = 0f;

		public float fallBackBase = 0f;

		public float attackBase = 8f;

		public float findAllyBase = 0f;

		public float flankAllyLeftBase = 0f;

		public float flankAllyRightBase = 0f;

		public void SetValue(AIDecision decision, float value)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			switch (decision)
			{
			case AIDecision.Attack:
				num = attack + value;
				num2 = attackBase;
				num3 = num - num2;
				break;
			case AIDecision.BackStep:
				num = fallback + value;
				num2 = fallBackBase;
				num3 = num - num2;
				break;
			case AIDecision.FindAlly:
				num = findAlly + value;
				num2 = findAllyBase;
				num3 = num - num2;
				break;
			case AIDecision.FlankAllyLeft:
				num = flankAllyLeft + value;
				num2 = flankAllyLeftBase;
				num3 = num - num2;
				break;
			case AIDecision.FlankAllyRight:
				num = flankAllyRight + value;
				num2 = flankAllyRightBase;
				num3 = num - num2;
				break;
			}
			if (num3 > 0f)
			{
				float num4 = (float)Math.Floor(Math.Sqrt(Math.Abs(num3)));
				num -= num4;
			}
			else
			{
				float num5 = (float)Math.Floor(Math.Sqrt(Math.Abs(num3)));
				num += num5;
			}
			num = Math.Min(100f, num);
			num = Math.Max(0f, num);
			switch (decision)
			{
			case AIDecision.Attack:
				attack = num;
				break;
			case AIDecision.BackStep:
				fallback = num;
				break;
			case AIDecision.FindAlly:
				findAlly = num;
				break;
			case AIDecision.FlankAllyLeft:
				flankAllyLeft = num;
				break;
			case AIDecision.FlankAllyRight:
				flankAllyRight = num;
				break;
			}
		}

		public void getDecision(out AIDecision decisionType)
		{
			Dictionary<AIDecision, float> source = new Dictionary<AIDecision, float>
			{
				{
					AIDecision.Attack,
					attack
				},
				{
					AIDecision.BackStep,
					fallback
				},
				{
					AIDecision.FindAlly,
					findAlly
				},
				{
					AIDecision.FlankAllyLeft,
					flankAllyLeft
				},
				{
					AIDecision.FlankAllyRight,
					flankAllyRight
				}
			};
			decisionType = source.Aggregate((KeyValuePair<AIDecision, float> l, KeyValuePair<AIDecision, float> r) => (l.Value > r.Value) ? l : r).Key;
		}
	}

	public class AIDecision
	{
		public AIMindset AIMindset = new AIMindset();
	}

	[HarmonyPatch(typeof(Formation))]
	private class OverrideFormation
	{
		[HarmonyPostfix]
		[HarmonyPatch("GetDirectionOfUnit")]
		public unsafe static void Postfix_GetDirectionOfUnit(Formation __instance, Agent unit, ref Vec2 __result)
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Invalid comparison between Unknown and I4
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Invalid comparison between Unknown and I4
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Invalid comparison between Unknown and I4
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Invalid comparison between Unknown and I4
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Invalid comparison between Unknown and I4
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				Mission current = Mission.Current;
				if (current == null || (!current.IsFieldBattle && !current.IsNavalBattle) || unit == null || !__instance.QuerySystem.IsInfantryFormation)
				{
					return;
				}
				MovementOrder readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)__instance.GetReadonlyMovementOrderReference());
				if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 4 && (int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 5 && (int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 12 && (int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 7 && (int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 8)
				{
					return;
				}
				Agent correctTarget = Utilities.GetCorrectTarget(unit);
				if (correctTarget != null)
				{
					Vec3 position = unit.Position;
					Vec2 val = ((Vec3)(ref position)).AsVec2;
					position = correctTarget.Position;
					float num = ((Vec2)(ref val)).Distance(((Vec3)(ref position)).AsVec2);
					if (num < 20f)
					{
						position = correctTarget.Position;
						Vec2 asVec = ((Vec3)(ref position)).AsVec2;
						position = unit.Position;
						val = asVec - ((Vec3)(ref position)).AsVec2;
						val = (__result = ((Vec2)(ref val)).Normalized());
						Vec2 val2 = val;
					}
				}
			}
			catch
			{
			}
		}

		[HarmonyPrefix]
		[HarmonyPatch("GetOrderPositionOfUnit")]
		private unsafe static bool PrefixGetOrderPositionOfUnit(Formation __instance, ref WorldPosition ____orderPosition, ref IFormationArrangement ____arrangement, ref Agent unit, List<Agent> ____detachedUnits, ref WorldPosition __result)
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Invalid comparison between Unknown and I4
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0589: Unknown result type (might be due to invalid IL or missing references)
			//IL_058e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0592: Unknown result type (might be due to invalid IL or missing references)
			//IL_0598: Invalid comparison between Unknown and I4
			//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05af: Invalid comparison between Unknown and I4
			//IL_0629: Unknown result type (might be due to invalid IL or missing references)
			//IL_062e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0632: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Unknown result type (might be due to invalid IL or missing references)
			//IL_0686: Unknown result type (might be due to invalid IL or missing references)
			//IL_068b: Unknown result type (might be due to invalid IL or missing references)
			//IL_068f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0694: Unknown result type (might be due to invalid IL or missing references)
			//IL_0698: Unknown result type (might be due to invalid IL or missing references)
			//IL_069d: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0710: Unknown result type (might be due to invalid IL or missing references)
			//IL_0712: Unknown result type (might be due to invalid IL or missing references)
			//IL_0719: Unknown result type (might be due to invalid IL or missing references)
			//IL_071e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0739: Unknown result type (might be due to invalid IL or missing references)
			//IL_073b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0742: Unknown result type (might be due to invalid IL or missing references)
			//IL_0747: Unknown result type (might be due to invalid IL or missing references)
			//IL_0762: Unknown result type (might be due to invalid IL or missing references)
			//IL_0764: Unknown result type (might be due to invalid IL or missing references)
			//IL_076b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0770: Unknown result type (might be due to invalid IL or missing references)
			//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_08bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_08cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0908: Unknown result type (might be due to invalid IL or missing references)
			//IL_090d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0927: Unknown result type (might be due to invalid IL or missing references)
			//IL_092c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0939: Unknown result type (might be due to invalid IL or missing references)
			//IL_093e: Unknown result type (might be due to invalid IL or missing references)
			//IL_094b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0950: Unknown result type (might be due to invalid IL or missing references)
			//IL_0da9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0dae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0db0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0db2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0dba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0dc4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0dd8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ddd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0de2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0de5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e40: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e45: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e48: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e51: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e55: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e5a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e61: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e63: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e65: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e76: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e7b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e80: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e83: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ede: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ee3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ee5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ef8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0efd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f02: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f05: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f60: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f65: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f67: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f69: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f7a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f7f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f84: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f87: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c97: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ca5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0caa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e16: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e22: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e2f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e31: Unknown result type (might be due to invalid IL or missing references)
			//IL_0df9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0dfe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e05: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eb4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ebe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ec0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ec9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e9c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ea3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f36: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f40: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f42: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f4b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f19: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f1e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f25: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fb5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fbf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fc1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f9b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fa0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fa7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c10: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c1a: Expected O, but got Unknown
			//IL_0d1a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d1f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d21: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d23: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d34: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d39: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d3e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d41: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d72: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d7e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d83: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d8c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d55: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d5a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d61: Unknown result type (might be due to invalid IL or missing references)
			Mission current = Mission.Current;
			if (unit == null || !unit.IsActive() || current == null || !current.IsDeploymentFinished || unit.IsPlayerControlled)
			{
				return true;
			}
			Vec3 val2;
			if (current.IsSiegeBattle)
			{
				_ = unit.Position;
				if (unit.Team == null)
				{
					return true;
				}
				MBList<Agent> val = new MBList<Agent>();
				object obj;
				if (current == null)
				{
					obj = null;
				}
				else
				{
					val2 = unit.Position;
					obj = current.GetNearbyEnemyAgents(((Vec3)(ref val2)).AsVec2, 2.25f, unit.Team, val);
				}
				val = (MBList<Agent>)obj;
				if (val != null && ((List<Agent>)(object)val).Count > 0)
				{
					__result = WorldPosition.Invalid;
					return false;
				}
			}
			if (current != null && current.IsFieldBattle && unit != null && __instance.IsAIControlled && (__instance.QuerySystem.IsCavalryFormation || __instance.QuerySystem.IsRangedCavalryFormation))
			{
				if (unit != null && unit.MountAgent == null)
				{
					__result = WorldPosition.Invalid;
					return false;
				}
				MBList<Agent> val3 = new MBList<Agent>();
				val2 = unit.Position;
				val3 = current.GetNearbyEnemyAgents(((Vec3)(ref val2)).AsVec2, 15f, unit.Team, val3);
				((List<Agent>)(object)val3).RemoveAll((Predicate<Agent>)((Agent x) => x.MountAgent == null));
				MBList<Agent> val4 = new MBList<Agent>();
				val2 = unit.Position;
				val4 = current.GetNearbyEnemyAgents(((Vec3)(ref val2)).AsVec2, 7f, unit.Team, val4);
				((List<Agent>)(object)val4).RemoveAll((Predicate<Agent>)((Agent x) => x.MountAgent != null));
				if (((List<Agent>)(object)val3).Count > 2)
				{
					__result = WorldPosition.Invalid;
					return false;
				}
				if (((List<Agent>)(object)val4).Count > 2)
				{
					__result = WorldPosition.Invalid;
					return false;
				}
			}
			MovementOrder readonlyMovementOrderReference;
			if (current != null && current.IsFieldBattle && unit != null)
			{
				readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)__instance.GetReadonlyMovementOrderReference());
				if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType == 5 && __instance.QuerySystem.IsCavalryFormation)
				{
					Agent val5 = unit.GetTargetAgent();
					if (__instance.IsAIControlled)
					{
						val5 = Utilities.GetCorrectTarget(unit);
					}
					if (val5 != null)
					{
						val2 = val5.Position - unit.Position;
						float length = ((Vec3)(ref val2)).Length;
						if (length > 60f)
						{
							__result = val5.GetWorldPosition();
							return false;
						}
					}
				}
			}
			if (current != null && unit != null && __instance.IsAIControlled && current.IsFieldBattle && __instance.QuerySystem.IsRangedFormation)
			{
				MBList<Agent> val6 = new MBList<Agent>();
				val2 = unit.Position;
				val6 = current.GetNearbyEnemyAgents(((Vec3)(ref val2)).AsVec2, 2.5f, unit.Team, val6);
				if (((List<Agent>)(object)val6).Count > 0)
				{
					__result = WorldPosition.Invalid;
					return false;
				}
				if (__instance.AI != null && __instance.AI.ActiveBehavior != null && unit.LastRangedAttackTime > 0f)
				{
					Type type = ((object)__instance.AI.ActiveBehavior).GetType();
					if (type == typeof(RBMBehaviorArcherFlank) || type == typeof(RBMBehaviorArcherSkirmish) || type == typeof(BehaviorSkirmish) || type == typeof(BehaviorSkirmishBehindFormation) || type == typeof(BehaviorSkirmishLine))
					{
						MBList<Agent> val7 = new MBList<Agent>();
						val2 = unit.Position;
						val7 = current.GetNearbyEnemyAgents(((Vec3)(ref val2)).AsVec2, 15f, unit.Team, val7);
						float totalMissionTime = MBCommon.GetTotalMissionTime();
						if (totalMissionTime - unit.LastMeleeAttackTime > 10f && totalMissionTime - unit.LastMeleeHitTime > 10f)
						{
							if (totalMissionTime - unit.LastRangedAttackTime > 50f)
							{
								PropertyInfo property = typeof(Agent).GetProperty("LastRangedAttackTime");
								property.DeclaringType.GetProperty("LastRangedAttackTime");
								property.SetValue(unit, totalMissionTime, BindingFlags.NonPublic | BindingFlags.SetProperty, null, null, null);
							}
							if (totalMissionTime - unit.LastRangedAttackTime > 20f && ((List<Agent>)(object)val7).Count < 3)
							{
								__result = WorldPosition.Invalid;
								return false;
							}
						}
					}
				}
			}
			if (!aiDecisionCooldownDict.TryGetValue(unit, out var value))
			{
				aiDecisionCooldownDict[unit] = new AIDecision();
				aiDecisionCooldownDict.TryGetValue(unit, out value);
			}
			if (value.AIMindset.shouldClearTargetFrame)
			{
				unit.ClearTargetFrame();
				value.AIMindset.shouldClearTargetFrame = false;
			}
			if (__instance.CountOfUnitsWithoutDetachedOnes <= 25)
			{
				return true;
			}
			if (current != null && current.IsFieldBattle)
			{
				readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)__instance.GetReadonlyMovementOrderReference());
				if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 5)
				{
					readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)__instance.GetReadonlyMovementOrderReference());
					if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 4)
					{
						goto IL_0fdb;
					}
				}
				if ((__instance.QuerySystem.IsInfantryFormation || __instance.QuerySystem.IsRangedFormation) && !____detachedUnits.Contains(unit))
				{
					Agent targetAgent;
					Agent val8 = (targetAgent = unit.GetTargetAgent());
					WorldPosition val9;
					if (__instance.IsAIControlled)
					{
						targetAgent = Utilities.GetCorrectTarget(unit);
					}
					else if (__instance.TargetFormation == null)
					{
						targetAgent = Utilities.GetCorrectTarget(unit);
					}
					else
					{
						val9 = unit.GetWorldPosition();
						targetAgent = Utilities.NearestAgentFromFormation(((WorldPosition)(ref val9)).AsVec2, __instance.TargetFormation);
					}
					if (targetAgent != null && val8 != null)
					{
						if (val8.Formation != null && val8.Formation == targetAgent.Formation)
						{
							targetAgent = val8;
						}
						val2 = unit.Position;
						Vec2 asVec = ((Vec3)(ref val2)).AsVec2;
						val2 = targetAgent.Position;
						Vec2 val10 = ((Vec3)(ref val2)).AsVec2 - asVec;
						Vec2 val11 = ((Vec2)(ref val10)).Normalized();
						Vec2 val12 = ((Vec2)(ref val11)).LeftVec();
						Vec2 val13 = ((Vec2)(ref val11)).RightVec();
						MBList<Agent> val14 = new MBList<Agent>();
						MBList<Agent> val15 = new MBList<Agent>();
						MBList<Agent> val16 = new MBList<Agent>();
						MBList<Agent> val17 = new MBList<Agent>();
						val14 = current.GetNearbyAllyAgents(asVec + val11 * 1.35f, 1.35f, unit.Team, val14);
						val15 = current.GetNearbyAllyAgents(asVec + val12 * 1.35f, 1.35f, unit.Team, val15);
						val16 = current.GetNearbyAllyAgents(asVec + val13 * 1.35f, 1.35f, unit.Team, val16);
						val17 = current.GetNearbyEnemyAgents(asVec + val11 * 1.5f, 2f, unit.Team, val17);
						float num = 1f;
						float num2 = 1f;
						if (global::RBMConfig.RBMConfig.postureEnabled)
						{
							__result = ((targetAgent != null) ? targetAgent.GetWorldPosition() : WorldPosition.Invalid);
							Stance value2 = null;
							AgentStances.values.TryGetValue(unit, out value2);
							if (unit != null && value2 != null)
							{
								num = MathF.Lerp(0.1f, 1f, value2.posture / value2.maxPosture, 1E-05f);
								num2 = MathF.Lerp(0.33f, 1f, value2.stamina / value2.maxStamina, 1E-05f);
							}
						}
						int battleTier = unit.Character.GetBattleTier();
						float num3 = MathF.Lerp(0.33f, 1f, unit.Health / unit.HealthLimit, 1E-05f);
						bool isSoldier = unit.Character.IsSoldier;
						int num4 = LimitCount(((List<Agent>)(object)val14).Count, 10);
						int num5 = LimitCount(((List<Agent>)(object)val15).Count, 5);
						int num6 = LimitCount(((List<Agent>)(object)val16).Count, 5);
						int num7 = LimitCount(((List<Agent>)(object)val17).Count, 10);
						int num8 = 0;
						int num9 = 0;
						MissionWeapon val18 = unit.WieldedOffhandWeapon;
						if (!((MissionWeapon)(ref val18)).IsEmpty)
						{
							val18 = unit.WieldedOffhandWeapon;
							if (((MissionWeapon)(ref val18)).IsShield())
							{
								num8++;
							}
						}
						if (__instance.ArrangementOrder == ArrangementOrder.ArrangementOrderShieldWall)
						{
							num8 += 2;
						}
						if (__instance.ArrangementOrder == ArrangementOrder.ArrangementOrderLoose)
						{
							num8--;
						}
						val18 = unit.WieldedWeapon;
						if (!((MissionWeapon)(ref val18)).IsEmpty)
						{
							val18 = unit.WieldedWeapon;
							if (((MissionWeapon)(ref val18)).CurrentUsageItem != null)
							{
								val18 = unit.WieldedWeapon;
								if (((MissionWeapon)(ref val18)).CurrentUsageItem.IsTwoHanded)
								{
									num9++;
								}
							}
						}
						bool flag = Utilities.IsBannerBearer(unit);
						bool isHero = unit.Character.IsHero;
						bool flag2 = num4 <= 1 && num7 <= 1;
						float num10 = (float)num4 * 0.5f + (float)num7 - (float)num6 - (float)num5 + (float)((num7 > 0 && (num6 < 2 || num5 < 2)) ? 3 : 0);
						float num11 = num4 + num7;
						float num12 = 0f - (float)num4 * 0.5f + (float)num5 + (float)num6 - (float)num7 + (float)((!isSoldier) ? 2 : 0) + (float)(isHero ? (-3) : 0);
						float num13 = (float)num4 * 1.25f + (float)num6 - (float)num5 - (float)num7;
						float num14 = (float)num4 * 1.25f + (float)num5 - (float)num6 - (float)num7;
						if (flag)
						{
							num12 -= 3f;
							num13 *= ((num13 > 0f) ? (-1f) : 1f);
							num14 *= ((num14 > 0f) ? (-1f) : 1f);
						}
						if (flag2 && !flag)
						{
							num12 += 3f;
						}
						if (num8 > 0)
						{
							num10 += (float)num8;
							num13 -= (float)num8 / 2f;
							num14 -= (float)num8 / 2f;
						}
						if (num9 > 0)
						{
							num12 += (float)num9;
							num13 += (float)num9;
							num14 += (float)num9;
						}
						num12 = ((num12 > 0f) ? (num12 * num2) : num12);
						value.AIMindset.SetValue(AIMindset.AIDecision.Attack, (num12 > 0f) ? (num12 * (num * num3)) : num12);
						value.AIMindset.SetValue(AIMindset.AIDecision.BackStep, (num11 > 0f) ? (num11 * (2f - num)) : num11);
						value.AIMindset.SetValue(AIMindset.AIDecision.FindAlly, (num10 > 0f) ? (num10 * (2f - num)) : num10);
						value.AIMindset.SetValue(AIMindset.AIDecision.FlankAllyLeft, (num13 > 0f) ? num13 : num13);
						value.AIMindset.SetValue(AIMindset.AIDecision.FlankAllyRight, (num14 > 0f) ? num14 : num14);
						if (value.AIMindset.AIDecisionTimer == null)
						{
							if (num < 0.5f && num7 == 0)
							{
								value.AIMindset.currentDecision = AIMindset.AIDecision.Rest;
							}
							else
							{
								value.AIMindset.getDecision(out value.AIMindset.currentDecision);
							}
							value.AIMindset.AIDecisionTimer = new Timer(Mission.Current.CurrentTime, MBRandom.RandomFloatRanged(0f, 2f), false);
						}
						else if (value.AIMindset.AIDecisionTimer.Check(Mission.Current.CurrentTime))
						{
							value.AIMindset.AIDecisionTimer = null;
						}
						value.AIMindset.shouldClearTargetFrame = true;
						switch (value.AIMindset.currentDecision)
						{
						case AIMindset.AIDecision.Rest:
						{
							__result = unit.GetWorldPosition();
							Agent obj2 = unit;
							val9 = unit.GetWorldPosition();
							obj2.SetTargetPosition(((WorldPosition)(ref val9)).AsVec2);
							return false;
						}
						case AIMindset.AIDecision.Attack:
							if (__instance.IsAIControlled && targetAgent != null && targetAgent.IsActive() && val8.IsActive() && unit != null && targetAgent != val8 && (val8.HasMount || val8.IsRunningAway) && targetAgent != null)
							{
								WorldPosition worldPosition3 = unit.GetWorldPosition();
								Vec2 val22 = asVec + val11 * MBRandom.RandomFloatRanged(0.15f, 0.5f);
								if (IsPositionOccupied(current, val22, unit))
								{
									__result = unit.GetWorldPosition();
									unit.SetTargetPosition(asVec);
									return false;
								}
								((WorldPosition)(ref worldPosition3)).SetVec2(val22);
								__result = targetAgent.GetWorldPosition();
								unit.SetTargetPosition(((WorldPosition)(ref worldPosition3)).AsVec2);
								return false;
							}
							return true;
						case AIMindset.AIDecision.BackStep:
						{
							WorldPosition worldPosition5 = unit.GetWorldPosition();
							Vec2 val24 = asVec - (val11 + __instance.Direction) / 2f * MBRandom.RandomFloatRanged(0f, 0.3f);
							if (IsPositionOccupied(current, val24, unit))
							{
								__result = unit.GetWorldPosition();
								unit.SetTargetPosition(asVec);
								return false;
							}
							((WorldPosition)(ref worldPosition5)).SetVec2(val24);
							unit.SetTargetPosition(((WorldPosition)(ref worldPosition5)).AsVec2);
							__result = worldPosition5;
							return false;
						}
						case AIMindset.AIDecision.FindAlly:
						{
							WorldPosition worldPosition2 = unit.GetWorldPosition();
							val9 = getNearbyAllyWorldPosition(current, asVec, unit);
							Vec2 val20 = ((WorldPosition)(ref val9)).AsVec2 - asVec;
							Vec2 val21 = asVec + val20 * MBRandom.RandomFloatRanged(0.15f, 0.3f);
							if (IsPositionOccupied(current, val21, unit))
							{
								__result = unit.GetWorldPosition();
								unit.SetTargetPosition(asVec);
								return false;
							}
							((WorldPosition)(ref worldPosition2)).SetVec2(val21);
							__result = worldPosition2;
							unit.SetTargetPosition(((WorldPosition)(ref worldPosition2)).AsVec2);
							return false;
						}
						case AIMindset.AIDecision.FlankAllyLeft:
						{
							WorldPosition worldPosition4 = unit.GetWorldPosition();
							Vec2 val23 = asVec + val12 * MBRandom.RandomFloatRanged(0.15f, 0.3f);
							if (IsPositionOccupied(current, val23, unit))
							{
								__result = unit.GetWorldPosition();
								unit.SetTargetPosition(asVec);
								return false;
							}
							((WorldPosition)(ref worldPosition4)).SetVec2(val23);
							__result = worldPosition4;
							unit.SetTargetPosition(((WorldPosition)(ref worldPosition4)).AsVec2);
							return false;
						}
						case AIMindset.AIDecision.FlankAllyRight:
						{
							WorldPosition worldPosition = unit.GetWorldPosition();
							Vec2 val19 = asVec + val13 * MBRandom.RandomFloatRanged(0.15f, 0.3f);
							if (IsPositionOccupied(current, val19, unit))
							{
								__result = unit.GetWorldPosition();
								unit.SetTargetPosition(asVec);
								return false;
							}
							((WorldPosition)(ref worldPosition)).SetVec2(val19);
							__result = worldPosition;
							unit.SetTargetPosition(((WorldPosition)(ref worldPosition)).AsVec2);
							return false;
						}
						}
					}
				}
			}
			goto IL_0fdb;
			IL_0fdb:
			return true;
		}

		public static WorldPosition getNearbyAllyWorldPosition(Mission mission, Vec2 unitPosition, Agent unit)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			MBList<Agent> val = new MBList<Agent>();
			val = mission.GetNearbyAllyAgents(unitPosition, 1.5f, unit.Team, val);
			if (((List<Agent>)(object)val).Count == 0)
			{
				val = mission.GetNearbyAllyAgents(unitPosition, 3f, unit.Team, val);
			}
			if (((List<Agent>)(object)val).Count == 0)
			{
				val = mission.GetNearbyAllyAgents(unitPosition, 20f, unit.Team, val);
			}
			if (((List<Agent>)(object)val).Count > 0)
			{
				List<Agent> list = ((IEnumerable<Agent>)val).ToList();
				list.Remove(unit);
				if (list.Count == 0)
				{
					return unit.GetWorldPosition();
				}
				if (list.Count == 1)
				{
					return list[0].GetWorldPosition();
				}
				float num = 10000f;
				WorldPosition worldPosition = unit.GetWorldPosition();
				foreach (Agent item in list)
				{
					if (item != unit)
					{
						WorldPosition worldPosition2 = item.GetWorldPosition();
						float num2 = ((Vec2)(ref unitPosition)).Distance(((WorldPosition)(ref worldPosition2)).AsVec2);
						if (num > num2)
						{
							worldPosition = item.GetWorldPosition();
							num = num2;
						}
					}
				}
				Vec2 val2 = ((WorldPosition)(ref worldPosition)).AsVec2 - unitPosition;
				Vec2 val3 = ((Vec2)(ref val2)).Normalized();
				float num3 = ((Vec2)(ref unitPosition)).Distance(((WorldPosition)(ref worldPosition)).AsVec2);
				if (num3 > 0.6f)
				{
					((WorldPosition)(ref worldPosition)).SetVec2(unitPosition + val3 * MBRandom.RandomFloatRanged(0.15f, 0.3f));
				}
				else
				{
					((WorldPosition)(ref worldPosition)).SetVec2(unitPosition);
				}
				return worldPosition;
			}
			return unit.GetWorldPosition();
		}

		public static bool IsPositionOccupied(Mission mission, Vec2 position, Agent self)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			MBList<Agent> val = new MBList<Agent>();
			val = mission.GetNearbyAgents(position, 0.7f, val);
			for (int i = 0; i < ((List<Agent>)(object)val).Count; i++)
			{
				if (((List<Agent>)(object)val)[i] != self && ((List<Agent>)(object)val)[i].IsActive())
				{
					return true;
				}
			}
			return false;
		}
	}

	public static ConcurrentDictionary<Agent, AIDecision> aiDecisionCooldownDict = new ConcurrentDictionary<Agent, AIDecision>();

	public static bool IsActivelyAttacking(Agent agent)
	{
		return false;
	}

	public static float NormalizeCount(int count, int max)
	{
		return MathF.Min((float)count / (float)max, 1f);
	}

	public static int LimitCount(int count, int max)
	{
		return MathF.Min(max, count);
	}
}
