using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SandBox.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.FormationMarker;
using TaleWorlds.ObjectSystem;

namespace RBMAI;

public static class Tactics
{
	public class AgentDamageDone
	{
		public float damageDone = 0f;

		public FormationClass initialClass = (FormationClass)10;

		public bool isAttacker = false;
	}

	[HarmonyPatch(typeof(Mission))]
	[HarmonyPatch("OnAgentHit")]
	private class CustomBattleAgentLogicOnAgentHitPatch
	{
		private static void Postfix(Agent affectedAgent, Agent affectorAgent, in Blow b, in AttackCollisionData collisionData, bool isBlocked, float damagedHp)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			if (affectedAgent == null || affectorAgent == null || !affectedAgent.IsActive() || !affectedAgent.IsHuman)
			{
				return;
			}
			AttackCollisionData val = collisionData;
			if (((AttackCollisionData)(ref val)).AttackBlockedWithShield)
			{
				return;
			}
			if (!affectorAgent.IsHuman && affectorAgent.RiderAgent != null)
			{
				affectorAgent = affectorAgent.RiderAgent;
			}
			if (affectorAgent == null || !affectorAgent.IsHuman || affectorAgent.Team == null)
			{
				return;
			}
			if (agentDamage.TryGetValue(affectorAgent, out var value))
			{
				value.damageDone += damagedHp;
				return;
			}
			AgentDamageDone agentDamageDone = new AgentDamageDone();
			if (affectorAgent.IsRangedCached && !affectorAgent.HasMount)
			{
				agentDamageDone.initialClass = (FormationClass)1;
			}
			else if (affectorAgent.IsRangedCached && affectorAgent.HasMount)
			{
				agentDamageDone.initialClass = (FormationClass)3;
			}
			else if (!affectorAgent.IsRangedCached && affectorAgent.HasMount)
			{
				agentDamageDone.initialClass = (FormationClass)2;
			}
			else if (!affectorAgent.IsRangedCached && !affectorAgent.HasMount && affectorAgent.IsHuman)
			{
				agentDamageDone.initialClass = (FormationClass)0;
			}
			agentDamageDone.isAttacker = affectorAgent.Team.IsAttacker;
			agentDamageDone.damageDone = damagedHp;
			agentDamage[affectorAgent] = agentDamageDone;
		}
	}

	[HarmonyPatch(typeof(TeamAIGeneral))]
	private class OverrideTeamAIGeneral
	{
		[HarmonyPostfix]
		[HarmonyPatch("OnUnitAddedToFormationForTheFirstTime")]
		private static void PostfixOnUnitAddedToFormationForTheFirstTime(Formation formation)
		{
			formation.QuerySystem.Expire();
			formation.AI.AddAiBehavior((BehaviorComponent)(object)new RBMBehaviorArcherSkirmish(formation));
			formation.AI.AddAiBehavior((BehaviorComponent)(object)new RBMBehaviorForwardSkirmish(formation));
			formation.AI.AddAiBehavior((BehaviorComponent)(object)new RBMBehaviorInfantryAttackFlank(formation));
			formation.AI.AddAiBehavior((BehaviorComponent)(object)new RBMBehaviorCavalryCharge(formation));
			formation.AI.AddAiBehavior((BehaviorComponent)(object)new RBMBehaviorEmbolon(formation));
			formation.AI.AddAiBehavior((BehaviorComponent)(object)new RBMBehaviorArcherFlank(formation));
			formation.AI.AddAiBehavior((BehaviorComponent)(object)new RBMBehaviorHorseArcherSkirmish(formation));
		}
	}

	[HarmonyPatch(typeof(MissionFormationMarkerTargetVM))]
	[HarmonyPatch("Refresh")]
	private class OverrideRefresh
	{
		private static string chooseIcon(Formation formation)
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			if (formation != null)
			{
				if (formation.QuerySystem.IsInfantryFormation)
				{
					return ((object)(TargetIconType)16/*cast due to constrained. prefix*/).ToString();
				}
				if (formation.QuerySystem.IsRangedFormation)
				{
					return ((object)(TargetIconType)4/*cast due to constrained. prefix*/).ToString();
				}
				if (formation.QuerySystem.IsRangedCavalryFormation)
				{
					return ((object)(TargetIconType)9/*cast due to constrained. prefix*/).ToString();
				}
				if (formation.QuerySystem.IsCavalryFormation && !Utilities.CheckIfMountedSkirmishFormation(formation, 0.6f))
				{
					return ((object)(TargetIconType)5/*cast due to constrained. prefix*/).ToString();
				}
				if (formation.QuerySystem.IsCavalryFormation && Utilities.CheckIfMountedSkirmishFormation(formation, 0.6f))
				{
					return ((object)(TargetIconType)14/*cast due to constrained. prefix*/).ToString();
				}
			}
			return ((object)(TargetIconType)(-1)/*cast due to constrained. prefix*/).ToString();
		}

		private static void Postfix(MissionFormationMarkerTargetVM __instance)
		{
			__instance.FormationType = chooseIcon(__instance.Formation);
		}
	}

	[HarmonyPatch(typeof(CampaignMissionComponent))]
	[HarmonyPatch("EarlyStart")]
	public class CampaignMissionComponentPatch
	{
		public static void Postfix()
		{
			AgentStances.values.Clear();
			StanceLogic.agentsToDropShield.Clear();
			StanceLogic.agentsToDropWeapon.Clear();
			StanceLogic.agentsToChangeFormation.Clear();
			agentDamage.Clear();
		}
	}

	[HarmonyPatch(typeof(MissionCombatantsLogic))]
	[HarmonyPatch("EarlyStart")]
	public class EarlyStartPatch
	{
		public static void Postfix(ref IBattleCombatant ___AttackerLeaderBattleCombatant, ref IBattleCombatant ___DefenderLeaderBattleCombatant)
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Invalid comparison between Unknown and I4
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Invalid comparison between Unknown and I4
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Invalid comparison between Unknown and I4
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Expected O, but got Unknown
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Expected O, but got Unknown
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Expected O, but got Unknown
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Expected O, but got Unknown
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Expected O, but got Unknown
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Expected O, but got Unknown
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Expected O, but got Unknown
			Frontline.aiDecisionCooldownDict.Clear();
			agentDamage.Clear();
			AgentAi.OnTickPatch.itemPickupDistanceStorage.Clear();
			StanceLogic.agentsToChangeFormation.Clear();
			StanceLogic.agentsToDropWeapon.Clear();
			StanceLogic.agentsToDropShield.Clear();
			AgentStances.values.Clear();
			if (!((IEnumerable<Team>)Mission.Current.Teams).Any() || (int)Mission.Current.MissionTeamAIType != 1)
			{
				return;
			}
			foreach (Team item in ((IEnumerable<Team>)Mission.Current.Teams).Where((Team t) => t.HasTeamAi).ToList())
			{
				if ((int)item.Side == 1)
				{
					item.ClearTacticOptions();
					IBattleCombatant obj = ___AttackerLeaderBattleCombatant;
					object obj2;
					if (obj == null)
					{
						obj2 = null;
					}
					else
					{
						BasicCultureObject basicCulture = obj.BasicCulture;
						obj2 = ((basicCulture != null) ? ((MBObjectBase)basicCulture).StringId : null);
					}
					if ((string)obj2 == "empire")
					{
						item.AddTacticOption((TacticComponent)(object)new RBMTacticEmbolon(item));
					}
					IBattleCombatant obj3 = ___AttackerLeaderBattleCombatant;
					object obj4;
					if (obj3 == null)
					{
						obj4 = null;
					}
					else
					{
						BasicCultureObject basicCulture2 = obj3.BasicCulture;
						obj4 = ((basicCulture2 != null) ? ((MBObjectBase)basicCulture2).StringId : null);
					}
					if (!((string)obj4 == "aserai"))
					{
						IBattleCombatant obj5 = ___AttackerLeaderBattleCombatant;
						object obj6;
						if (obj5 == null)
						{
							obj6 = null;
						}
						else
						{
							BasicCultureObject basicCulture3 = obj5.BasicCulture;
							obj6 = ((basicCulture3 != null) ? ((MBObjectBase)basicCulture3).StringId : null);
						}
						if (!((string)obj6 == "darshi"))
						{
							goto IL_017b;
						}
					}
					item.AddTacticOption((TacticComponent)(object)new RBMTacticAttackSplitSkirmishers(item));
					goto IL_017b;
				}
				goto IL_026a;
				IL_026a:
				if ((int)item.Side != 0)
				{
					continue;
				}
				item.ClearTacticOptions();
				IBattleCombatant obj7 = ___DefenderLeaderBattleCombatant;
				object obj8;
				if (obj7 == null)
				{
					obj8 = null;
				}
				else
				{
					BasicCultureObject basicCulture4 = obj7.BasicCulture;
					obj8 = ((basicCulture4 != null) ? ((MBObjectBase)basicCulture4).StringId : null);
				}
				if ((string)obj8 == "battania")
				{
					item.AddTacticOption((TacticComponent)(object)new RBMTacticDefendSplitArchers(item));
				}
				item.AddTacticOption((TacticComponent)new TacticDefensiveEngagement(item));
				item.AddTacticOption((TacticComponent)new TacticDefensiveLine(item));
				IBattleCombatant obj9 = ___DefenderLeaderBattleCombatant;
				object obj10;
				if (obj9 == null)
				{
					obj10 = null;
				}
				else
				{
					BasicCultureObject basicCulture5 = obj9.BasicCulture;
					obj10 = ((basicCulture5 != null) ? ((MBObjectBase)basicCulture5).StringId : null);
				}
				if (!((string)obj10 == "sturgia"))
				{
					IBattleCombatant obj11 = ___DefenderLeaderBattleCombatant;
					object obj12;
					if (obj11 == null)
					{
						obj12 = null;
					}
					else
					{
						BasicCultureObject basicCulture6 = obj11.BasicCulture;
						obj12 = ((basicCulture6 != null) ? ((MBObjectBase)basicCulture6).StringId : null);
					}
					if (!((string)obj12 == "nord"))
					{
						goto IL_0339;
					}
				}
				item.AddTacticOption((TacticComponent)(object)new RBMTacticDefendSplitInfantry(item));
				goto IL_0339;
				IL_017b:
				IBattleCombatant obj13 = ___AttackerLeaderBattleCombatant;
				object obj14;
				if (obj13 == null)
				{
					obj14 = null;
				}
				else
				{
					BasicCultureObject basicCulture7 = obj13.BasicCulture;
					obj14 = ((basicCulture7 != null) ? ((MBObjectBase)basicCulture7).StringId : null);
				}
				if (!((string)obj14 == "sturgia"))
				{
					IBattleCombatant obj15 = ___AttackerLeaderBattleCombatant;
					object obj16;
					if (obj15 == null)
					{
						obj16 = null;
					}
					else
					{
						BasicCultureObject basicCulture8 = obj15.BasicCulture;
						obj16 = ((basicCulture8 != null) ? ((MBObjectBase)basicCulture8).StringId : null);
					}
					if (!((string)obj16 == "nord"))
					{
						goto IL_01dd;
					}
				}
				item.AddTacticOption((TacticComponent)(object)new RBMTacticAttackSplitInfantry(item));
				goto IL_01dd;
				IL_0339:
				item.AddTacticOption((TacticComponent)new TacticFullScaleAttack(item));
				item.AddTacticOption((TacticComponent)new TacticCoordinatedRetreat(item));
				continue;
				IL_01dd:
				IBattleCombatant obj17 = ___AttackerLeaderBattleCombatant;
				object obj18;
				if (obj17 == null)
				{
					obj18 = null;
				}
				else
				{
					BasicCultureObject basicCulture9 = obj17.BasicCulture;
					obj18 = ((basicCulture9 != null) ? ((MBObjectBase)basicCulture9).StringId : null);
				}
				if ((string)obj18 == "battania")
				{
					item.AddTacticOption((TacticComponent)(object)new RBMTacticAttackSplitArchers(item));
				}
				IBattleCombatant obj19 = ___AttackerLeaderBattleCombatant;
				object obj20;
				if (obj19 == null)
				{
					obj20 = null;
				}
				else
				{
					BasicCultureObject basicCulture10 = obj19.BasicCulture;
					obj20 = ((basicCulture10 != null) ? ((MBObjectBase)basicCulture10).StringId : null);
				}
				if ((string)obj20 == "khuzait")
				{
					item.AddTacticOption((TacticComponent)new TacticRangedHarrassmentOffensive(item));
				}
				item.AddTacticOption((TacticComponent)new TacticFullScaleAttack(item));
				item.AddTacticOption((TacticComponent)new TacticCoordinatedRetreat(item));
				goto IL_026a;
			}
		}
	}

	[HarmonyPatch(typeof(TacticCoordinatedRetreat))]
	private class OverrideTacticCoordinatedRetreat
	{
		[HarmonyPrefix]
		[HarmonyPatch("GetTacticWeight")]
		private static bool PrefixGetTacticWeight(ref TacticCoordinatedRetreat __instance, ref float __result)
		{
			bool flag = true;
			bool flag2 = true;
			if (Mission.Current != null)
			{
				foreach (Team item in (List<Team>)(object)Mission.Current.Teams)
				{
					if (item.IsDefender && ((IEnumerable<Agent>)item.ActiveAgents).Any((Agent a) => !a.HasMount))
					{
						flag = false;
					}
					if (item.IsAttacker && ((IEnumerable<Agent>)item.ActiveAgents).Any((Agent a) => !a.HasMount))
					{
						flag2 = false;
					}
				}
			}
			if (((TacticComponent)__instance).Team.IsDefender)
			{
				if (((TacticComponent)__instance).Team.IsDefender && ((TacticComponent)__instance).Team.QuerySystem.RemainingPowerRatio < 0.1f && flag)
				{
					foreach (Team item2 in (List<Team>)(object)Mission.Current.Teams)
					{
						if (!item2.IsDefender)
						{
							continue;
						}
						foreach (Agent item3 in (List<Agent>)(object)item2.ActiveAgents)
						{
							AgentComponentExtensions.SetMorale(item3, 0f);
						}
					}
					__result = 0f;
					return false;
				}
			}
			else if (((TacticComponent)__instance).Team.IsAttacker && ((TacticComponent)__instance).Team.QuerySystem.RemainingPowerRatio < 0.1f && flag2)
			{
				foreach (Team item4 in (List<Team>)(object)Mission.Current.Teams)
				{
					if (!item4.IsAttacker)
					{
						continue;
					}
					foreach (Agent item5 in (List<Agent>)(object)item4.ActiveAgents)
					{
						AgentComponentExtensions.SetMorale(item5, 0f);
					}
				}
				__result = 0f;
				return false;
			}
			__result = 0f;
			return false;
		}
	}

	[HarmonyPatch(typeof(TacticFrontalCavalryCharge))]
	private class OverrideTacticFrontalCavalryCharge
	{
		[HarmonyPostfix]
		[HarmonyPatch("Advance")]
		private static void PostfixAdvance(ref Formation ____cavalry)
		{
			if (____cavalry != null)
			{
				____cavalry.AI.SetBehaviorWeight<BehaviorVanguard>(1.5f);
				____cavalry.AI.SetBehaviorWeight<RBMBehaviorForwardSkirmish>(1f);
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch("Attack")]
		private static void PostfixAttack(ref Formation ____mainInfantry, ref Formation ____cavalry, ref Formation ____archers)
		{
			if (____cavalry != null)
			{
				____cavalry.AI.ResetBehaviorWeights();
				____cavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
				____cavalry.AI.SetBehaviorWeight<RBMBehaviorCavalryCharge>(1f);
				____cavalry.AI.SetBehaviorWeight<RBMBehaviorForwardSkirmish>(1f);
			}
			if (____archers != null)
			{
				____archers.AI.ResetBehaviorWeights();
				____archers.AI.SetBehaviorWeight<RBMBehaviorArcherSkirmish>(1f);
				____archers.AI.SetBehaviorWeight<BehaviorSkirmishLine>(0f);
				____archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(0f);
			}
			Utilities.FixCharge(ref ____mainInfantry);
		}

		[HarmonyPostfix]
		[HarmonyPatch("HasBattleBeenJoined")]
		private static void PostfixHasBattleBeenJoined(Formation ____cavalry, bool ____hasBattleBeenJoined, ref bool __result)
		{
			__result = Utilities.HasBattleBeenJoined(____cavalry, ____hasBattleBeenJoined, 125f);
		}

		[HarmonyPostfix]
		[HarmonyPatch("GetTacticWeight")]
		private static void PostfixGetTacticWeight(ref float __result)
		{
			__result *= 0.75f;
		}
	}

	[HarmonyPatch(typeof(TacticRangedHarrassmentOffensive))]
	private class OverrideTacticRangedHarrassmentOffensive
	{
		[HarmonyPostfix]
		[HarmonyPatch("Advance")]
		private static void PostfixAdvance(ref Formation ____archers, ref Formation ____mainInfantry, ref Formation ____rightCavalry, ref Formation ____leftCavalry, ref Formation ____rangedCavalry)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			if (____rightCavalry != null)
			{
				____rightCavalry.AI.ResetBehaviorWeights();
				____rightCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)2;
			}
			if (____leftCavalry != null)
			{
				____leftCavalry.AI.ResetBehaviorWeights();
				____leftCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)0;
			}
			if (____rangedCavalry != null)
			{
				____rangedCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(____rangedCavalry);
				____rangedCavalry.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(1f);
				____rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch("Attack")]
		private static void PostfixAttack(ref Formation ____archers, ref Formation ____mainInfantry, ref Formation ____rightCavalry, ref Formation ____leftCavalry, ref Formation ____rangedCavalry)
		{
			if (____rightCavalry != null)
			{
				____rightCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(____rightCavalry);
				____rightCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
				____rightCavalry.AI.SetBehaviorWeight<RBMBehaviorCavalryCharge>(1f);
			}
			if (____leftCavalry != null)
			{
				____leftCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(____leftCavalry);
				____leftCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
				____leftCavalry.AI.SetBehaviorWeight<RBMBehaviorCavalryCharge>(1f);
			}
			if (____rangedCavalry != null)
			{
				____rangedCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(____rangedCavalry);
				____rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
			}
			if (____archers != null)
			{
				____archers.AI.ResetBehaviorWeights();
				____archers.AI.SetBehaviorWeight<RBMBehaviorArcherSkirmish>(1f);
				____archers.AI.SetBehaviorWeight<BehaviorSkirmishLine>(0f);
				____archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(0f);
			}
			Utilities.FixCharge(ref ____mainInfantry);
		}

		[HarmonyPostfix]
		[HarmonyPatch("HasBattleBeenJoined")]
		private static void PostfixHasBattleBeenJoined(Formation ____mainInfantry, bool ____hasBattleBeenJoined, ref bool __result)
		{
			__result = Utilities.HasBattleBeenJoined(____mainInfantry, ____hasBattleBeenJoined);
		}

		[HarmonyPostfix]
		[HarmonyPatch("ManageFormationCounts")]
		private static void PostfixManageFormationCounts(ref Formation ____leftCavalry, ref Formation ____rightCavalry)
		{
			if (____leftCavalry == null || ____rightCavalry == null || !____leftCavalry.IsAIControlled || !____rightCavalry.IsAIControlled)
			{
				return;
			}
			List<Agent> mountedSkirmishersList = new List<Agent>();
			List<Agent> mountedMeleeList = new List<Agent>();
			____leftCavalry.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
			{
				ClassifyMountedAgent(agent, mountedSkirmishersList, mountedMeleeList);
			});
			____rightCavalry.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
			{
				ClassifyMountedAgent(agent, mountedSkirmishersList, mountedMeleeList);
			});
			int num = 0;
			int num2 = ____leftCavalry.CountOfUnits + ____rightCavalry.CountOfUnits;
			foreach (Agent item in mountedSkirmishersList)
			{
				if (num < num2 / 2)
				{
					item.Formation = ____leftCavalry;
				}
				else
				{
					item.Formation = ____rightCavalry;
				}
				num++;
			}
			foreach (Agent item2 in mountedMeleeList)
			{
				if (num < num2 / 2)
				{
					item2.Formation = ____leftCavalry;
				}
				else
				{
					item2.Formation = ____rightCavalry;
				}
				num++;
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch("GetTacticWeight")]
		private static void PostfixGetTacticWeight(ref TacticRangedHarrassmentOffensive __instance, ref float __result)
		{
			Team team = ((TacticComponent)__instance).Team;
			object obj;
			if (team == null)
			{
				obj = null;
			}
			else
			{
				Agent leader = team.Leader;
				if (leader == null)
				{
					obj = null;
				}
				else
				{
					BasicCharacterObject character = leader.Character;
					if (character == null)
					{
						obj = null;
					}
					else
					{
						BasicCultureObject culture = character.Culture;
						obj = ((culture != null) ? ((MBObjectBase)culture).StringId : null);
					}
				}
			}
			if ((string)obj == "khuzait")
			{
				__result *= 1.1f;
			}
			else
			{
				__result *= 0.6f;
			}
		}
	}

	[HarmonyPatch(typeof(TacticComponent))]
	private class OverrideTacticComponent
	{
		[HarmonyPrefix]
		[HarmonyPatch("SetDefaultBehaviorWeights")]
		private static bool PrefixSetDefaultBehaviorWeights(ref Formation f)
		{
			if (f != null)
			{
				if (f.QuerySystem.IsRangedFormation)
				{
					f.AI.SetBehaviorWeight<BehaviorCharge>(0.2f);
				}
				else
				{
					f.AI.SetBehaviorWeight<BehaviorCharge>(1f);
				}
				f.AI.SetBehaviorWeight<BehaviorPullBack>(0f);
				f.AI.SetBehaviorWeight<BehaviorStop>(0f);
				f.AI.SetBehaviorWeight<BehaviorReserve>(0f);
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(TacticComponent))]
	private class ManageFormationCountsPatch
	{
		[HarmonyPrefix]
		[HarmonyPatch("ManageFormationCounts", new Type[]
		{
			typeof(int),
			typeof(int),
			typeof(int),
			typeof(int)
		})]
		private static bool PrefixSetDefaultBehaviorWeights(ref TacticComponent __instance, ref int infantryCount, ref int rangedCount, ref int cavalryCount, ref int rangedCavalryCount)
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Invalid comparison between Unknown and I4
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Invalid comparison between Unknown and I4
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Invalid comparison between Unknown and I4
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			if (Mission.Current != null && Mission.Current.IsFieldBattle)
			{
				foreach (Agent item in (List<Agent>)(object)__instance.Team.ActiveAgents)
				{
					if (item == null || !item.IsHuman || item.IsRunningAway)
					{
						continue;
					}
					if (Utilities.IsBannerBearer(item))
					{
						item.FormationPositionPreference = (FormationPositionPreference)0;
						continue;
					}
					EquipmentIndex primaryWieldedItemIndex = item.GetPrimaryWieldedItemIndex();
					bool flag = ((int)primaryWieldedItemIndex != -1 && item.Equipment.HasRangedWeapon((WeaponClass)12) && item.Equipment.GetAmmoAmount(primaryWieldedItemIndex) > 5) || ((int)primaryWieldedItemIndex != -1 && item.Equipment.HasRangedWeapon((WeaponClass)13) && item.Equipment.GetAmmoAmount(primaryWieldedItemIndex) > 5) || ((int)primaryWieldedItemIndex != -1 && item.Equipment.HasRangedWeapon((WeaponClass)14) && item.Equipment.GetAmmoAmount(primaryWieldedItemIndex) > 5);
					if (item.HasMount && flag && __instance.Team.GetFormation((FormationClass)3) != null && __instance.Team.GetFormation((FormationClass)3).IsAIControlled && item.Formation != null && item.Formation.IsAIControlled)
					{
						item.Formation = __instance.Team.GetFormation((FormationClass)3);
					}
					if (item.HasMount && !flag && __instance.Team.GetFormation((FormationClass)2) != null && __instance.Team.GetFormation((FormationClass)2).IsAIControlled && item.Formation != null && item.Formation.IsAIControlled)
					{
						item.Formation = __instance.Team.GetFormation((FormationClass)2);
					}
					if (!item.HasMount && flag && __instance.Team.GetFormation((FormationClass)1) != null && __instance.Team.GetFormation((FormationClass)1).IsAIControlled && item.Formation != null && item.Formation.IsAIControlled)
					{
						item.Formation = __instance.Team.GetFormation((FormationClass)1);
					}
					if (!item.HasMount && !flag && __instance.Team.GetFormation((FormationClass)0) != null && __instance.Team.GetFormation((FormationClass)0).IsAIControlled && item.Formation != null && item.Formation.IsAIControlled)
					{
						item.Formation = __instance.Team.GetFormation((FormationClass)0);
					}
				}
			}
			if (Mission.Current != null && Mission.Current.MainAgent != null && Mission.Current.PlayerTeam != null && Mission.Current.IsSiegeBattle)
			{
				Mission.Current.MainAgent.Formation = Mission.Current.PlayerTeam.GetFormation((FormationClass)0);
			}
			return true;
		}
	}

	public static ConcurrentDictionary<Agent, AgentDamageDone> agentDamage = new ConcurrentDictionary<Agent, AgentDamageDone>();

	internal static void ClassifyMountedAgent(Agent agent, List<Agent> skirmishers, List<Agent> melee)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		bool flag = false;
		for (EquipmentIndex val = (EquipmentIndex)0; (int)val < 5; val = (EquipmentIndex)(val + 1))
		{
			if (agent.Equipment == null)
			{
				continue;
			}
			MissionWeapon val2 = agent.Equipment[val];
			if (!((MissionWeapon)(ref val2)).IsEmpty)
			{
				val2 = agent.Equipment[val];
				if ((int)((MissionWeapon)(ref val2)).Item.Type == 12 && agent.MountAgent != null)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			skirmishers.Add(agent);
		}
		else
		{
			melee.Add(agent);
		}
	}
}
