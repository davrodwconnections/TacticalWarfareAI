using System;
using System.Collections.Generic;
using System.Linq;
using RBMAI;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

public class RBMTacticAttackSplitSkirmishers : TacticComponent
{
	protected Formation _skirmishers;

	private int side = MBRandom.RandomInt(2);

	private int waitCountMainFormation = 0;

	private int waitCountMainFormationMax = 25;

	private float _cachedSkirmisherCount = -1f;

	private float _skirmisherCountRefreshTime = float.MinValue;

	private const float SkirmisherCountRefreshInterval = 5f;

	private bool _hasBattleBeenJoined;

	protected void AssignTacticFormations()
	{
		((TacticComponent)this).ManageFormationCounts(2, 1, 2, 1);
		List<Formation> list = ((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList();
		base._mainInfantry = TacticComponent.ChooseAndSortByPriority((IEnumerable<Formation>)list, (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsInfantryFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower)).FirstOrDefault();
		_skirmishers = null;
		if (base._mainInfantry != null)
		{
			base._mainInfantry.AI.IsMainFormation = true;
			base._mainInfantry.AI.Side = (BehaviorSide)1;
			Formation val = ((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).FirstOrDefault((Formation f) => f != base._mainInfantry && f.IsAIControlled && f.QuerySystem.IsInfantryFormation);
			if (val != null)
			{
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
				List<Agent> list2 = new List<Agent>();
				List<Agent> list3 = new List<Agent>();
				foreach (Agent item in allInfantry)
				{
					if (Utilities.CheckIfSkirmisherAgent(item))
					{
						list2.Add(item);
					}
					else
					{
						list3.Add(item);
					}
				}
				int num = Math.Max(1, (int)((float)allInfantry.Count * 0.2f));
				list2 = list2.OrderBy((Agent o) => o.CharacterPowerCached).ToList();
				int num2 = 0;
				foreach (Agent item2 in list2)
				{
					if (num2 < num)
					{
						item2.Formation = val;
						num2++;
					}
					else
					{
						item2.Formation = base._mainInfantry;
					}
				}
				foreach (Agent item3 in list3)
				{
					item3.Formation = base._mainInfantry;
				}
				_skirmishers = val;
				_skirmishers.AI.IsMainFormation = false;
				((TacticComponent)this).Team.TriggerOnFormationsChanged(val);
				((TacticComponent)this).Team.TriggerOnFormationsChanged(base._mainInfantry);
			}
		}
		list = ((IEnumerable<Formation>)((TacticComponent)this).FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList();
		base._archers = TacticComponent.ChooseAndSortByPriority((IEnumerable<Formation>)list, (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsRangedFormation && f != _skirmishers), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower)).FirstOrDefault();
		List<Formation> list4 = TacticComponent.ChooseAndSortByPriority((IEnumerable<Formation>)list, (Func<Formation, bool>)((Formation f) => f.QuerySystem.IsCavalryFormation), (Func<Formation, bool>)((Formation f) => f.IsAIControlled), (Func<Formation, float>)((Formation f) => f.QuerySystem.FormationPower));
		if (list4.Count > 0)
		{
			base._leftCavalry = list4[0];
			base._leftCavalry.AI.Side = (BehaviorSide)0;
			if (list4.Count > 1)
			{
				base._rightCavalry = list4[1];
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
		base.IsTacticReapplyNeeded = true;
	}

	public RBMTacticAttackSplitSkirmishers(Team team)
		: base(team)
	{
		_hasBattleBeenJoined = false;
	}

	protected override void ManageFormationCounts()
	{
		AssignTacticFormations();
	}

	private void Advance()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		if (((TacticComponent)this).Team.IsPlayerTeam && !((TacticComponent)this).Team.IsPlayerGeneral && ((TacticComponent)this).Team.IsPlayerSergeant)
		{
			((TacticComponent)this).SoundTacticalHorn(TacticComponent.MoveHornSoundIndex);
		}
		if (_skirmishers != null)
		{
			_skirmishers.AI.ResetBehaviorWeights();
			if (side == 0)
			{
				_skirmishers.AI.Side = (BehaviorSide)0;
				_skirmishers.AI.SetBehaviorWeight<RBMBehaviorForwardSkirmish>(1f).FlankSide = (BehaviorSide)0;
			}
			else
			{
				_skirmishers.AI.Side = (BehaviorSide)2;
				_skirmishers.AI.SetBehaviorWeight<RBMBehaviorForwardSkirmish>(1f).FlankSide = (BehaviorSide)2;
			}
		}
		if (base._mainInfantry != null)
		{
			if (waitCountMainFormation < waitCountMainFormationMax)
			{
				base._mainInfantry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(base._mainInfantry);
				base._mainInfantry.AI.SetBehaviorWeight<BehaviorRegroup>(1.5f);
				waitCountMainFormation++;
				base.IsTacticReapplyNeeded = true;
			}
			else
			{
				base._mainInfantry.AI.SetBehaviorWeight<BehaviorAdvance>(1f);
				base.IsTacticReapplyNeeded = false;
			}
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
			base._leftCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)0;
			base._leftCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
		}
		if (base._rightCavalry != null)
		{
			base._rightCavalry.AI.ResetBehaviorWeights();
			base._rightCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)2;
			base._rightCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
		}
		if (base._rangedCavalry != null)
		{
			base._rangedCavalry.AI.ResetBehaviorWeights();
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
		if (base._mainInfantry != null)
		{
			base._mainInfantry.AI.ResetBehaviorWeights();
			base._mainInfantry.AI.SetBehaviorWeight<BehaviorCharge>(1f);
		}
		if (_skirmishers != null)
		{
			_skirmishers.AI.ResetBehaviorWeights();
			_skirmishers.AI.SetBehaviorWeight<BehaviorCharge>(1f);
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
			TacticComponent.SetDefaultBehaviorWeights(base._leftCavalry);
			base._leftCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
			base._leftCavalry.AI.SetBehaviorWeight<RBMBehaviorCavalryCharge>(1f);
		}
		if (base._rightCavalry != null)
		{
			base._rightCavalry.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(base._rightCavalry);
			base._rightCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
			base._rightCavalry.AI.SetBehaviorWeight<RBMBehaviorCavalryCharge>(1f);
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
		return Utilities.HasBattleBeenJoined(base._mainInfantry, _hasBattleBeenJoined, 85f);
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
			bool flag2 = base._mainInfantry == null || (base._mainInfantry.CountOfUnits != 0 && base._mainInfantry.QuerySystem.IsInfantryFormation);
			bool flag3 = base._archers == null || (base._archers.CountOfUnits != 0 && base._archers.QuerySystem.IsRangedFormation);
			bool flag4 = base._leftCavalry == null || (base._leftCavalry.CountOfUnits != 0 && base._leftCavalry.QuerySystem.IsCavalryFormation);
			bool flag5 = base._rightCavalry == null || (base._rightCavalry.CountOfUnits != 0 && base._rightCavalry.QuerySystem.IsCavalryFormation);
			if (flag2 && flag3 && flag4 && flag5)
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
		}
		((TacticComponent)this).TickOccasionally();
	}

	protected override float GetTacticWeight()
	{
		float skirmisherCount = 0f;
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		foreach (Team item in (List<Team>)(object)Mission.Current.Teams)
		{
			bool flag = item.IsEnemyOf(((TacticComponent)this).Team);
			foreach (Formation item2 in (List<Formation>)(object)item.FormationsIncludingEmpty)
			{
				if (item2.CountOfUnits > 0 && item2.QuerySystem.IsInfantryFormation)
				{
					if (flag)
					{
						num2 += item2.QuerySystem.FormationPower;
						continue;
					}
					num += item2.QuerySystem.FormationPower;
					num3 += item2.CountOfUnits;
				}
			}
		}
		if (num < num2 * 1.25f || num3 < 60)
		{
			return 0.01f;
		}
		foreach (Formation item3 in (List<Formation>)(object)((TacticComponent)this).Team.FormationsIncludingEmpty)
		{
			if (item3.CountOfUnits <= 0 || !item3.QuerySystem.IsInfantryFormation)
			{
				continue;
			}
			item3.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
			{
				if (Utilities.CheckIfSkirmisherAgent(agent, 2f))
				{
					skirmisherCount++;
				}
			});
		}
		float num4 = ((TacticComponent)this).Team.QuerySystem.RangedCavalryRatio * (float)((TacticComponent)this).Team.QuerySystem.MemberCount;
		float num5 = skirmisherCount / (float)num3;
		if (((TacticComponent)this).Team.QuerySystem.InfantryRatio > 0.45f)
		{
			return ((TacticComponent)this).Team.QuerySystem.InfantryRatio * num5 * 1.7f * (float)((TacticComponent)this).Team.QuerySystem.MemberCount / ((float)((TacticComponent)this).Team.QuerySystem.MemberCount - num4) * (float)Math.Sqrt(((TacticComponent)this).Team.QuerySystem.TotalPowerRatio);
		}
		return 0.01f;
	}
}
