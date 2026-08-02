using System;
using System.Collections.Generic;
using System.Linq;
using RBMAI;
using TaleWorlds.MountAndBlade;

public class RBMTacticAttackSplitArchers(Team team) : TacticComponent(team)
{
	private Formation leftArchers;

	private Formation rightArchers;

	private bool _hasBattleBeenJoined;

	private int waitCountMainFormation = 0;

	private int waitCountMainFormationMax = 30;

	protected void AssignTacticFormations()
	{
		((TacticComponent)this).ManageFormationCounts(1, 2, 2, 1);
		base._mainInfantry = TacticComponent.ChooseAndSortByPriority(((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0), (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsInfantryFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower)).FirstOrDefault();
		if (base._mainInfantry != null)
		{
			base._mainInfantry.AI.IsMainFormation = true;
			base._mainInfantry.AI.Side = (BehaviorSide)1;
		}
		List<Formation> list = TacticComponent.ChooseAndSortByPriority(((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0), (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsCavalryFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower));
		if (list.Count > 0)
		{
			base._leftCavalry = list[0];
			base._leftCavalry.AI.Side = (BehaviorSide)0;
			if (list.Count > 1)
			{
				base._rightCavalry = list[1];
				base._rightCavalry.AI.Side = (BehaviorSide)2;
			}
			else
			{
				base._rightCavalry = null;
			}
		}
		else
		{
			base._leftCavalry = null;
			base._rightCavalry = null;
		}
		base._rangedCavalry = TacticComponent.ChooseAndSortByPriority(((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0), (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsRangedCavalryFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower)).FirstOrDefault();
		List<Formation> list2 = TacticComponent.ChooseAndSortByPriority(((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0), (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsRangedFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower));
		if (list2.Count > 0)
		{
			leftArchers = list2[0];
			leftArchers.AI.Side = (BehaviorSide)0;
			if (list2.Count > 1)
			{
				rightArchers = list2[1];
				rightArchers.AI.Side = (BehaviorSide)2;
			}
			else
			{
				rightArchers = null;
			}
		}
		else
		{
			leftArchers = null;
			rightArchers = null;
		}
		base.IsTacticReapplyNeeded = true;
	}

	protected override void ManageFormationCounts()
	{
		AssignTacticFormations();
	}

	private void Advance()
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		if (((TacticComponent)this).Team.IsPlayerTeam && !((TacticComponent)this).Team.IsPlayerGeneral && ((TacticComponent)this).Team.IsPlayerSergeant)
		{
			((TacticComponent)this).SoundTacticalHorn(TacticComponent.MoveHornSoundIndex);
		}
		if (base._mainInfantry != null)
		{
			if (waitCountMainFormation < waitCountMainFormationMax)
			{
				base._mainInfantry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(base._mainInfantry);
				base._mainInfantry.AI.SetBehaviorWeight<BehaviorRegroup>(1.75f);
				waitCountMainFormation++;
				base.IsTacticReapplyNeeded = true;
			}
			else
			{
				base._mainInfantry.AI.SetBehaviorWeight<BehaviorAdvance>(1f);
				base.IsTacticReapplyNeeded = false;
			}
		}
		if (leftArchers != null)
		{
			leftArchers.AI.ResetBehaviorWeights();
			leftArchers.AI.SetBehaviorWeight<RBMBehaviorArcherFlank>(1f).FlankSide = (BehaviorSide)0;
		}
		if (rightArchers != null)
		{
			rightArchers.AI.ResetBehaviorWeights();
			rightArchers.AI.SetBehaviorWeight<RBMBehaviorArcherFlank>(1f).FlankSide = (BehaviorSide)2;
		}
		if (base._leftCavalry != null)
		{
			base._leftCavalry.AI.ResetBehaviorWeights();
			base._leftCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)0;
			base._leftCavalry.AI.SetBehaviorWeight<RBMBehaviorForwardSkirmish>(1f).FlankSide = (BehaviorSide)0;
		}
		if (base._rightCavalry != null)
		{
			base._rightCavalry.AI.ResetBehaviorWeights();
			base._rightCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)2;
			base._rightCavalry.AI.SetBehaviorWeight<RBMBehaviorForwardSkirmish>(1f).FlankSide = (BehaviorSide)2;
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
		if (leftArchers != null)
		{
			leftArchers.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(leftArchers);
			leftArchers.AI.SetBehaviorWeight<RBMBehaviorArcherSkirmish>(1f);
		}
		if (rightArchers != null)
		{
			rightArchers.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(rightArchers);
			rightArchers.AI.SetBehaviorWeight<RBMBehaviorArcherSkirmish>(1f);
		}
		if (base._leftCavalry != null)
		{
			base._leftCavalry.AI.ResetBehaviorWeights();
			base._leftCavalry.AI.SetBehaviorWeight<RBMBehaviorCavalryCharge>(1f);
			base._leftCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
		}
		if (base._rightCavalry != null)
		{
			base._rightCavalry.AI.ResetBehaviorWeights();
			base._rightCavalry.AI.SetBehaviorWeight<RBMBehaviorCavalryCharge>(1f);
			base._rightCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
		}
		if (base._rangedCavalry != null)
		{
			base._rangedCavalry.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(base._rangedCavalry);
			base._rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
		}
		base.IsTacticReapplyNeeded = false;
	}

	private bool HasBattleBeenJoined()
	{
		return Utilities.HasBattleBeenJoined(base._mainInfantry, _hasBattleBeenJoined);
	}

	protected override bool CheckAndSetAvailableFormationsChanged()
	{
		int num = ((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Count((Formation f) => f.IsAIControlled);
		bool flag = num != base._AIControlledFormationCount;
		if (flag)
		{
			base._AIControlledFormationCount = num;
			base.IsTacticReapplyNeeded = true;
		}
		if (!flag)
		{
			if ((base._mainInfantry == null || (base._mainInfantry.CountOfUnits != 0 && base._mainInfantry.QuerySystem.IsInfantryFormation)) && (leftArchers == null || (leftArchers.CountOfUnits != 0 && leftArchers.QuerySystem.IsRangedFormation)) && (rightArchers == null || (rightArchers.CountOfUnits != 0 && rightArchers.QuerySystem.IsRangedFormation)) && (base._leftCavalry == null || (base._leftCavalry.CountOfUnits != 0 && base._leftCavalry.QuerySystem.IsCavalryFormation)) && (base._rightCavalry == null || (base._rightCavalry.CountOfUnits != 0 && base._rightCavalry.QuerySystem.IsCavalryFormation)))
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
		bool flag = HasBattleBeenJoined();
		if (((TacticComponent)this).CheckAndSetAvailableFormationsChanged())
		{
			_hasBattleBeenJoined = flag;
			((TacticComponent)this).ManageFormationCounts();
			if (_hasBattleBeenJoined)
			{
				Attack();
			}
			else
			{
				Advance();
			}
		}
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
		}
		((TacticComponent)this).TickOccasionally();
	}

	protected override float GetTacticWeight()
	{
		if (Mission.Current != null && !Mission.Current.IsTeleportingAgents && ((TacticComponent)this).Team.TeamAI.IsCurrentTactic((TacticComponent)(object)this) && ((TacticComponent)this).Team.QuerySystem.RangedRatio > 0.05f)
		{
			return 10f;
		}
		if (((TacticComponent)this).Team.QuerySystem.RangedRatio > 0.2f)
		{
			return 10f;
		}
		return 0.2f;
	}
}
