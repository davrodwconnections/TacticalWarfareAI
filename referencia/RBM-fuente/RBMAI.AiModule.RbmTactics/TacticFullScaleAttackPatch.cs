using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace RBMAI.AiModule.RbmTactics;

[HarmonyPatch(typeof(TacticFullScaleAttack))]
internal class TacticFullScaleAttackPatch
{
	[HarmonyPostfix]
	[HarmonyPatch("Advance")]
	private static void PostfixAdvance(ref Formation ____mainInfantry, ref Formation ____archers, ref Formation ____rightCavalry, ref Formation ____leftCavalry, ref Formation ____rangedCavalry)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		if (____mainInfantry != null)
		{
			____mainInfantry.AI.SetBehaviorWeight<BehaviorRegroup>(1.75f);
		}
		if (____archers != null)
		{
			____archers.AI.SetBehaviorWeight<BehaviorSkirmish>(0f);
			____archers.AI.SetBehaviorWeight<BehaviorSkirmishLine>(0f);
			____archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(1f);
			____archers.AI.SetBehaviorWeight<BehaviorRegroup>(1.25f);
		}
		if (____rightCavalry != null)
		{
			____rightCavalry.AI.ResetBehaviorWeights();
			____rightCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)2;
			____rightCavalry.AI.SetBehaviorWeight<RBMBehaviorForwardSkirmish>(1f).FlankSide = (BehaviorSide)2;
		}
		if (____leftCavalry != null)
		{
			____leftCavalry.AI.ResetBehaviorWeights();
			____leftCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = (BehaviorSide)0;
			____leftCavalry.AI.SetBehaviorWeight<RBMBehaviorForwardSkirmish>(1f).FlankSide = (BehaviorSide)0;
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
	private static void PostfixAttack(ref Formation ____mainInfantry, ref Formation ____archers, ref Formation ____rightCavalry, ref Formation ____leftCavalry, ref Formation ____rangedCavalry)
	{
		if (____archers != null)
		{
			____archers.AI.ResetBehaviorWeights();
			____archers.AI.SetBehaviorWeight<RBMBehaviorArcherSkirmish>(1f);
			____archers.AI.SetBehaviorWeight<BehaviorSkirmishLine>(0f);
			____archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(0f);
		}
		if (____rightCavalry != null)
		{
			____rightCavalry.AI.ResetBehaviorWeights();
			____rightCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
			____rightCavalry.AI.SetBehaviorWeight<RBMBehaviorCavalryCharge>(1f);
		}
		if (____leftCavalry != null)
		{
			____leftCavalry.AI.ResetBehaviorWeights();
			____leftCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
			____leftCavalry.AI.SetBehaviorWeight<RBMBehaviorCavalryCharge>(1f);
		}
		if (____rangedCavalry != null)
		{
			____rangedCavalry.AI.ResetBehaviorWeights();
			TacticComponent.SetDefaultBehaviorWeights(____rangedCavalry);
			____rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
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
	[HarmonyPatch("GetTacticWeight")]
	private static void PostfixGetAiWeight(TacticFullScaleAttack __instance, ref float __result)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		Team team = ((TacticComponent)__instance).Team;
		if ((int)team.Side == 0 && team.QuerySystem.InfantryRatio > 0.9f)
		{
			__result = 100f;
		}
		if (float.IsNaN(__result))
		{
			__result = 0.01f;
		}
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
			Tactics.ClassifyMountedAgent(agent, mountedSkirmishersList, mountedMeleeList);
		});
		____rightCavalry.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
		{
			Tactics.ClassifyMountedAgent(agent, mountedSkirmishersList, mountedMeleeList);
		});
		int num = 0;
		int num2 = ____leftCavalry.CountOfUnits + ____rightCavalry.CountOfUnits;
		foreach (Agent item in mountedSkirmishersList.ToList())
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
		foreach (Agent item2 in mountedMeleeList.ToList())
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
}
