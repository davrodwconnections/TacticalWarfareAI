using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

internal class RBMBehaviorForwardSkirmish : BehaviorComponent
{
	private enum SkirmishMode
	{
		Reform,
		Returning,
		Attack
	}

	private SkirmishMode _skirmishMode;

	private Timer _returnTimer = null;

	private Timer _reformTimer = null;

	private Timer _attackTimer = null;

	public BehaviorSide FlankSide = (BehaviorSide)1;

	private float mobilityModifier = 1f;

	private bool _isEnemyReachable = true;

	public RBMBehaviorForwardSkirmish(Formation formation)
		: base(formation)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_skirmishMode = SkirmishMode.Reform;
		base._behaviorSide = formation.AI.Side;
		((BehaviorComponent)this).CalculateCurrentOrder();
		((BehaviorComponent)this).BehaviorCoherence = 0.5f;
	}

	protected override float GetAiWeight()
	{
		if (!_isEnemyReachable)
		{
			return 0f;
		}
		if (((BehaviorComponent)this).Formation != null && ((BehaviorComponent)this).Formation.QuerySystem.IsCavalryFormation && Utilities.CheckIfMountedSkirmishFormation(((BehaviorComponent)this).Formation, 0.6f))
		{
			return 5f;
		}
		if (((BehaviorComponent)this).Formation != null && ((BehaviorComponent)this).Formation.QuerySystem.IsInfantryFormation)
		{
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
				return 5f;
			}
			return 0f;
		}
		return 0f;
	}

	protected override void OnBehaviorActivatedAux()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		((BehaviorComponent)this).CalculateCurrentOrder();
		((BehaviorComponent)this).Formation.SetMovementOrder(((BehaviorComponent)this).CurrentOrder);
		((BehaviorComponent)this).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
		((BehaviorComponent)this).Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
		((BehaviorComponent)this).Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
		((BehaviorComponent)this).Formation.SetFormOrder(FormOrder.FormOrderDeep, true);
	}

	protected override void CalculateCurrentOrder()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Expected O, but got Unknown
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected O, but got Unknown
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Invalid comparison between Unknown and I4
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Invalid comparison between Unknown and I4
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Invalid comparison between Unknown and I4
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Expected O, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Invalid comparison between Unknown and I4
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Invalid comparison between Unknown and I4
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Invalid comparison between Unknown and I4
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Invalid comparison between Unknown and I4
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Invalid comparison between Unknown and I4
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Invalid comparison between Unknown and I4
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0793: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		if (((BehaviorComponent)this).Formation.QuerySystem.IsInfantryFormation)
		{
			mobilityModifier = 1.25f;
		}
		else
		{
			mobilityModifier = 1f;
		}
		WorldPosition val = ((BehaviorComponent)this).Formation.CachedMedianPosition;
		_isEnemyReachable = ((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null && (!(((BehaviorComponent)this).Formation.Team.TeamAI is TeamAISiegeComponent) || !TeamAISiegeComponent.IsFormationInsideCastle(((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation, false, 0.4f));
		Vec2 cachedAveragePosition = ((BehaviorComponent)this).Formation.CachedAveragePosition;
		if (!_isEnemyReachable)
		{
			((WorldPosition)(ref val)).SetVec2(cachedAveragePosition);
		}
		else
		{
			float num = 45f / mobilityModifier;
			float num2 = 25f;
			Formation val2 = ((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation;
			Formation val3 = Utilities.FindSignificantAlly(((BehaviorComponent)this).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
			if (((BehaviorComponent)this).Formation != null && ((BehaviorComponent)this).Formation.QuerySystem.IsInfantryFormation)
			{
				val2 = Utilities.FindSignificantEnemyToPosition(((BehaviorComponent)this).Formation, val, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false, withSide: false);
			}
			Vec2 averagePosition = ((BehaviorComponent)this).Formation.QuerySystem.Team.AveragePosition;
			WorldPosition medianTargetFormationPosition = ((BehaviorComponent)this).Formation.QuerySystem.Team.MedianTargetFormationPosition;
			Vec2 val4 = ((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 - averagePosition;
			Vec2 val5 = ((Vec2)(ref val4)).Normalized();
			switch (_skirmishMode)
			{
			case SkirmishMode.Reform:
				_returnTimer = null;
				if (val2 != null)
				{
					if (((Vec2)(ref cachedAveragePosition)).Distance(val2.CachedAveragePosition) > num && _reformTimer == null)
					{
						_reformTimer = new Timer(Mission.Current.CurrentTime, 4f / mobilityModifier, true);
					}
					if (_reformTimer != null && _reformTimer.Check(Mission.Current.CurrentTime))
					{
						_skirmishMode = SkirmishMode.Attack;
					}
					if ((int)base._behaviorSide == 2 || (int)FlankSide == 2)
					{
						if (val3 != null)
						{
							Vec2 currentPosition = val3.CurrentPosition;
							val4 = ((Vec2)(ref val5)).RightVec();
							Vec2 vec2 = currentPosition + ((Vec2)(ref val4)).Normalized() * (val3.Width + ((BehaviorComponent)this).Formation.Width + num2);
							((WorldPosition)(ref val)).SetVec2(vec2);
						}
						else
						{
							((WorldPosition)(ref val)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val5)).Normalized() * 150f);
						}
					}
					else if ((int)base._behaviorSide == 0 || (int)FlankSide == 0)
					{
						if (val3 != null)
						{
							Vec2 currentPosition2 = val3.CurrentPosition;
							val4 = ((Vec2)(ref val5)).LeftVec();
							Vec2 vec3 = currentPosition2 + ((Vec2)(ref val4)).Normalized() * (val3.Width + ((BehaviorComponent)this).Formation.Width + num2);
							((WorldPosition)(ref val)).SetVec2(vec3);
						}
						else
						{
							((WorldPosition)(ref val)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val5)).Normalized() * 150f);
						}
					}
					else if (val3 != null)
					{
						val = val3.CachedMedianPosition;
					}
					else
					{
						((WorldPosition)(ref val)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val5)).Normalized() * 150f);
					}
				}
				else
				{
					val = WorldPosition.Invalid;
				}
				break;
			case SkirmishMode.Returning:
				_attackTimer = null;
				if (_returnTimer == null)
				{
					_returnTimer = new Timer(Mission.Current.CurrentTime, 10f / mobilityModifier, true);
				}
				if (_returnTimer != null && _returnTimer.Check(Mission.Current.CurrentTime))
				{
					_skirmishMode = SkirmishMode.Reform;
				}
				if ((int)base._behaviorSide == 2 || (int)FlankSide == 2)
				{
					if (val3 != null)
					{
						Vec2 currentPosition3 = val3.CurrentPosition;
						val4 = ((Vec2)(ref val5)).RightVec();
						Vec2 vec4 = currentPosition3 + ((Vec2)(ref val4)).Normalized() * (val3.Width + ((BehaviorComponent)this).Formation.Width + num2);
						((WorldPosition)(ref val)).SetVec2(vec4);
					}
					else
					{
						((WorldPosition)(ref val)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val5)).Normalized() * 150f);
					}
				}
				else if ((int)base._behaviorSide == 0 || (int)FlankSide == 0)
				{
					if (val3 != null)
					{
						Vec2 currentPosition4 = val3.CurrentPosition;
						val4 = ((Vec2)(ref val5)).LeftVec();
						Vec2 vec5 = currentPosition4 + ((Vec2)(ref val4)).Normalized() * (val3.Width + ((BehaviorComponent)this).Formation.Width + num2);
						((WorldPosition)(ref val)).SetVec2(vec5);
					}
					else
					{
						((WorldPosition)(ref val)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val5)).Normalized() * 150f);
					}
				}
				else if (val3 != null)
				{
					val = val3.CachedMedianPosition;
				}
				else
				{
					((WorldPosition)(ref val)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val5)).Normalized() * 150f);
				}
				break;
			case SkirmishMode.Attack:
				if (val2 != null)
				{
					_reformTimer = null;
					if ((((Vec2)(ref cachedAveragePosition)).Distance(val2.CachedAveragePosition) < num || ((BehaviorComponent)this).Formation.QuerySystem.MakingRangedAttackRatio > 0.1f) && _attackTimer == null)
					{
						_attackTimer = new Timer(Mission.Current.CurrentTime, 3f * mobilityModifier, true);
					}
					if (_attackTimer != null && _attackTimer.Check(Mission.Current.CurrentTime))
					{
						_skirmishMode = SkirmishMode.Returning;
					}
					if ((int)base._behaviorSide == 2 || (int)FlankSide == 2)
					{
						val = medianTargetFormationPosition;
						Vec2 val6 = ((WorldPosition)(ref val)).AsVec2 - val5 * (num - (10f + ((BehaviorComponent)this).Formation.Depth * 0.5f));
						Vec2 val7 = val6;
						val4 = val2.Direction;
						val4 = ((Vec2)(ref val4)).LeftVec();
						val6 = val7 + ((Vec2)(ref val4)).Normalized() * (val2.Width / 2f) * mobilityModifier;
						((WorldPosition)(ref val)).SetVec2(val6);
					}
					else if ((int)base._behaviorSide == 0 || (int)FlankSide == 0)
					{
						val = medianTargetFormationPosition;
						Vec2 val8 = ((WorldPosition)(ref val)).AsVec2 - val5 * (num - (10f + ((BehaviorComponent)this).Formation.Depth * 0.5f));
						Vec2 val9 = val8;
						val4 = val2.Direction;
						val4 = ((Vec2)(ref val4)).RightVec();
						val8 = val9 + ((Vec2)(ref val4)).Normalized() * (val2.Width / 2f) * mobilityModifier;
						((WorldPosition)(ref val)).SetVec2(val8);
					}
					else
					{
						val = medianTargetFormationPosition;
						Vec2 vec = ((WorldPosition)(ref val)).AsVec2 - val5 * (num - (10f + ((BehaviorComponent)this).Formation.Depth * 0.5f));
						((WorldPosition)(ref val)).SetVec2(vec);
					}
				}
				else
				{
					val = WorldPosition.Invalid;
				}
				break;
			}
		}
		((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderMove(val);
	}

	public override void TickOccasionally()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((BehaviorComponent)this).CalculateCurrentOrder();
		((BehaviorComponent)this).Formation.SetMovementOrder(((BehaviorComponent)this).CurrentOrder);
	}

	public override TextObject GetBehaviorString()
	{
		string name = ((object)this).GetType().Name;
		return GameTexts.FindText("str_formation_ai_sergeant_instruction_behavior_text", name);
	}
}
