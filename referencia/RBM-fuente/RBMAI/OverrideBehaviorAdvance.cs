using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(BehaviorAdvance))]
internal class OverrideBehaviorAdvance
{
	public static Dictionary<Formation, WorldPosition> positionsStorage = new Dictionary<Formation, WorldPosition>();

	public static Dictionary<Formation, int> waitCountStorage = new Dictionary<Formation, int>();

	public static Dictionary<Formation, float> advanceTimerStorage = new Dictionary<Formation, float>();

	public static Dictionary<Formation, float> advanceScaleStartStorage = new Dictionary<Formation, float>();

	public static Dictionary<Formation, float> advanceLastTickStorage = new Dictionary<Formation, float>();

	private static readonly MethodInfo CalculateCurrentOrderMethod = typeof(BehaviorAdvance).GetMethod("CalculateCurrentOrder", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo CurrentTacticField = typeof(TeamAIComponent).GetField("_currentTactic", BindingFlags.Instance | BindingFlags.NonPublic);

	[HarmonyPrefix]
	[HarmonyPatch("CalculateCurrentOrder")]
	private unsafe static bool PrefixCalculateCurrentOrder(ref BehaviorAdvance __instance, ref MovementOrder ____currentOrder, ref FacingOrder ___CurrentFacingOrder)
	{
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Invalid comparison between Unknown and I4
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Invalid comparison between Unknown and I4
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		Formation val;
		WorldPosition cachedMedianPosition;
		if (((BehaviorComponent)__instance).Formation != null && ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null)
		{
			val = Utilities.FindSignificantEnemy(((BehaviorComponent)__instance).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
			if (((BehaviorComponent)__instance).Formation.QuerySystem.IsInfantryFormation && !Utilities.FormationFightingInMelee(((BehaviorComponent)__instance).Formation, 0.5f))
			{
				Formation formation = ((BehaviorComponent)__instance).Formation;
				object obj;
				if (formation == null)
				{
					obj = null;
				}
				else
				{
					Team team = formation.Team;
					obj = ((team != null) ? team.TeamAI : null);
				}
				if (obj != null)
				{
					FieldInfo currentTacticField = CurrentTacticField;
					Formation formation2 = ((BehaviorComponent)__instance).Formation;
					object obj2;
					if (formation2 == null)
					{
						obj2 = null;
					}
					else
					{
						Team team2 = formation2.Team;
						obj2 = ((team2 != null) ? team2.TeamAI : null);
					}
					if (currentTacticField.GetValue(obj2) != null)
					{
						FieldInfo currentTacticField2 = CurrentTacticField;
						Formation formation3 = ((BehaviorComponent)__instance).Formation;
						object obj3;
						if (formation3 == null)
						{
							obj3 = null;
						}
						else
						{
							Team team3 = formation3.Team;
							obj3 = ((team3 != null) ? team3.TeamAI : null);
						}
						if (currentTacticField2.GetValue(obj3).ToString().Contains("SplitArchers"))
						{
							Formation val2 = Utilities.FindSignificantAlly(((BehaviorComponent)__instance).Formation, includeInfantry: false, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
							if (val2 != null)
							{
								cachedMedianPosition = val2.QuerySystem.Formation.CachedMedianPosition;
								Vec2 asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
								cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
								Vec2 val3 = asVec - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
								float num = ((Vec2)(ref val3)).Normalize();
								if (num - val2.Width / 2f - ((BehaviorComponent)__instance).Formation.Width / 2f > 60f)
								{
									____currentOrder = MovementOrder.MovementOrderMove(((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition);
									return false;
								}
							}
						}
					}
				}
				Formation val4 = Utilities.FindSignificantEnemy(((BehaviorComponent)__instance).Formation, includeInfantry: false, includeRanged: false, includeCavalry: true, includeMountedSkirmishers: false, includeHorseArchers: false);
				if (val4 != null && !val4.QuerySystem.IsCavalryFormation)
				{
					val4 = null;
				}
				float num2 = 0f;
				float num3 = 1f;
				if (val != null)
				{
					cachedMedianPosition = val.QuerySystem.Formation.CachedMedianPosition;
					Vec2 asVec2 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
					Vec2 val5 = asVec2 - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					num3 = ((Vec2)(ref val5)).Normalize();
				}
				if (val4 != null)
				{
					cachedMedianPosition = val4.QuerySystem.Formation.CachedMedianPosition;
					Vec2 asVec3 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
					Vec2 val6 = asVec3 - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					num2 = ((Vec2)(ref val6)).Normalize();
				}
				if (val4 != null && num2 <= num3 && val4.CountOfUnits > ((BehaviorComponent)__instance).Formation.CountOfUnits / 10 && num3 > 35f)
				{
					if (val4.TargetFormation == ((BehaviorComponent)__instance).Formation)
					{
						MovementOrder readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)val4.GetReadonlyMovementOrderReference());
						if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 5)
						{
							readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)val4.GetReadonlyMovementOrderReference());
							if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 4)
							{
								goto IL_0430;
							}
						}
						cachedMedianPosition = val4.QuerySystem.Formation.CachedMedianPosition;
						Vec2 asVec4 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
						Vec2 val7 = asVec4 - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						WorldPosition cachedMedianPosition2 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
						WorldPosition value = WorldPosition.Invalid;
						positionsStorage.TryGetValue(((BehaviorComponent)__instance).Formation, out value);
						if (!((WorldPosition)(ref value)).IsValid)
						{
							positionsStorage.Add(((BehaviorComponent)__instance).Formation, cachedMedianPosition2);
							____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition2);
						}
						else
						{
							____currentOrder = MovementOrder.MovementOrderMove(value);
						}
						if (num2 > 10f)
						{
							___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(((Vec2)(ref val7)).Normalized());
						}
						((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderShieldWall);
						return false;
					}
					goto IL_0430;
				}
				if (val != null && num3 < 60f && Utilities.FormationActiveSkirmishersRatio(((BehaviorComponent)__instance).Formation, 0.33f))
				{
					WorldPosition cachedMedianPosition3 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
					WorldPosition value2 = WorldPosition.Invalid;
					positionsStorage.TryGetValue(((BehaviorComponent)__instance).Formation, out value2);
					if (!((WorldPosition)(ref value2)).IsValid)
					{
						positionsStorage.Add(((BehaviorComponent)__instance).Formation, cachedMedianPosition3);
						____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition3);
					}
					else
					{
						____currentOrder = MovementOrder.MovementOrderMove(value2);
					}
					return false;
				}
				goto IL_04f1;
			}
			goto IL_0504;
		}
		goto IL_07ad;
		IL_04f1:
		positionsStorage.Remove(((BehaviorComponent)__instance).Formation);
		goto IL_0504;
		IL_07ad:
		return true;
		IL_0504:
		if (val != null)
		{
			FormationQuerySystem querySystem = val.QuerySystem;
			cachedMedianPosition = querySystem.Formation.CachedMedianPosition;
			Vec2 asVec5 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
			cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
			Vec2 val8 = asVec5 - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
			float num4 = ((Vec2)(ref val8)).Normalize();
			Vec2 val9 = -querySystem.Formation.Direction;
			float currentTime = Mission.Current.CurrentTime;
			advanceLastTickStorage.TryGetValue(((BehaviorComponent)__instance).Formation, out var value3);
			bool flag = currentTime - value3 > 2f;
			advanceLastTickStorage[((BehaviorComponent)__instance).Formation] = currentTime;
			if (!advanceScaleStartStorage.TryGetValue(((BehaviorComponent)__instance).Formation, out var value4) || flag)
			{
				value4 = currentTime;
				advanceScaleStartStorage[((BehaviorComponent)__instance).Formation] = value4;
			}
			if (advanceTimerStorage.TryGetValue(((BehaviorComponent)__instance).Formation, out var value5))
			{
				if (currentTime - value5 < 20f)
				{
					___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val9);
					return false;
				}
				advanceTimerStorage.Remove(((BehaviorComponent)__instance).Formation);
				value4 = currentTime;
				advanceScaleStartStorage[((BehaviorComponent)__instance).Formation] = value4;
			}
			float num5 = MBMath.ClampFloat((currentTime - value4) / 10f, 0f, 1f);
			float num6 = (MBMath.ClampFloat(num4 * 0.3f, 10f, 50f) + ((BehaviorComponent)__instance).Formation.Depth * 0.5f) * num5;
			cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
			Vec2 val10 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2 + val8 * num6;
			WorldPosition cachedMedianPosition4 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
			((WorldPosition)(ref cachedMedianPosition4)).SetVec2(val10);
			if (Mission.Current.IsPositionInsideBoundaries(val10) && ((WorldPosition)(ref cachedMedianPosition4)).GetNavMesh() != UIntPtr.Zero)
			{
				____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition4);
			}
			else
			{
				WorldPosition cachedMedianPosition5 = querySystem.Formation.CachedMedianPosition;
				((WorldPosition)(ref cachedMedianPosition5)).SetVec2(((WorldPosition)(ref cachedMedianPosition5)).AsVec2 + querySystem.Formation.Direction * querySystem.Formation.Depth * 0.5f);
				advanceTimerStorage[((BehaviorComponent)__instance).Formation] = currentTime;
				____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition5);
			}
			___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val9);
			return false;
		}
		goto IL_07ad;
		IL_0430:
		positionsStorage.Remove(((BehaviorComponent)__instance).Formation);
		goto IL_04f1;
	}

	[HarmonyPrefix]
	[HarmonyPatch("TickOccasionally")]
	private static bool PrefixTickOccasionally(ref BehaviorAdvance __instance, ref MovementOrder ____currentOrder, ref FacingOrder ___CurrentFacingOrder, ref bool ____isInShieldWallDistance, ref bool ____switchedToShieldWallRecently, ref Timer ____switchedToShieldWallTimer)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected I4, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		CalculateCurrentOrderMethod.Invoke(__instance, new object[0]);
		((BehaviorComponent)__instance).Formation.SetMovementOrder(((BehaviorComponent)__instance).CurrentOrder);
		if (((BehaviorComponent)__instance).Formation.QuerySystem.IsInfantryFormation)
		{
			ArrangementOrder arrangementOrder = ((BehaviorComponent)__instance).Formation.ArrangementOrder;
			OrderType orderType = ((ArrangementOrder)(ref arrangementOrder)).OrderType;
			OrderType val = orderType;
			switch (val - 16)
			{
			case 0:
				((BehaviorComponent)__instance).Formation.SetFormOrder(FormOrder.FormOrderCustom((float)((BehaviorComponent)__instance).Formation.CountOfUnitsWithoutDetachedOnes / 4.5f), true);
				break;
			case 2:
				((BehaviorComponent)__instance).Formation.SetFormOrder(FormOrder.FormOrderCustom((float)((BehaviorComponent)__instance).Formation.CountOfUnitsWithoutDetachedOnes / 2.75f), true);
				break;
			case 1:
				((BehaviorComponent)__instance).Formation.SetFormOrder(FormOrder.FormOrderCustom((float)((BehaviorComponent)__instance).Formation.CountOfUnitsWithoutDetachedOnes / 7f), true);
				break;
			}
			Formation val2 = Utilities.FindSignificantEnemy(((BehaviorComponent)__instance).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
			if (val2 != null)
			{
				Vec2 cachedAveragePosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition;
				WorldPosition cachedMedianPosition = val2.QuerySystem.Formation.CachedMedianPosition;
				float num = ((Vec2)(ref cachedAveragePosition)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
				if (num < 150f && ((BehaviorComponent)__instance).Formation.CountOfUnitsWithoutDetachedOnes >= 30)
				{
					((BehaviorComponent)__instance).Formation.SetFacingOrder(___CurrentFacingOrder);
					Utilities.DecideArrangementOrderForFormation(((BehaviorComponent)__instance).Formation);
					((BehaviorComponent)__instance).Formation.SetMovementOrder(____currentOrder);
				}
			}
		}
		((BehaviorComponent)__instance).Formation.SetMovementOrder(((BehaviorComponent)__instance).CurrentOrder);
		return false;
	}
}
