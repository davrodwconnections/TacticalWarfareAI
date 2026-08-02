using System.Reflection;
using RBMAI;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

public class RBMBehaviorCavalryCharge : BehaviorComponent
{
	private enum ChargeState
	{
		Undetermined,
		Charging,
		ChargingPast,
		Reforming
	}

	private ChargeState _chargeState;

	private FormationQuerySystem _lastTarget;

	private Vec2 _initialChargeDirection;

	private float _desiredChargeStopDistance;

	private WorldPosition _lastReformDestination;

	private Timer _chargingPastTimer;

	private Timer _reformTimer;

	private Timer _chargeTimer;

	public bool ChargeArchers = true;

	public bool ChargeInfantry = true;

	public bool ChargeCavalry = false;

	public bool ChargeHorseArchers = false;

	public bool newTarget = false;

	public override float NavmeshlessTargetPositionPenalty => 1f;

	public RBMBehaviorCavalryCharge(Formation formation)
		: base(formation)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		_lastTarget = null;
		((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderCharge;
		base.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
		_chargeState = ChargeState.Charging;
		((BehaviorComponent)this).BehaviorCoherence = 0.5f;
		_desiredChargeStopDistance = 110f;
	}

	public override void TickOccasionally()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		((BehaviorComponent)this).TickOccasionally();
		if ((object)((BehaviorComponent)this).Formation.AI.ActiveBehavior == this)
		{
			((BehaviorComponent)this).CalculateCurrentOrder();
			((BehaviorComponent)this).Formation.SetMovementOrder(((BehaviorComponent)this).CurrentOrder);
			((BehaviorComponent)this).Formation.SetFacingOrder(base.CurrentFacingOrder);
		}
	}

