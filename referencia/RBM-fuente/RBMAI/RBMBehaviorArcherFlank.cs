using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

internal class RBMBehaviorArcherFlank : BehaviorComponent
{
	public BehaviorSide FlankSide = (BehaviorSide)1;

	private bool _isEnemyReachable = true;

	public RBMBehaviorArcherFlank(Formation formation)
		: base(formation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		base._behaviorSide = formation.AI.Side;
		((BehaviorComponent)this).CalculateCurrentOrder();
		((BehaviorComponent)this).BehaviorCoherence = 0.5f;
		((BehaviorComponent)this).NavmeshlessTargetPositionPenalty = 1f;
	}

	protected override float GetAiWeight()
	{
		return 1000f;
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
		((BehaviorComponent)this).Formation.SetFormOrder(FormOrder.FormOrderWide, true);
	}

	protected override void CalculateCurrentOrder()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Invalid comparison between Unknown and I4
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		WorldPosition cachedMedianPosition = ((BehaviorComponent)this).Formation.CachedMedianPosition;
		Vec2 cachedAveragePosition = ((BehaviorComponent)this).Formation.CachedAveragePosition;
		float num = 10f;
		Formation val = Utilities.FindSignificantAlly(((BehaviorComponent)this).Formation, includeInfantry: true, includeRanged: false, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
		Vec2 averagePosition = ((BehaviorComponent)this).Formation.QuerySystem.Team.AveragePosition;
		WorldPosition medianTargetFormationPosition = ((BehaviorComponent)this).Formation.QuerySystem.Team.MedianTargetFormationPosition;
		Vec2 val2 = ((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 - cachedAveragePosition;
		Vec2 val3 = ((Vec2)(ref val2)).Normalized();
		if ((int)base._behaviorSide == 2 || (int)FlankSide == 2)
		{
			if (val != null)
			{
				Vec2 currentPosition = val.CurrentPosition;
				val2 = val.Direction;
				val2 = ((Vec2)(ref val2)).RightVec();
				Vec2 val4 = currentPosition + ((Vec2)(ref val2)).Normalized() * (val.Width * 0.5f + ((BehaviorComponent)this).Formation.Width * 0.5f + num);
				((WorldPosition)(ref cachedMedianPosition)).SetVec2(val4);
				if (!Mission.Current.IsPositionInsideBoundaries(val4) || ((WorldPosition)(ref cachedMedianPosition)).GetNavMesh() == UIntPtr.Zero)
				{
					val4 = val.CurrentPosition;
					val4 -= val.Direction * 5f;
					((WorldPosition)(ref cachedMedianPosition)).SetVec2(val4);
				}
			}
			else
			{
				((WorldPosition)(ref cachedMedianPosition)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val3)).Normalized() * 150f);
			}
		}
		else if ((int)base._behaviorSide == 0 || (int)FlankSide == 0)
		{
			if (val != null)
			{
				Vec2 currentPosition2 = val.CurrentPosition;
				val2 = val.Direction;
				val2 = ((Vec2)(ref val2)).LeftVec();
				Vec2 val5 = currentPosition2 + ((Vec2)(ref val2)).Normalized() * (val.Width * 0.5f + ((BehaviorComponent)this).Formation.Width * 0.5f + num);
				((WorldPosition)(ref cachedMedianPosition)).SetVec2(val5);
				if (!Mission.Current.IsPositionInsideBoundaries(val5) || ((WorldPosition)(ref cachedMedianPosition)).GetNavMesh() == UIntPtr.Zero)
				{
					val5 = val.CurrentPosition;
					val5 -= val.Direction * 10f;
					((WorldPosition)(ref cachedMedianPosition)).SetVec2(val5);
				}
			}
			else
			{
				((WorldPosition)(ref cachedMedianPosition)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val3)).Normalized() * 150f);
			}
		}
		else if (val != null)
		{
			cachedMedianPosition = val.CachedMedianPosition;
		}
		else
		{
			((WorldPosition)(ref cachedMedianPosition)).SetVec2(((WorldPosition)(ref medianTargetFormationPosition)).AsVec2 + ((Vec2)(ref val3)).Normalized() * 150f);
		}
		((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
		val2 = ((FacingOrder)(ref base.CurrentFacingOrder)).GetDirection(((BehaviorComponent)this).Formation, (Agent)null);
		float num2 = ((Vec2)(ref val2)).AngleBetween(val3);
		if (num2 > 0.2f || num2 < -0.2f)
		{
			base.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val3);
		}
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
