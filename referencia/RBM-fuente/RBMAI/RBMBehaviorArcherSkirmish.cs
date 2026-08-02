using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

internal class RBMBehaviorArcherSkirmish : BehaviorComponent
{
	private enum BehaviorState
	{
		Approaching,
		Shooting,
		PullingBack,
		Flanking
	}

	private int flankCooldownMax = 40;

	public Timer repositionTimer = null;

	public Timer refreshPositionTimer = null;

	public Timer flankinTimer = null;

	public int side = MBRandom.RandomInt(2);

	public int cooldown = 0;

	public bool nudgeFormation;

	public bool wasShootingBefore = false;

	private BehaviorState _behaviorState = BehaviorState.PullingBack;

	private Timer _cantShootTimer;

	private bool firstTime = true;

	public RBMBehaviorArcherSkirmish(Formation formation)
		: base(formation)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		((BehaviorComponent)this).BehaviorCoherence = 0.5f;
		_cantShootTimer = new Timer(0f, 0f, true);
		((BehaviorComponent)this).CalculateCurrentOrder();
	}

	protected override void CalculateCurrentOrder()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Expected O, but got Unknown
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Expected O, but got Unknown
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0814: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_083f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_094e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0960: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_096a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0975: Unknown result type (might be due to invalid IL or missing references)
		//IL_097a: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_0988: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		WorldPosition cachedMedianPosition = ((BehaviorComponent)this).Formation.CachedMedianPosition;
		bool flag = false;
		if (((BehaviorComponent)this).Formation.Team.QuerySystem.RangedRatio >= 0.9f)
		{
			((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderCharge;
			return;
		}
		if (((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation == null)
		{
			((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderCharge;
			return;
		}
		Formation val = null;
		if (((BehaviorComponent)this).Formation != null && ((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null)
		{
			val = Utilities.FindSignificantEnemy(((BehaviorComponent)this).Formation, includeInfantry: true, includeRanged: false, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
		}
		if (val == null)
		{
			val = ((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation;
		}
		Formation val2 = null;
		val2 = Utilities.FindSignificantAlly(((BehaviorComponent)this).Formation, includeInfantry: true, includeRanged: false, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false, unitCountMatters: true);
		Vec2 val3 = val.SmoothedAverageUnitPosition - ((BehaviorComponent)this).Formation.SmoothedAverageUnitPosition;
		float num = ((Vec2)(ref val3)).Normalize();
		bool flag2 = Utilities.IsFormationShooting(((BehaviorComponent)this).Formation);
		float num2 = ((BehaviorComponent)this).Formation.Depth / 2f + ((BehaviorComponent)this).Formation.QuerySystem.MaximumMissileRange / 2f + val.Depth / 2f;
		FieldInfo field = typeof(TeamAIComponent).GetField("_currentTactic", BindingFlags.Instance | BindingFlags.NonPublic);
		field.DeclaringType.GetField("_currentTactic");
		Formation formation = ((BehaviorComponent)this).Formation;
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
			Formation formation2 = ((BehaviorComponent)this).Formation;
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
			if (field.GetValue(obj2) != null)
			{
				Formation formation3 = ((BehaviorComponent)this).Formation;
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
				if (field.GetValue(obj3).ToString().Contains("SplitArchers") && val != null)
				{
					Formation formation4 = ((BehaviorComponent)this).Formation;
					if (formation4 != null)
					{
						Team team4 = formation4.Team;
						if (((team4 != null) ? new int?(((IEnumerable<Formation>)team4.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).Count((Formation f) => f.QuerySystem.IsRangedFormation)) : ((int?)null)) > 1)
						{
							num2 += val.Width / 3.5f;
						}
					}
				}
			}
		}
		float num3 = 0f;
		BehaviorState behaviorState = _behaviorState;
		WorldPosition cachedMedianPosition2;
		Vec2 val5;
		switch (_behaviorState)
		{
		case BehaviorState.Shooting:
			if (flag2)
			{
				if (num > num2 * 1.1f)
				{
					_behaviorState = BehaviorState.Approaching;
				}
				else if (((BehaviorComponent)this).Formation.QuerySystem.IsRangedFormation && num < num2 * 0.4f)
				{
					Formation val6 = Utilities.FindSignificantAlly(((BehaviorComponent)this).Formation, includeInfantry: true, includeRanged: false, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
					if (val6 != null && val6.QuerySystem.IsInfantryFormation)
					{
						num3 = MBRandom.RandomFloat;
						_behaviorState = BehaviorState.PullingBack;
					}
				}
			}
			else if (((BehaviorComponent)this).Formation.QuerySystem.IsRangedFormation && num < num2 * 0.4f)
			{
				Formation val7 = Utilities.FindSignificantAlly(((BehaviorComponent)this).Formation, includeInfantry: true, includeRanged: false, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
				if (val7 != null && val7.QuerySystem.IsInfantryFormation)
				{
					cachedMedianPosition2 = val7.CachedMedianPosition;
					val5 = ((WorldPosition)(ref cachedMedianPosition2)).AsVec2;
					cachedMedianPosition2 = ((BehaviorComponent)this).Formation.CachedMedianPosition;
					if (((Vec2)(ref val5)).Distance(((WorldPosition)(ref cachedMedianPosition2)).AsVec2) <= ((BehaviorComponent)this).Formation.QuerySystem.MissileRangeAdjusted)
					{
						num3 = MBRandom.RandomFloat;
						_behaviorState = BehaviorState.PullingBack;
					}
				}
			}
			else if (refreshPositionTimer == null)
			{
				refreshPositionTimer = new Timer(Mission.Current.CurrentTime, 15f, true);
				_behaviorState = BehaviorState.Approaching;
			}
			else if (refreshPositionTimer.Check(Mission.Current.CurrentTime))
			{
				refreshPositionTimer = null;
			}
			break;
		case BehaviorState.Approaching:
			if (num < num2 * 0.4f)
			{
				num3 = MBRandom.RandomFloat;
				_behaviorState = BehaviorState.PullingBack;
				flag = true;
			}
			else if (num < num2 * 0.9f)
			{
				_behaviorState = BehaviorState.Shooting;
				flag = true;
			}
			else if (Utilities.IsFormationShooting(((BehaviorComponent)this).Formation, 0.2f) && num < num2 * 0.9f)
			{
				_behaviorState = BehaviorState.Shooting;
				flag = true;
			}
			else if (num < num2 * 0.9f && !wasShootingBefore)
			{
				_behaviorState = BehaviorState.Shooting;
				flag = true;
				wasShootingBefore = true;
			}
			break;
		case BehaviorState.PullingBack:
		{
			Formation val4 = Utilities.FindSignificantAlly(((BehaviorComponent)this).Formation, includeInfantry: true, includeRanged: false, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
			if (val4 != null)
			{
				cachedMedianPosition2 = val4.CachedMedianPosition;
				val5 = ((WorldPosition)(ref cachedMedianPosition2)).AsVec2;
				cachedMedianPosition2 = ((BehaviorComponent)this).Formation.CachedMedianPosition;
				if (((Vec2)(ref val5)).Distance(((WorldPosition)(ref cachedMedianPosition2)).AsVec2) > ((BehaviorComponent)this).Formation.QuerySystem.MissileRangeAdjusted)
				{
					_behaviorState = BehaviorState.Shooting;
					flag = true;
				}
			}
			if (val4 == null || !val4.QuerySystem.IsInfantryFormation)
			{
				_behaviorState = BehaviorState.Shooting;
				flag = true;
			}
			if (num > num2 * 0.9f)
			{
				_behaviorState = BehaviorState.Shooting;
				flag = true;
			}
			if (flag2 && num > num2 * 0.5f)
			{
				_behaviorState = BehaviorState.Shooting;
				flag = true;
			}
			break;
		}
		}
		if (Utilities.CheckIfOnlyCavRemaining(((BehaviorComponent)this).Formation))
		{
			_behaviorState = BehaviorState.Shooting;
		}
		bool flag3 = false;
		if (_behaviorState == BehaviorState.PullingBack || _behaviorState == BehaviorState.Approaching)
		{
			if (repositionTimer == null)
			{
				repositionTimer = new Timer(Mission.Current.CurrentTime, 5f, true);
			}
			else if (repositionTimer.Check(Mission.Current.CurrentTime))
			{
				flag3 = true;
				repositionTimer = null;
			}
		}
		if (!(firstTime || behaviorState != _behaviorState || flag3))
		{
			return;
		}
		switch (_behaviorState)
		{
		case BehaviorState.Shooting:
			((WorldPosition)(ref cachedMedianPosition)).SetVec2(((BehaviorComponent)this).Formation.CachedAveragePosition);
			break;
		case BehaviorState.Approaching:
			num3 = MBRandom.RandomFloat;
			if (side == 0)
			{
				Vec2 cachedAveragePosition = val.CachedAveragePosition;
				val5 = val.Direction;
				val5 = ((Vec2)(ref val5)).LeftVec();
				((WorldPosition)(ref cachedMedianPosition)).SetVec2(cachedAveragePosition + ((Vec2)(ref val5)).Normalized() * num3 * 70f);
			}
			else if (side == 1)
			{
				Vec2 cachedAveragePosition2 = val.CachedAveragePosition;
				val5 = val.Direction;
				val5 = ((Vec2)(ref val5)).RightVec();
				((WorldPosition)(ref cachedMedianPosition)).SetVec2(cachedAveragePosition2 + ((Vec2)(ref val5)).Normalized() * num3 * 70f);
			}
			break;
		case BehaviorState.PullingBack:
			cachedMedianPosition = val.CachedMedianPosition;
			num3 = MBRandom.RandomFloat;
			if (side == 0)
			{
				Vec2 val8 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2 - val3 * (num2 - ((BehaviorComponent)this).Formation.Depth * 0.5f);
				val5 = val.Direction;
				val5 = ((Vec2)(ref val5)).LeftVec();
				((WorldPosition)(ref cachedMedianPosition)).SetVec2(val8 + ((Vec2)(ref val5)).Normalized() * (num3 * 70f));
			}
			else if (side == 1)
			{
				Vec2 val9 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2 - val3 * (num2 - ((BehaviorComponent)this).Formation.Depth * 0.5f);
				val5 = val.Direction;
				val5 = ((Vec2)(ref val5)).RightVec();
				((WorldPosition)(ref cachedMedianPosition)).SetVec2(val9 + ((Vec2)(ref val5)).Normalized() * (num3 * 70f));
			}
			break;
		}
		MovementOrder currentOrder = ((BehaviorComponent)this).CurrentOrder;
		val5 = ((MovementOrder)(ref currentOrder)).GetPosition(((BehaviorComponent)this).Formation);
		if (!((Vec2)(ref val5)).IsValid || _behaviorState != BehaviorState.Shooting || flag)
		{
			((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
		}
		val5 = ((FacingOrder)(ref base.CurrentFacingOrder)).GetDirection(((BehaviorComponent)this).Formation, (Agent)null);
		if (!((Vec2)(ref val5)).IsValid || _behaviorState != BehaviorState.Shooting || flag)
		{
			Vec2 averagePosition = ((BehaviorComponent)this).Formation.QuerySystem.Team.AveragePosition;
			WorldPosition medianTargetFormationPosition = ((BehaviorComponent)this).Formation.QuerySystem.Team.MedianTargetFormationPosition;
			val5 = ((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 - ((BehaviorComponent)this).Formation.CachedAveragePosition;
			base.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(((Vec2)(ref val5)).Normalized());
		}
		firstTime = false;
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
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		_behaviorState = BehaviorState.PullingBack;
		_cantShootTimer.Reset(Mission.Current.CurrentTime, MBMath.Lerp(5f, 10f, (MBMath.ClampFloat((float)((BehaviorComponent)this).Formation.CountOfUnits, 10f, 60f) - 10f) * 0.02f, 1E-05f));
		((BehaviorComponent)this).CalculateCurrentOrder();
		((BehaviorComponent)this).Formation.SetMovementOrder(((BehaviorComponent)this).CurrentOrder);
		((BehaviorComponent)this).Formation.SetFacingOrder(base.CurrentFacingOrder);
		((BehaviorComponent)this).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
		((BehaviorComponent)this).Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
		((BehaviorComponent)this).Formation.SetFormOrder(FormOrder.FormOrderWide, true);
	}

	protected override float GetAiWeight()
	{
		FormationQuerySystem querySystem = ((BehaviorComponent)this).Formation.QuerySystem;
		return MBMath.Lerp(0.1f, 1f, MBMath.ClampFloat(querySystem.RangedUnitRatio + querySystem.RangedCavalryUnitRatio, 0f, 0.5f) * 2f, 1E-05f);
	}
}