	private ChargeState CheckAndChangeState()
	{
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected O, but got Unknown
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		FieldInfo field = typeof(TeamAIComponent).GetField("_currentTactic", BindingFlags.Instance | BindingFlags.NonPublic);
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
		object obj2 = ((obj != null) ? field.GetValue(((BehaviorComponent)this).Formation.Team.TeamAI) : null);
		if (obj2 != null && obj2.ToString().Contains("Embolon"))
		{
			_desiredChargeStopDistance = 50f;
			((BehaviorComponent)this).BehaviorCoherence = 0.85f;
		}
		else
		{
			_desiredChargeStopDistance = 110f;
			((BehaviorComponent)this).BehaviorCoherence = 0.5f;
		}
		ChargeState result = _chargeState;
		if (((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation == null)
		{
			result = ChargeState.Undetermined;
		}
		else
		{
			Vec2 val;
			WorldPosition cachedMedianPosition;
			switch (_chargeState)
			{
			case ChargeState.Undetermined:
				if (((BehaviorComponent)this).Formation.QuerySystem.IsCavalryFormation || ((BehaviorComponent)this).Formation.QuerySystem.IsRangedCavalryFormation)
				{
					val = ((BehaviorComponent)this).Formation.CachedAveragePosition;
					cachedMedianPosition = ((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition;
					if (!(((Vec2)(ref val)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2) / ((BehaviorComponent)this).Formation.QuerySystem.MovementSpeedMaximum <= 5f))
					{
						break;
					}
				}
				result = ChargeState.Charging;
				break;
			case ChargeState.Charging:
				if (_lastTarget == null || _lastTarget.Formation.CountOfUnits == 0)
				{
					Formation val2 = null;
					if (ChargeInfantry)
					{
						val2 = Utilities.FindSignificantEnemy(((BehaviorComponent)this).Formation, includeInfantry: true, includeRanged: false, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
					}
					if (val2 == null && ChargeArchers)
					{
						val2 = Utilities.FindSignificantEnemy(((BehaviorComponent)this).Formation, includeInfantry: false, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
					}
					if (val2 == null && ChargeHorseArchers)
					{
						val2 = Utilities.FindSignificantEnemy(((BehaviorComponent)this).Formation, includeInfantry: false, includeRanged: false, includeCavalry: false, includeMountedSkirmishers: true, includeHorseArchers: false);
					}
					if (val2 == null && ChargeCavalry)
					{
						val2 = Utilities.FindSignificantEnemy(((BehaviorComponent)this).Formation, includeInfantry: false, includeRanged: false, includeCavalry: true, includeMountedSkirmishers: false, includeHorseArchers: false);
					}
					if (val2 != null)
					{
						_lastTarget = val2.QuerySystem;
					}
					else
					{
						_lastTarget = ((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation;
					}
					newTarget = true;
					cachedMedianPosition = _lastTarget.Formation.CachedMedianPosition;
					_initialChargeDirection = ((WorldPosition)(ref cachedMedianPosition)).AsVec2 - ((BehaviorComponent)this).Formation.CachedAveragePosition;
				}
				else
				{
					ref Vec2 initialChargeDirection = ref _initialChargeDirection;
					cachedMedianPosition = _lastTarget.Formation.CachedMedianPosition;
					if (((Vec2)(ref initialChargeDirection)).DotProduct(((WorldPosition)(ref cachedMedianPosition)).AsVec2 - ((BehaviorComponent)this).Formation.CachedAveragePosition) <= 0f && _chargeTimer == null)
					{
						_chargeTimer = new Timer(Mission.Current.CurrentTime, 3f, true);
					}
				}
				if (((BehaviorComponent)this).Formation.CachedFormationIntegrityData.DeviationOfPositionsExcludeFarAgents < 5f)
				{
					cachedMedianPosition = _lastTarget.Formation.CachedMedianPosition;
					val = ((WorldPosition)(ref cachedMedianPosition)).AsVec2 - ((BehaviorComponent)this).Formation.CachedAveragePosition;
					Vec2 val3 = ((Vec2)(ref val)).Normalized();
					WorldPosition cachedMedianPosition2 = _lastTarget.Formation.CachedMedianPosition;
					cachedMedianPosition = _lastTarget.Formation.CachedMedianPosition;
					((WorldPosition)(ref cachedMedianPosition2)).SetVec2(((WorldPosition)(ref cachedMedianPosition)).AsVec2 + val3 * (_desiredChargeStopDistance + _lastTarget.Formation.Depth));
					_lastReformDestination = cachedMedianPosition2;
					result = ChargeState.ChargingPast;
					_chargeTimer = null;
				}
				if (_chargeTimer != null && _chargeTimer.Check(Mission.Current.CurrentTime))
				{
					result = ChargeState.ChargingPast;
					_chargeTimer = null;
				}
				break;
			case ChargeState.ChargingPast:
			{
				val = ((BehaviorComponent)this).Formation.CachedAveragePosition;
				cachedMedianPosition = _lastTarget.Formation.CachedMedianPosition;
				float num2 = ((Vec2)(ref val)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
				if (num2 >= _desiredChargeStopDistance + _lastTarget.Formation.Depth)
				{
					_lastReformDestination = ((BehaviorComponent)this).Formation.CachedMedianPosition;
					result = ChargeState.Reforming;
				}
				else if (_chargingPastTimer.Check(Mission.Current.CurrentTime))
				{
					Vec2 cachedAveragePosition = ((BehaviorComponent)this).Formation.CachedAveragePosition;
					cachedMedianPosition = _lastTarget.Formation.CachedMedianPosition;
					val = cachedAveragePosition - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					Vec2 val4 = ((Vec2)(ref val)).Normalized();
					WorldPosition cachedMedianPosition3 = _lastTarget.Formation.CachedMedianPosition;
					cachedMedianPosition = _lastTarget.Formation.CachedMedianPosition;
					((WorldPosition)(ref cachedMedianPosition3)).SetVec2(((WorldPosition)(ref cachedMedianPosition)).AsVec2 + val4 * (_desiredChargeStopDistance + _lastTarget.Formation.Depth));
					_lastReformDestination = cachedMedianPosition3;
					result = ChargeState.Reforming;
				}
				break;
			}
			case ChargeState.Reforming:
			{
				val = ((BehaviorComponent)this).Formation.CachedAveragePosition;
				cachedMedianPosition = _lastTarget.Formation.CachedMedianPosition;
				float num = ((Vec2)(ref val)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
				bool flag = num >= 30f;
				if (_reformTimer.Check(Mission.Current.CurrentTime) || (((BehaviorComponent)this).Formation.CachedFormationIntegrityData.DeviationOfPositionsExcludeFarAgents < 12f && flag) || ((BehaviorComponent)this).Formation.QuerySystem.UnderRangedAttackRatio > 0.2f)
				{
					result = ChargeState.Charging;
				}
				break;
			}
			}
		}
		return result;
	}

	public void CheckForNewChargeTarget()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Formation val = Utilities.FindSignificantEnemy(((BehaviorComponent)this).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
		if (val != null)
		{
			_lastTarget = val.QuerySystem;
		}
		else
		{
			_lastTarget = ((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation;
		}
		newTarget = true;
		WorldPosition cachedMedianPosition = _lastTarget.Formation.CachedMedianPosition;
		_initialChargeDirection = ((WorldPosition)(ref cachedMedianPosition)).AsVec2 - ((BehaviorComponent)this).Formation.CachedAveragePosition;
	}

	protected override void CalculateCurrentOrder()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected O, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if (((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation == null)
		{
			((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderCharge;
			return;
		}
		ChargeState chargeState = CheckAndChangeState();
		bool flag = false;
		if (_lastTarget != null && (_lastTarget.IsCavalryFormation || _lastTarget.IsRangedCavalryFormation))
		{
			flag = true;
		}
		if (chargeState == _chargeState && !newTarget && (!flag || chargeState != ChargeState.Charging))
		{
			return;
		}
		_chargeState = chargeState;
		switch (_chargeState)
		{
		case ChargeState.Undetermined:
			((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderCharge;
			base.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
			break;
		case ChargeState.Charging:
		{
			CheckForNewChargeTarget();
			if (_lastTarget != null && _lastTarget.Formation != null)
			{
				((BehaviorComponent)this).Formation.SetFormOrder(FormOrder.FormOrderCustom(_lastTarget.Formation.Width), true);
			}
			WorldPosition cachedMedianPosition = _lastTarget.Formation.CachedMedianPosition;
			Vec2 val = ((WorldPosition)(ref cachedMedianPosition)).AsVec2 - ((BehaviorComponent)this).Formation.CachedAveragePosition;
			Vec2 val2 = ((Vec2)(ref val)).Normalized();
			WorldPosition cachedMedianPosition2 = _lastTarget.Formation.CachedMedianPosition;
			Vec2 vec = ((WorldPosition)(ref cachedMedianPosition2)).AsVec2 + val2 * (_desiredChargeStopDistance + _lastTarget.Formation.Depth);
			((WorldPosition)(ref cachedMedianPosition2)).SetVec2(vec);
			_lastReformDestination = cachedMedianPosition2;
			((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderChargeToTarget(_lastTarget.Formation);
			base.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(val2);
			break;
		}
		case ChargeState.ChargingPast:
			_chargingPastTimer = new Timer(Mission.Current.CurrentTime, 19f, true);
			((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderMove(_lastReformDestination);
			base.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
			break;
		case ChargeState.Reforming:
			_reformTimer = new Timer(Mission.Current.CurrentTime, 10f, true);
			((BehaviorComponent)this).CurrentOrder = MovementOrder.MovementOrderMove(_lastReformDestination);
			base.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
			break;
		}
		newTarget = false;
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
		((BehaviorComponent)this).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
		((BehaviorComponent)this).Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
		((BehaviorComponent)this).Formation.SetFormOrder(FormOrder.FormOrderWide, true);
	}

	public override TextObject GetBehaviorString()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		TextObject behaviorString = ((BehaviorComponent)this).GetBehaviorString();
		if (((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null)
		{
			behaviorString.SetTextVariable("AI_SIDE", GameTexts.FindText("str_formation_ai_side_strings", ((object)((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.AI.Side/*cast due to constrained. prefix*/).ToString()));
			behaviorString.SetTextVariable("CLASS", GameTexts.FindText("str_formation_class_string", FormationClassExtensions.GetName(((BehaviorComponent)this).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.RepresentativeClass)));
		}
		return behaviorString;
	}

	protected override float GetAiWeight()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		FormationQuerySystem querySystem = ((BehaviorComponent)this).Formation.QuerySystem;
		if (querySystem.ClosestSignificantlyLargeEnemyFormation == null)
		{
			return 0f;
		}
		Vec2 val = querySystem.Formation.CachedAveragePosition;
		WorldPosition cachedMedianPosition = querySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition;
		float num = ((Vec2)(ref val)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2) / querySystem.MovementSpeedMaximum;
		float num3;
		if (!querySystem.IsCavalryFormation && !querySystem.IsRangedCavalryFormation)
		{
			float num2 = MBMath.ClampFloat(num, 4f, 10f);
			num3 = MBMath.Lerp(0.8f, 1f, 1f - (num2 - 4f) / 6f, 1E-05f);
		}
		else if (num <= 4f)
		{
			float num4 = MBMath.ClampFloat(num, 0f, 4f);
			num3 = MBMath.Lerp(0.8f, 1.2f, num4 / 4f, 1E-05f);
		}
		else
		{
			float num5 = MBMath.ClampFloat(num, 4f, 10f);
			num3 = MBMath.Lerp(0.8f, 1.2f, 1f - (num5 - 4f) / 6f, 1E-05f);
		}
		WorldPosition cachedMedianPosition2 = querySystem.Formation.CachedMedianPosition;
		((WorldPosition)(ref cachedMedianPosition2)).SetVec2(querySystem.Formation.CachedAveragePosition);
		float navMeshZ = ((WorldPosition)(ref cachedMedianPosition2)).GetNavMeshZ();
		cachedMedianPosition = querySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition;
		float num6 = navMeshZ - ((WorldPosition)(ref cachedMedianPosition)).GetNavMeshZ();
		float num7 = 1f;
		if (num <= 4f)
		{
			Vec2 cachedAveragePosition = querySystem.Formation.CachedAveragePosition;
			cachedMedianPosition = querySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition;
			val = cachedAveragePosition - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
			float num8 = num6 / ((Vec2)(ref val)).Length;
			num7 = MBMath.Lerp(0.9f, 1.1f, (MBMath.ClampFloat(num8, -0.58f, 0.58f) + 0.58f) / 1.16f, 1E-05f);
		}
		float num9 = 1f;
		if (num <= 4f && num >= 1.5f)
		{
			num9 = 1.2f;
		}
		float num10 = 1f;
		if (num <= 4f && querySystem.ClosestSignificantlyLargeEnemyFormation.ClosestSignificantlyLargeEnemyFormation != querySystem)
		{
			num10 = 1.2f;
		}
		float num11 = querySystem.GetClassWeightedFactor(1f, 1f, 1.5f, 1.5f) * querySystem.ClosestSignificantlyLargeEnemyFormation.GetClassWeightedFactor(1f, 1f, 0.5f, 0.5f);
		return num3 * num7 * num9 * num10 * num11 * 2f;
	}
}
