using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

internal class RBMBehaviorEmbolon : BehaviorComponent
{
	private Formation _mainFormation;

	public BehaviorSide FlankSide = (BehaviorSide)1;

	public RBMBehaviorEmbolon(Formation formation)
		: base(formation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		base._behaviorSide = formation.AI.Side;
		_mainFormation = LinQuick.FirstOrDefaultQ<Formation>((List<Formation>)(object)formation.Team.FormationsIncludingEmpty, (Func<Formation, bool>)((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation));
		((BehaviorComponent)this).CalculateCurrentOrder();
	}

	protected override void CalculateCurrentOrder()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		Vec2 direction;
		WorldPosition cachedMedianPosition;
		if (_mainFormation != null)
		{
			direction = _mainFormation.Direction;
			WorldPosition val = ((BehaviorComponent)this).Formation.QuerySystem.Team.MedianTargetFormationPosition;
			Vec2 asVec = ((WorldPosition)(ref val)).AsVec2;
			val = _mainFormation.CachedMedianPosition;
			Vec2 val2 = asVec - ((WorldPosition)(ref val)).AsVec2;
			Vec2 val3 = ((Vec2)(ref val2)).Normalized();
			cachedMedianPosition = _mainFormation.CachedMedianPosition;
			((WorldPosition)(ref cachedMedianPosition)).SetVec2(_mainFormation.CurrentPosition + val3 * ((_mainFormation.Depth + ((BehaviorComponent)this).Formation.Depth) * 0.5f + 20f));
		}
		else
		{
			direction = ((BehaviorComponent)this).Formation.Direction;
			cachedMedianPosition = ((BehaviorComponent)this).Formation.CachedMedianPosition;
			((WorldPosition)(ref cachedMedianPosition)).SetVec2(((BehaviorComponent)this).Formation.CachedAveragePosition);
		}
		((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
		base.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(direction);
	}

	public override void OnValidBehaviorSideChanged()
	{
		((BehaviorComponent)this).OnValidBehaviorSideChanged();
		_mainFormation = LinQuick.FirstOrDefaultQ<Formation>((List<Formation>)(object)((BehaviorComponent)this).Formation.Team.FormationsIncludingEmpty, (Func<Formation, bool>)((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation));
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
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		((BehaviorComponent)this).CalculateCurrentOrder();
		((BehaviorComponent)this).Formation.SetMovementOrder(((BehaviorComponent)this).CurrentOrder);
		((BehaviorComponent)this).Formation.SetFacingOrder(base.CurrentFacingOrder);
		((BehaviorComponent)this).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderSkein);
		((BehaviorComponent)this).Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
		((BehaviorComponent)this).Formation.SetFormOrder(FormOrder.FormOrderDeep, true);
	}

	public override TextObject GetBehaviorString()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		TextObject behaviorString = ((BehaviorComponent)this).GetBehaviorString();
		TextObject val = GameTexts.FindText("str_formation_ai_side_strings", ((object)((BehaviorComponent)this).Formation.AI.Side/*cast due to constrained. prefix*/).ToString());
		behaviorString.SetTextVariable("SIDE_STRING", val);
		if (_mainFormation != null)
		{
			behaviorString.SetTextVariable("AI_SIDE", GameTexts.FindText("str_formation_ai_side_strings", ((object)_mainFormation.AI.Side/*cast due to constrained. prefix*/).ToString()));
			behaviorString.SetTextVariable("CLASS", GameTexts.FindText("str_formation_class_string", FormationClassExtensions.GetName(_mainFormation.RepresentativeClass)));
		}
		return behaviorString;
	}

	protected override float GetAiWeight()
	{
		if (_mainFormation == null || !_mainFormation.AI.IsMainFormation)
		{
			_mainFormation = LinQuick.FirstOrDefaultQ<Formation>((List<Formation>)(object)((BehaviorComponent)this).Formation.Team.FormationsIncludingEmpty, (Func<Formation, bool>)((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation));
		}
		if (_mainFormation == null || ((BehaviorComponent)this).Formation.AI.IsMainFormation)
		{
			return 0f;
		}
		return 1.2f;
	}
}
