using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(BehaviorMountedSkirmish))]
internal class OverrideBehaviorMountedSkirmish
{
	public enum RotationDirection
	{
		Left,
		Right
	}

	public class RotationChangeClass
	{
		public int waitbeforeChangeCooldownMax = 100;

		public int waitbeforeChangeCooldownCurrent = 0;

		public RotationDirection rotationDirection = RotationDirection.Left;
	}

	private struct Ellipse(Vec2 center, float radius, float halfLength, Vec2 direction)
	{
		private readonly Vec2 _center = center;

		private readonly float _radius = radius;

		private readonly float _halfLength = halfLength;

		private readonly Vec2 _direction = direction;

		public Vec2 GetTargetPos(Vec2 position, float distance, RotationDirection rotationDirection)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			Vec2 val;
			Vec2 val2;
			if (rotationDirection == RotationDirection.Left)
			{
				val = _direction;
				val2 = ((Vec2)(ref val)).LeftVec();
			}
			else
			{
				val = _direction;
				val2 = ((Vec2)(ref val)).RightVec();
			}
			Vec2 val3 = _center + val2 * _halfLength;
			Vec2 val4 = _center - val2 * _halfLength;
			Vec2 val5 = position - _center;
			val = ((Vec2)(ref val5)).Normalized();
			bool flag = ((Vec2)(ref val)).DotProduct(_direction) > 0f;
			Vec2 val6 = ((Vec2)(ref val5)).DotProduct(val2) * val2;
			bool flag2 = ((Vec2)(ref val6)).Length < _halfLength;
			bool flag3 = true;
			if (flag2)
			{
				position = _center + val6 + _direction * (_radius * (float)(flag ? 1 : (-1)));
			}
			else
			{
				flag3 = ((Vec2)(ref val6)).DotProduct(val2) > 0f;
				val = position - (flag3 ? val3 : val4);
				Vec2 val7 = ((Vec2)(ref val)).Normalized();
				position = (flag3 ? val3 : val4) + val7 * _radius;
			}
			Vec2 val8 = _center + val6;
			float num = (float)Math.PI * 2f * _radius;
			while (distance > 0f)
			{
				if (flag2 && flag)
				{
					val = val3 - val8;
					float num2;
					if (!(((Vec2)(ref val)).Length < distance))
					{
						num2 = distance;
					}
					else
					{
						val = val3 - val8;
						num2 = ((Vec2)(ref val)).Length;
					}
					float num3 = num2;
					val = val3 - val8;
					position = val8 + ((Vec2)(ref val)).Normalized() * num3;
					position += _direction * _radius;
					distance -= num3;
					flag2 = false;
					flag3 = true;
				}
				else if (!flag2 && flag3)
				{
					val = position - val3;
					Vec2 val9 = ((Vec2)(ref val)).Normalized();
					val = _direction;
					float num4 = MathF.Acos(MBMath.ClampFloat(((Vec2)(ref val)).DotProduct(val9), -1f, 1f));
					float num5 = (float)Math.PI * 2f * (distance / num);
					float num6 = ((num4 + num5 < (float)Math.PI) ? (num4 + num5) : ((float)Math.PI));
					float num7 = (num6 - num4) / (float)Math.PI * (num / 2f);
					Vec2 direction = _direction;
					((Vec2)(ref direction)).RotateCCW(num6);
					position = val3 + direction * _radius;
					distance -= num7;
					flag2 = true;
					flag = false;
				}
				else if (flag2)
				{
					val = val4 - val8;
					float num8;
					if (!(((Vec2)(ref val)).Length < distance))
					{
						num8 = distance;
					}
					else
					{
						val = val4 - val8;
						num8 = ((Vec2)(ref val)).Length;
					}
					float num9 = num8;
					val = val4 - val8;
					position = val8 + ((Vec2)(ref val)).Normalized() * num9;
					position -= _direction * _radius;
					distance -= num9;
					flag2 = false;
					flag3 = false;
				}
				else
				{
					val = position - val4;
					Vec2 val10 = ((Vec2)(ref val)).Normalized();
					val = _direction;
					float num10 = MathF.Acos(MBMath.ClampFloat(((Vec2)(ref val)).DotProduct(val10), -1f, 1f));
					float num11 = (float)Math.PI * 2f * (distance / num);
					float num12 = ((num10 - num11 > 0f) ? (num10 - num11) : 0f);
					float num13 = num10 - num12;
					float num14 = num13 / (float)Math.PI * (num / 2f);
					Vec2 val11 = val10;
					((Vec2)(ref val11)).RotateCCW(num13);
					position = val4 + val11 * _radius;
					distance -= num14;
					flag2 = true;
					flag = true;
				}
			}
			return position;
		}
	}

	public static Dictionary<Formation, RotationChangeClass> rotationDirectionDictionary = new Dictionary<Formation, RotationChangeClass>();

	[HarmonyPostfix]
	[HarmonyPatch("CalculateCurrentOrder")]
	private static void PostfixCalculateCurrentOrder(BehaviorMountedSkirmish __instance, ref bool ____engaging, ref MovementOrder ____currentOrder, ref bool ____isEnemyReachable, ref FacingOrder ___CurrentFacingOrder)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		WorldPosition cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
		WorldPosition cachedMedianPosition2 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
		Formation val = Utilities.FindSignificantEnemy(((BehaviorComponent)__instance).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
		FormationQuerySystem val2 = null;
		val2 = ((val == null) ? ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation : val.QuerySystem);
		____isEnemyReachable = val2 != null && (!(((BehaviorComponent)__instance).Formation.Team.TeamAI is TeamAISiegeComponent) || !TeamAISiegeComponent.IsFormationInsideCastle(val2.Formation, false, 0.4f));
		if (!____isEnemyReachable)
		{
			((WorldPosition)(ref cachedMedianPosition)).SetVec2(((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition);
		}
		else
		{
			Vec2 val3 = ((BehaviorComponent)__instance).Formation.QuerySystem.AverageAllyPosition - ((BehaviorComponent)__instance).Formation.Team.QuerySystem.AverageEnemyPosition;
			int num;
			if (!(((Vec2)(ref val3)).LengthSquared <= 160000f))
			{
				if (____engaging)
				{
					num = ((!(((BehaviorComponent)__instance).Formation.QuerySystem.UnderRangedAttackRatio * 0.2f > ((BehaviorComponent)__instance).Formation.QuerySystem.MakingRangedAttackRatio)) ? 1 : 0);
				}
				else
				{
					val3 = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition - ((BehaviorComponent)__instance).Formation.QuerySystem.AverageAllyPosition;
					num = ((((Vec2)(ref val3)).LengthSquared <= 160000f) ? 1 : 0);
				}
			}
			else
			{
				num = 1;
			}
			____engaging = (byte)num != 0;
			WorldPosition val4;
			if (!____engaging)
			{
				Scene scene = Mission.Current.Scene;
				float x = ((BehaviorComponent)__instance).Formation.QuerySystem.AverageAllyPosition.x;
				float y = ((BehaviorComponent)__instance).Formation.QuerySystem.AverageAllyPosition.y;
				val4 = ((BehaviorComponent)__instance).Formation.Team.GetMedianPosition(((BehaviorComponent)__instance).Formation.Team.GetAveragePosition());
				((WorldPosition)(ref cachedMedianPosition))._002Ector(scene, new Vec3(x, y, ((WorldPosition)(ref val4)).GetNavMeshZ() + 100f, -1f));
			}
			else
			{
				Formation val5 = val2.Formation;
				if (((BehaviorComponent)__instance).Formation != null && ((BehaviorComponent)__instance).Formation.QuerySystem.IsInfantryFormation)
				{
					val5 = Utilities.FindSignificantEnemyToPosition(((BehaviorComponent)__instance).Formation, cachedMedianPosition, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false, withSide: false);
				}
				if (val5 != null && val5.QuerySystem != null)
				{
					bool flag = val5.QuerySystem.IsCavalryFormation || val5.QuerySystem.IsRangedCavalryFormation;
					float radius = 60f;
					if (!((BehaviorComponent)__instance).Formation.QuerySystem.IsRangedCavalryFormation)
					{
						radius = 30f;
					}
					if (!rotationDirectionDictionary.TryGetValue(((BehaviorComponent)__instance).Formation, out var value))
					{
						value = new RotationChangeClass();
						rotationDirectionDictionary.Add(((BehaviorComponent)__instance).Formation, value);
					}
					if (((BehaviorComponent)__instance).Formation.QuerySystem.IsRangedCavalryFormation)
					{
						val4 = val5.QuerySystem.Formation.CachedMedianPosition;
						Ellipse ellipse = new Ellipse(((WorldPosition)(ref val4)).AsVec2, radius, (val5.ArrangementOrder == ArrangementOrder.ArrangementOrderLoose) ? (val5.Width * 0.25f) : (val5.Width * 0.5f), val5.Direction);
						((WorldPosition)(ref cachedMedianPosition)).SetVec2(ellipse.GetTargetPos(((BehaviorComponent)__instance).Formation.SmoothedAverageUnitPosition, 25f, value.rotationDirection));
					}
					else
					{
						val4 = val5.QuerySystem.Formation.CachedMedianPosition;
						Ellipse ellipse2 = new Ellipse(((WorldPosition)(ref val4)).AsVec2, radius, val5.Width * 0.5f, val5.Direction);
						((WorldPosition)(ref cachedMedianPosition)).SetVec2(ellipse2.GetTargetPos(((BehaviorComponent)__instance).Formation.SmoothedAverageUnitPosition, 25f, value.rotationDirection));
					}
					if (value.waitbeforeChangeCooldownCurrent > 0)
					{
						if (value.waitbeforeChangeCooldownCurrent > value.waitbeforeChangeCooldownMax)
						{
							value.waitbeforeChangeCooldownCurrent = 0;
							rotationDirectionDictionary[((BehaviorComponent)__instance).Formation] = value;
						}
						else
						{
							value.waitbeforeChangeCooldownCurrent++;
							rotationDirectionDictionary[((BehaviorComponent)__instance).Formation] = value;
						}
						Vec2 currentPosition = val5.CurrentPosition;
						val3 = val5.Direction;
						((WorldPosition)(ref cachedMedianPosition)).SetVec2(currentPosition + ((Vec2)(ref val3)).Normalized() * (((BehaviorComponent)__instance).Formation.Depth / 2f + val5.Depth / 2f + 50f));
						if (((WorldPosition)(ref cachedMedianPosition)).GetNavMesh() == UIntPtr.Zero || !Mission.Current.IsPositionInsideBoundaries(((WorldPosition)(ref cachedMedianPosition)).AsVec2))
						{
							Vec2 currentPosition2 = val5.CurrentPosition;
							val3 = val5.Direction;
							((WorldPosition)(ref cachedMedianPosition)).SetVec2(currentPosition2 + ((Vec2)(ref val3)).Normalized() * (0f - (((BehaviorComponent)__instance).Formation.Depth / 2f + val5.Depth / 2f + 50f)));
						}
					}
					val3 = Mission.Current.GetClosestBoundaryPosition(((BehaviorComponent)__instance).Formation.CurrentPosition);
					float num2 = ((Vec2)(ref val3)).Distance(((BehaviorComponent)__instance).Formation.CurrentPosition);
					if (num2 <= ((BehaviorComponent)__instance).Formation.Width / 2f)
					{
						if (value.waitbeforeChangeCooldownCurrent > value.waitbeforeChangeCooldownMax)
						{
							value.waitbeforeChangeCooldownCurrent = 0;
							rotationDirectionDictionary[((BehaviorComponent)__instance).Formation] = value;
						}
						else
						{
							value.waitbeforeChangeCooldownCurrent++;
							rotationDirectionDictionary[((BehaviorComponent)__instance).Formation] = value;
						}
					}
				}
				else
				{
					((WorldPosition)(ref cachedMedianPosition)).SetVec2(((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedAveragePosition);
				}
			}
		}
		if (((WorldPosition)(ref cachedMedianPosition)).GetNavMesh() == UIntPtr.Zero || !Mission.Current.IsPositionInsideBoundaries(((WorldPosition)(ref cachedMedianPosition)).AsVec2))
		{
			cachedMedianPosition = ((BehaviorComponent)__instance).Formation.QuerySystem.Formation.CachedMedianPosition;
			____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
		}
		else
		{
			____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch("GetAiWeight")]
	private static void PostfixGetAiWeight(ref BehaviorMountedSkirmish __instance, ref float __result, ref bool ____isEnemyReachable)
	{
		if (((BehaviorComponent)__instance).Formation != null && ((BehaviorComponent)__instance).Formation.QuerySystem.IsCavalryFormation)
		{
			if (Utilities.CheckIfMountedSkirmishFormation(((BehaviorComponent)__instance).Formation, 0.6f))
			{
				__result = 5f;
			}
			else
			{
				__result = 0f;
			}
			return;
		}
		if (((BehaviorComponent)__instance).Formation != null && ((BehaviorComponent)__instance).Formation.QuerySystem.IsRangedCavalryFormation)
		{
			if (!____isEnemyReachable)
			{
				__result = 0.01f;
				return;
			}
			float num = 0f;
			if (!Utilities.HasBattleBeenJoined(((BehaviorComponent)__instance).Formation, hasBattleBeenJoined: false))
			{
				foreach (Formation item in Utilities.FindSignificantArcherFormations(((BehaviorComponent)__instance).Formation))
				{
					num += item.QuerySystem.FormationPower;
				}
				if (num > 0f && ((BehaviorComponent)__instance).Formation.QuerySystem.FormationPower > 0f && ((BehaviorComponent)__instance).Formation.QuerySystem.FormationPower / num < 0.75f)
				{
					__result = 1000f;
					return;
				}
			}
			__result = 1000f;
			return;
		}
		int countOfSkirmishers = 0;
		((BehaviorComponent)__instance).Formation.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
		{
			if (Utilities.CheckIfSkirmisherAgent(agent, 1f))
			{
				countOfSkirmishers++;
			}
		});
		if ((float)(countOfSkirmishers / ((BehaviorComponent)__instance).Formation.CountOfUnits) > 0.6f)
		{
			__result = 1f;
		}
		else
		{
			__result = 0f;
		}
	}
}
