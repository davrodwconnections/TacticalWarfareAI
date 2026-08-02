using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

public class RBMBehaviorHorseArcherSkirmish : BehaviorComponent
{
	private struct Ellipse(Vec2 center, float radius, float halfLength, Vec2 direction)
	{
		private readonly Vec2 _center = center;

		private readonly float _radius = radius;

		private readonly float _halfLength = halfLength;

		private readonly Vec2 _direction = direction;

		public Vec2 GetTargetPos(Vec2 position, float distance)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Unknown result type (might be due to invalid IL or missing references)
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			Vec2 val = _direction;
			Vec2 val2 = ((Vec2)(ref val)).LeftVec();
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

	private bool _isEnemyReachable = true;

	private bool _engaging = true;

	public RBMBehaviorHorseArcherSkirmish(Formation formation)
		: base(formation)
	{
		((BehaviorComponent)this).CalculateCurrentOrder();
		((BehaviorComponent)this).BehaviorCoherence = 0.5f;
	}

	protected override void CalculateCurrentOrder()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		WorldPosition cachedMedianPosition = ((BehaviorComponent)this).Formation.CachedMedianPosition;
		Formation val = Utilities.FindSignificantEnemy(((BehaviorComponent)this).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
		_isEnemyReachable = val != null && (!(((BehaviorComponent)this).Formation.Team.TeamAI is TeamAISiegeComponent) || !TeamAISiegeComponent.IsFormationInsideCastle(val, false, 0.4f));
		if (!_isEnemyReachable)
		{
			((WorldPosition)(ref cachedMedianPosition)).SetVec2(((BehaviorComponent)this).Formation.CachedAveragePosition);
		}
		else
		{
			Vec2 val2 = ((BehaviorComponent)this).Formation.QuerySystem.AverageAllyPosition - ((BehaviorComponent)this).Formation.Team.QuerySystem.AverageEnemyPosition;
			bool flag = ((Vec2)(ref val2)).LengthSquared <= 3600f;
			bool engaging = _engaging;
			int num;
			if (!flag)
			{
				if (_engaging)
				{
					num = ((!(((BehaviorComponent)this).Formation.QuerySystem.UnderRangedAttackRatio * 0.5f > ((BehaviorComponent)this).Formation.QuerySystem.MakingRangedAttackRatio)) ? 1 : 0);
				}
				else
				{
					val2 = ((BehaviorComponent)this).Formation.CachedAveragePosition - ((BehaviorComponent)this).Formation.QuerySystem.AverageAllyPosition;
					num = ((((Vec2)(ref val2)).LengthSquared <= 3600f) ? 1 : 0);
				}
			}
			else
			{
				num = 1;
			}
			bool flag2 = (byte)num != 0;
			_engaging = (byte)num != 0;
			engaging = flag2;
			WorldPosition val3;
			if (_engaging)
			{
				if (val != null)
				{
					float radius = 60f;
					if (!((BehaviorComponent)this).Formation.QuerySystem.IsRangedCavalryFormation)
					{
						radius = 30f;
					}
					val3 = val.CachedMedianPosition;
					Ellipse ellipse = new Ellipse(((WorldPosition)(ref val3)).AsVec2, radius, val.Width * 0.5f, val.Direction);
					((WorldPosition)(ref cachedMedianPosition)).SetVec2(ellipse.GetTargetPos(((BehaviorComponent)this).Formation.CachedAveragePosition, 35f));
					base.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val.CachedAveragePosition);
				}
			}
			else
			{
				Scene scene = Mission.Current.Scene;
				float x = ((BehaviorComponent)this).Formation.QuerySystem.AverageAllyPosition.x;
				float y = ((BehaviorComponent)this).Formation.QuerySystem.AverageAllyPosition.y;
				val3 = ((BehaviorComponent)this).Formation.Team.GetMedianPosition(((BehaviorComponent)this).Formation.Team.GetAveragePosition());
				((WorldPosition)(ref cachedMedianPosition))._002Ector(scene, new Vec3(x, y, ((WorldPosition)(ref val3)).GetNavMeshZ() + 100f, -1f));
			}
		}
		if (((WorldPosition)(ref cachedMedianPosition)).GetNavMesh() == UIntPtr.Zero || !Mission.Current.IsPositionInsideBoundaries(((WorldPosition)(ref cachedMedianPosition)).AsVec2))
		{
			cachedMedianPosition = ((BehaviorComponent)this).Formation.CachedMedianPosition;
			((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
		}
		else
		{
			((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
		}
	}

	public override void TickOccasionally()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		((BehaviorComponent)this).CalculateCurrentOrder();
		((BehaviorComponent)this).Formation.SetMovementOrder(((BehaviorComponent)this).CurrentOrder);
		((BehaviorComponent)this).Formation.SetFacingOrder(base.CurrentFacingOrder);
	}

	protected override void OnBehaviorActivatedAux()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		((BehaviorComponent)this).CalculateCurrentOrder();
		((BehaviorComponent)this).Formation.SetMovementOrder(((BehaviorComponent)this).CurrentOrder);
		((BehaviorComponent)this).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
		((BehaviorComponent)this).Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
		((BehaviorComponent)this).Formation.SetFormOrder(FormOrder.FormOrderDeep, true);
		((BehaviorComponent)this).Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
	}

	protected override float GetAiWeight()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (((BehaviorComponent)this).Formation != null && ((BehaviorComponent)this).Formation.QuerySystem.IsCavalryFormation)
		{
			if (Utilities.CheckIfMountedSkirmishFormation(((BehaviorComponent)this).Formation, 0.6f))
			{
				return 5f;
			}
			return 0f;
		}
		if (((BehaviorComponent)this).Formation != null && ((BehaviorComponent)this).Formation.QuerySystem.IsRangedCavalryFormation)
		{
			Formation val = Utilities.FindSignificantEnemy(((BehaviorComponent)this).Formation, includeInfantry: false, includeRanged: false, includeCavalry: true, includeMountedSkirmishers: false, includeHorseArchers: false);
			if (val != null && val.QuerySystem.IsCavalryFormation)
			{
				WorldPosition cachedMedianPosition = ((BehaviorComponent)this).Formation.CachedMedianPosition;
				Vec2 asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
				cachedMedianPosition = val.CachedMedianPosition;
				if (((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2) < 55f && (float)val.CountOfUnits >= (float)((BehaviorComponent)this).Formation.CountOfUnits * 0.5f)
				{
					return 1000f;
				}
			}
			if (!_isEnemyReachable)
			{
				return 0.01f;
			}
			return 1000f;
		}
		int countOfSkirmishers = 0;
		((BehaviorComponent)this).Formation.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
		{
			if (Utilities.CheckIfSkirmisherAgent(agent, 1f))
			{
				countOfSkirmishers++;
			}
		});
		if ((float)(countOfSkirmishers / ((BehaviorComponent)this).Formation.CountOfUnits) > 0.6f)
		{
			return 1f;
		}
		return 0f;
	}
}
