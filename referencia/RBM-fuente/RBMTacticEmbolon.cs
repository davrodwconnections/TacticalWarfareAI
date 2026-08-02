using System;
using System.Collections.Generic;
using System.Linq;
using RBMAI;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

public class RBMTacticEmbolon : TacticComponent
{
	private Formation _cavalry;

	private bool _hasBattleBeenJoined;

	public RBMTacticEmbolon(Team team)
		: base(team)
	{
	}

	protected override void ManageFormationCounts()
	{
		((TacticComponent)this).ManageFormationCounts(1, 1, 1, 1);
		base._mainInfantry = TacticComponent.ChooseAndSortByPriority(((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0), (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsInfantryFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower)).FirstOrDefault();
		if (base._mainInfantry != null)
		{
			base._mainInfantry.AI.IsMainFormation = true;
		}
		base._archers = TacticComponent.ChooseAndSortByPriority(((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0), (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsRangedFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower)).FirstOrDefault();
		_cavalry = TacticComponent.ChooseAndSortByPriority(((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0), (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsCavalryFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower)).FirstOrDefault();
		base._rangedCavalry = TacticComponent.ChooseAndSortByPriority(((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0), (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsRangedCavalryFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower)).FirstOrDefault();
	}

	private void Advance()
	{
		if (((TacticComponent)this).Team.IsPlayerTeam && !((TacticComponent)this).Team.IsPlayerGeneral && ((TacticComponent)this).Team.IsPlayerSergeant)
		{
			((TacticComponent)this).SoundTacticalHorn(TacticComponent.MoveHornSoundIndex);
		}
		if (base._mainInfantry != null)
		{
			base._mainInfantry.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(base._mainInfantry);
			base._mainInfantry.AI.SetBehaviorWeight<BehaviorAdvance>(1f);
		}
		if (base._archers != null)
		{
			base._archers.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(base._archers);
			base._archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(1f);
		}
		if (_cavalry != null)
		{
			_cavalry.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(_cavalry);
			_cavalry.AI.SetBehaviorWeight<RBMBehaviorEmbolon>(1.5f);
		}
		if (base._rangedCavalry != null)
		{
			base._rangedCavalry.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(base._rangedCavalry);
			base._rangedCavalry.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(1f);
			base._rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
		}
	}

	private void Attack()
	{
		if (((TacticComponent)this).Team.IsPlayerTeam && !((TacticComponent)this).Team.IsPlayerGeneral && ((TacticComponent)this).Team.IsPlayerSergeant)
		{
			((TacticComponent)this).SoundTacticalHorn(TacticComponent.AttackHornSoundIndex);
		}
		Utilities.FixCharge(ref base._mainInfantry);
		if (base._archers != null)
		{
			base._archers.AI.ResetBehaviorWeights();
			base._archers.AI.SetBehaviorWeight<RBMBehaviorArcherSkirmish>(1f);
			base._archers.AI.SetBehaviorWeight<BehaviorSkirmishLine>(0f);
			base._archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(0f);
		}
		if (_cavalry != null)
		{
			_cavalry.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(_cavalry);
		}
		if (base._rangedCavalry != null)
		{
			base._rangedCavalry.AI.ResetBehaviorWeights();
			base._rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
		}
	}

	private bool HasBattleBeenJoined()
	{
		return Utilities.HasBattleBeenJoined(base._mainInfantry, _hasBattleBeenJoined, 95f);
	}

	protected override bool CheckAndSetAvailableFormationsChanged()
	{
		int num = ((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).Count((Formation f) => f.IsAIControlled);
		bool flag = num != base._AIControlledFormationCount;
		if (flag)
		{
			base._AIControlledFormationCount = num;
			base.IsTacticReapplyNeeded = true;
		}
		if (!flag)
		{
			if ((base._mainInfantry == null || (base._mainInfantry.CountOfUnits != 0 && base._mainInfantry.QuerySystem.IsInfantryFormation)) && (base._archers == null || (base._archers.CountOfUnits != 0 && base._archers.QuerySystem.IsRangedFormation)) && (_cavalry == null || (_cavalry.CountOfUnits != 0 && _cavalry.QuerySystem.IsCavalryFormation)))
			{
				if (base._rangedCavalry != null)
				{
					if (base._rangedCavalry.CountOfUnits != 0)
					{
						return !base._rangedCavalry.QuerySystem.IsRangedCavalryFormation;
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return true;
	}

	public override void TickOccasionally()
	{
		if (!((TacticComponent)this).AreFormationsCreated)
		{
			return;
		}
		if (((TacticComponent)this).CheckAndSetAvailableFormationsChanged())
		{
			((TacticComponent)this).ManageFormationCounts();
			if (_hasBattleBeenJoined)
			{
				Attack();
			}
			else
			{
				Advance();
			}
			base.IsTacticReapplyNeeded = false;
		}
		bool flag = HasBattleBeenJoined();
		if (flag != _hasBattleBeenJoined || base.IsTacticReapplyNeeded)
		{
			_hasBattleBeenJoined = flag;
			if (_hasBattleBeenJoined)
			{
				Attack();
			}
			else
			{
				Advance();
			}
			base.IsTacticReapplyNeeded = false;
		}
		((TacticComponent)this).TickOccasionally();
	}

	protected override float GetTacticWeight()
	{
		float heavyCavCount = 0f;
		float cavCount = 0f;
		if (((TacticComponent)this).Team != null)
		{
			foreach (Formation item in (List<Formation>)(object)((TacticComponent)this).Team.FormationsIncludingEmpty)
			{
				if (item.CountOfUnits <= 0 || !item.QuerySystem.IsCavalryFormation)
				{
					continue;
				}
				item.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
				{
					//IL_0043: Unknown result type (might be due to invalid IL or missing references)
					//IL_0048: Unknown result type (might be due to invalid IL or missing references)
					//IL_0059: Unknown result type (might be due to invalid IL or missing references)
					//IL_0060: Invalid comparison between Unknown and I4
					if (agent.HasMount)
					{
						BasicCharacterObject character = agent.Character;
						if (character != null && character.Level >= 21 && agent.MountAgent != null)
						{
							EquipmentElement val = agent.SpawnEquipment[(EquipmentIndex)11];
							if (((EquipmentElement)(ref val)).Item != null && (int)((EquipmentElement)(ref val)).Item.ItemType == 25 && (float)((EquipmentElement)(ref val)).GetModifiedArmArmor() > 40f)
							{
								heavyCavCount++;
							}
						}
						cavCount++;
					}
				});
			}
		}
		if (cavCount > 0f && ((TacticComponent)this).Team.QuerySystem.CavalryRatio > 0.2f && heavyCavCount / cavCount >= 0.6f)
		{
			return 5f;
		}
		return 0.01f;
	}
}
