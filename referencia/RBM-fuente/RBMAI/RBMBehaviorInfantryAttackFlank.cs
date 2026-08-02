using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

internal class RBMBehaviorInfantryAttackFlank : BehaviorComponent
{
	private enum FlankMode
	{
		Flank,
		Feint,
		Attack
	}

	private FlankMode flankMode;

	public BehaviorSide FlankSide = (BehaviorSide)1;

	private float mobilityModifier = 1.25f;

	private bool _isEnemyReachable = true;

	public RBMBehaviorInfantryAttackFlank(Formation formation)
		: base(formation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		flankMode = FlankMode.Flank;
		base._behaviorSide = formation.AI.Side;
		((BehaviorComponent)this).CalculateCurrentOrder();
		((BehaviorComponent)this).BehaviorCoherence = 0.5f;
	}

	protected override float GetAiWeight()
	{
		return 2f;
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
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Invalid comparison between Unknown and I4
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Invalid comparison between Unknown and I4
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Invalid comparison between Unknown and I4
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		WorldPosition cachedMedianPosition = ((BehaviorComponent)this).Formation.CachedMedianPosition;
		_isEnemyReachable = ((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null && (!(((BehaviorComponent)this).Formation.Team.TeamAI is TeamAISiegeComponent) || !TeamAISiegeComponent.IsFormationInsideCastle(((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation, false, 0.4f));
		Vec2 cachedAveragePosition = ((BehaviorComponent)this).Formation.CachedAveragePosition;
		if (!_isEnemyReachable)
		{
			((WorldPosition)(ref cachedMedianPosition)).SetVec2(cachedAveragePosition);
		}
		else
		{
			float num = 45f;
			float num2 = 30f;
			Formation val = ((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation;
			Formation val2 = Utilities.FindSignificantAlly(((BehaviorComponent)this).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
			if (((BehaviorComponent)this).Formation != null && ((BehaviorComponent)this).Formation.QuerySystem.IsInfantryFormation)
			{
				val = Utilities.FindSignificantEnemyToPosition(((BehaviorComponent)this).Formation, cachedMedianPosition, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false, withSide: false);
			}
			if (val == null)
			{
				((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderStop;
				return;
			}
			Vec2 averagePosition = ((BehaviorComponent)this).Formation.QuerySystem.Team.AveragePosition;
			WorldPosition medianTargetFormationPosition = ((BehaviorComponent)this).Formation.QuerySystem.Team.MedianTargetFormationPosition;
			Vec2 val3 = ((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 - averagePosition;
			Vec2 val4 = ((Vec2)(ref val3)).Normalized();
			switch (flankMode)
			{
			case FlankMode.Flank:
				if (((Vec2)(ref cachedAveragePosition)).Distance(val.CachedAveragePosition) < num)
				{
					flankMode = FlankMode.Attack;
				}
				if ((int)base._behaviorSide == 2 || (int)FlankSide == 2)
				{
					if (val != null)
					{
						Vec2 currentPosition = val.CurrentPosition;
						val3 = ((Vec2)(ref val4)).RightVec();
						Vec2 vec = currentPosition + ((Vec2)(ref val3)).Normalized() * (val.Width * 0.5f + num);
						((WorldPosition)(ref cachedMedianPosition)).SetVec2(vec);
					}
					else
					{
						((WorldPosition)(ref cachedMedianPosition)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val4)).Normalized() * 140f);
					}
				}
				else if ((int)base._behaviorSide == 0 || (int)FlankSide == 0)
				{
					if (val != null)
					{
						Vec2 currentPosition2 = val.CurrentPosition;
						val3 = ((Vec2)(ref val4)).LeftVec();
						Vec2 vec2 = currentPosition2 + ((Vec2)(ref val3)).Normalized() * (val.Width * 0.5f + num);
						((WorldPosition)(ref cachedMedianPosition)).SetVec2(vec2);
					}
					else
					{
						((WorldPosition)(ref cachedMedianPosition)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val4)).Normalized() * 140f);
					}
				}
				else if (val != null)
				{
					cachedMedianPosition = val.CachedMedianPosition;
				}
				else
				{
					((WorldPosition)(ref cachedMedianPosition)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val4)).Normalized() * 140f);
				}
				break;
			case FlankMode.Attack:
				if (val != null)
				{
					((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderChargeToTarget(val);
					return;
				}
				break;
			}
			base.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val4);
		}
		((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
	}

	public override void TickOccasionally()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		((BehaviorComponent)this).CalculateCurrentOrder();
		((BehaviorComponent)this).Formation.SetMovementOrder(((BehaviorComponent)this).CurrentOrder);
		((BehaviorComponent)this).Formation.SetFacingOrder(base.CurrentFacingOrder);
	}

	public override TextObject GetBehaviorString()
	{
		string name = ((object)this).GetType().Name;
		return GameTexts.FindText("str_formation_ai_sergeant_instruction_behavior_text", name);
	}
}
