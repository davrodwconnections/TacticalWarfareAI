using System;
using System.Collections.Generic;
using System.Linq;
using RBMAI;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

public class RBMTacticDefendSplitInfantry : TacticComponent
{
	protected Formation _flankingInfantry = null;

	protected Formation _leftFlankingInfantry = null;

	protected Formation _rightFlankingInfantry = null;

	private int side = MBRandom.RandomInt(2);

	private bool _hasBattleBeenJoined;

	protected void AssignTacticFormations()
	{
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Invalid comparison between Unknown and I4
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Invalid comparison between Unknown and I4
		((TacticComponent)this).ManageFormationCounts(3, 1, 2, 1);
		List<Formation> list = ((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList();
		base._mainInfantry = TacticComponent.ChooseAndSortByPriority((IEnumerable<Formation>)list, (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsInfantryFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower)).FirstOrDefault();
		_flankingInfantry = null;
		_leftFlankingInfantry = null;
		_rightFlankingInfantry = null;
		if (base._mainInfantry != null && base._mainInfantry.IsAIControlled)
		{
			base._mainInfantry.AI.IsMainFormation = true;
			base._mainInfantry.AI.Side = (BehaviorSide)1;
			List<Formation> list2 = ((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f != base._mainInfantry && f.QuerySystem.IsInfantryFormation).ToList();
			if (list2.Count >= 2)
			{
				Formation val = list2[0];
				Formation val2 = list2[1];
				List<Agent> allInfantry = new List<Agent>();
				base._mainInfantry.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent a)
				{
					allInfantry.Add(a);
				});
				if (val.CountOfUnits > 0)
				{
					val.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent a)
					{
						allInfantry.Add(a);
					});
				}
				if (val2.CountOfUnits > 0)
				{
					val2.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent a)
					{
						allInfantry.Add(a);
					});
				}
				int count = allInfantry.Count;
				List<Agent> list3 = new List<Agent>();
				List<Agent> list4 = new List<Agent>();
				foreach (Agent item in allInfantry)
				{
					MissionWeapon wieldedWeapon = item.WieldedWeapon;
					WeaponComponentData currentUsageItem = ((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem;
					WeaponClass val3 = (WeaponClass)((currentUsageItem != null) ? ((int)currentUsageItem.WeaponClass) : 0);
					if ((int)val3 == 5 || (int)val3 == 10)
					{
						list3.Add(item);
					}
					else
					{
						list4.Add(item);
					}
				}
				list3 = list3.OrderBy((Agent o) => o.CharacterPowerCached).ToList();
				int num = 0;
				foreach (Agent item2 in list3)
				{
					if (num < count / 6)
					{
						item2.Formation = val;
					}
					else if (num < count / 3)
					{
						item2.Formation = val2;
					}
					else
					{
						item2.Formation = base._mainInfantry;
					}
					num++;
				}
				foreach (Agent item3 in list4)
				{
					if (num < count / 6)
					{
						item3.Formation = val;
					}
					else if (num < count / 3)
					{
						item3.Formation = val2;
					}
					else
					{
						item3.Formation = base._mainInfantry;
					}
					num++;
				}
				if (val.CountOfUnits > 0)
				{
					_leftFlankingInfantry = val;
					_leftFlankingInfantry.AI.IsMainFormation = false;
				}
				if (val2.CountOfUnits > 0)
				{
					_rightFlankingInfantry = val2;
					_rightFlankingInfantry.AI.IsMainFormation = false;
				}
				((TacticComponent)this).Team.TriggerOnFormationsChanged(val);
				((TacticComponent)this).Team.TriggerOnFormationsChanged(val2);
				((TacticComponent)this).Team.TriggerOnFormationsChanged(base._mainInfantry);
			}
		}
		list = ((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList();
		base._archers = TacticComponent.ChooseAndSortByPriority((IEnumerable<Formation>)list, (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsRangedFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower)).FirstOrDefault();
		List<Formation> list5 = TacticComponent.ChooseAndSortByPriority((IEnumerable<Formation>)list, (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsCavalryFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower));
		if (list5.Count > 0)
		{
			base._leftCavalry = list5[0];
			base._leftCavalry.AI.Side = (BehaviorSide)0;
			if (list5.Count > 1)
			{
				base._rightCavalry = list5[1];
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
		base._rangedCavalry = TacticComponent.ChooseAndSortByPriority((IEnumerable<Formation>)list, (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsRangedCavalryFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower)).FirstOrDefault();
		foreach (Formation item4 in list)
		{
			if (item4.CountOfUnits != 1)
			{
				continue;
			}
			item4.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
			{
				if (!agent.IsRangedCached && !agent.HasMount && base._mainInfantry != null)
				{
					agent.Formation = base._mainInfantry;
				}
			});
		}
		base.IsTacticReapplyNeeded = true;
	}

	public RBMTacticDefendSplitInfantry(Team team)
		: base(team)
	{
		_hasBattleBeenJoined = false;
	}

	protected override void ManageFormationCounts()
	{
		AssignTacticFormations();
	}

	private void Defend()
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		if (((TacticComponent)this).Team.IsPlayerTeam && !((TacticComponent)this).Team.IsPlayerGeneral && ((TacticComponent)this).Team.IsPlayerSergeant)
		{
			((TacticComponent)this).SoundTacticalHorn(TacticComponent.MoveHornSoundIndex);
		}
		if (_flankingInfantry != null)
		{
			_flankingInfantry.AI.ResetBehaviorWeights();
			if (side == 0)
			{
				_flankingInfantry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)0;
				_flankingInfantry.AI.Side = (BehaviorSide)0;
			}
			else
			{
				_flankingInfantry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)2;
				_flankingInfantry.AI.Side = (BehaviorSide)2;
			}
		}
		if (_leftFlankingInfantry != null)
		{
			_leftFlankingInfantry.AI.ResetBehaviorWeights();
			_leftFlankingInfantry.AI.SetBehaviorWeight<BehaviorProtectFlank>(5f).FlankSide = (BehaviorSide)0;
			_leftFlankingInfantry.AI.Side = (BehaviorSide)0;
		}
		if (_rightFlankingInfantry != null)
		{
			_rightFlankingInfantry.AI.ResetBehaviorWeights();
			_rightFlankingInfantry.AI.SetBehaviorWeight<BehaviorProtectFlank>(5f).FlankSide = (BehaviorSide)2;
			_rightFlankingInfantry.AI.Side = (BehaviorSide)2;
		}
		if (base._mainInfantry != null)
		{
			base._mainInfantry.AI.ResetBehaviorWeights();
			base._mainInfantry.AI.SetBehaviorWeight<BehaviorHoldHighGround>(1f);
			base._mainInfantry.AI.SetBehaviorWeight<BehaviorRegroup>(1.75f);
		}
		if (base._archers != null)
		{
			base._archers.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(base._archers);
			base._archers.AI.SetBehaviorWeight<BehaviorSkirmishLine>(0f);
			base._archers.AI.SetBehaviorWeight<BehaviorSkirmish>(0f);
			base._archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(1f);
			base._archers.AI.SetBehaviorWeight<BehaviorRegroup>(1.25f);
		}
		if (base._leftCavalry != null)
		{
			base._leftCavalry.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(base._leftCavalry);
			base._leftCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)0;
		}
		if (base._rightCavalry != null)
		{
			base._rightCavalry.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(base._rightCavalry);
			base._rightCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)2;
		}
		if (base._rangedCavalry != null)
		{
			base._rangedCavalry.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(base._rangedCavalry);
			base._rangedCavalry.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(1f);
			base._rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
		}
	}

	private void Engage()
	{
		if (((TacticComponent)this).Team.IsPlayerTeam && !((TacticComponent)this).Team.IsPlayerGeneral && ((TacticComponent)this).Team.IsPlayerSergeant)
		{
			((TacticComponent)this).SoundTacticalHorn(TacticComponent.AttackHornSoundIndex);
		}
		if (base._mainInfantry != null)
		{
			base._mainInfantry.AI.ResetBehaviorWeights();
			base._mainInfantry.AI.SetBehaviorWeight<BehaviorCharge>(1f);
		}
		if (_leftFlankingInfantry != null)
		{
			_leftFlankingInfantry.AI.ResetBehaviorWeights();
			_leftFlankingInfantry.AI.SetBehaviorWeight<BehaviorCharge>(1f);
			_leftFlankingInfantry.AI.Side = (BehaviorSide)0;
		}
		if (_rightFlankingInfantry != null)
		{
			_rightFlankingInfantry.AI.ResetBehaviorWeights();
			_rightFlankingInfantry.AI.SetBehaviorWeight<BehaviorCharge>(1f);
			_rightFlankingInfantry.AI.Side = (BehaviorSide)2;
		}
		if (_flankingInfantry != null)
		{
			_flankingInfantry.AI.ResetBehaviorWeights();
			_flankingInfantry.AI.SetBehaviorWeight<BehaviorCharge>(1f);
		}
		if (base._archers != null)
		{
			base._archers.AI.ResetBehaviorWeights();
			base._archers.AI.SetBehaviorWeight<RBMBehaviorArcherSkirmish>(1f);
			base._archers.AI.SetBehaviorWeight<BehaviorSkirmishLine>(0f);
			base._archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(0f);
		}
		if (base._leftCavalry != null)
		{
			base._leftCavalry.AI.ResetBehaviorWeights();
			base._leftCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
			base._leftCavalry.AI.SetBehaviorWeight<RBMBehaviorCavalryCharge>(1f);
		}
		if (base._rightCavalry != null)
		{
			base._rightCavalry.AI.ResetBehaviorWeights();
			base._rightCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
			base._rightCavalry.AI.SetBehaviorWeight<RBMBehaviorCavalryCharge>(1f);
		}
		if (base._rangedCavalry != null)
		{
			base._rangedCavalry.AI.ResetBehaviorWeights();
			base._rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
		}
	}

	private bool HasBattleBeenJoined()
	{
		return Utilities.HasBattleBeenJoined(base._mainInfantry, _hasBattleBeenJoined);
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
			if ((base._mainInfantry == null || (base._mainInfantry.CountOfUnits != 0 && base._mainInfantry.QuerySystem.IsInfantryFormation)) && (_leftFlankingInfantry == null || (_leftFlankingInfantry.CountOfUnits != 0 && _leftFlankingInfantry.QuerySystem.IsInfantryFormation)) && (_rightFlankingInfantry == null || (_rightFlankingInfantry.CountOfUnits != 0 && _rightFlankingInfantry.QuerySystem.IsInfantryFormation)) && (base._archers == null || (base._archers.CountOfUnits != 0 && base._archers.QuerySystem.IsRangedFormation)) && (base._leftCavalry == null || (base._leftCavalry.CountOfUnits != 0 && base._leftCavalry.QuerySystem.IsCavalryFormation)) && (base._rightCavalry == null || (base._rightCavalry.CountOfUnits != 0 && base._rightCavalry.QuerySystem.IsCavalryFormation)))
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
				Engage();
			}
			else
			{
				Defend();
			}
			base.IsTacticReapplyNeeded = false;
		}
		bool flag = HasBattleBeenJoined();
		if (flag != _hasBattleBeenJoined || base.IsTacticReapplyNeeded)
		{
			_hasBattleBeenJoined = flag;
			if (_hasBattleBeenJoined)
			{
				Engage();
			}
			else
			{
				Defend();
			}
			base.IsTacticReapplyNeeded = false;
		}
		((TacticComponent)this).TickOccasionally();
	}

	protected override float GetTacticWeight()
	{
		if (Mission.Current != null && !Mission.Current.IsTeleportingAgents && ((TacticComponent)this).Team.TeamAI.IsCurrentTactic((TacticComponent)(object)this) && ((TacticComponent)this).Team.QuerySystem.InfantryRatio > 0.3f)
		{
			return 10f;
		}
		if (((TacticComponent)this).Team.QuerySystem.InfantryRatio > 0.5f)
		{
			return 5f;
		}
		return 0.2f;
	}
}
