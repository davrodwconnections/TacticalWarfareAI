using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI.AiModule.RbmTactics;

[HarmonyPatch(typeof(TacticDefensiveLine))]
internal class TacticDefensiveLinePatch
{
	[HarmonyPostfix]
	[HarmonyPatch("IsTacticalPositionEligible")]
	private static void PostfixIsTacticalPositionEligible(TacticalPosition tacticalPosition, ref bool __result)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (__result && Mission.Current != null)
		{
			WorldPosition position = tacticalPosition.Position;
			Vec2 asVec = ((WorldPosition)(ref position)).AsVec2;
			Vec2 closestBoundaryPosition = Mission.Current.GetClosestBoundaryPosition(asVec);
			float num = ((Vec2)(ref closestBoundaryPosition)).Distance(asVec);
			if (num <= 100f)
			{
				__result = false;
			}
		}
	}

	[HarmonyPrefix]
	[HarmonyPatch("HasBattleBeenJoined")]
	private static bool PrefixHasBattleBeenJoined(ref Formation ____mainInfantry, ref bool ____hasBattleBeenJoined, ref bool __result)
	{
		__result = Utilities.HasBattleBeenJoined(____mainInfantry, ____hasBattleBeenJoined);
		return false;
	}

	[HarmonyPostfix]
	[HarmonyPatch("Defend")]
	private static void PostfixDefend(ref Formation ____archers, ref Formation ____mainInfantry, ref Formation ____rightCavalry, ref Formation ____leftCavalry, ref Formation ____rangedCavalry)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (____archers != null)
		{
			____archers.AI.SetBehaviorWeight<BehaviorSkirmish>(0f);
			____archers.AI.SetBehaviorWeight<BehaviorSkirmishLine>(0f);
			____archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(1f);
			____archers.AI.SetBehaviorWeight<BehaviorRegroup>(1.25f);
		}
		if (____mainInfantry != null)
		{
			____mainInfantry.AI.SetBehaviorWeight<BehaviorRegroup>(1.75f);
		}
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
	[HarmonyPatch("Engage")]
	private static void PostfixEngage(ref Formation ____archers, ref Formation ____mainInfantry, ref Formation ____rightCavalry, ref Formation ____leftCavalry, ref Formation ____rangedCavalry)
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
			____rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
		}
		Utilities.FixCharge(ref ____mainInfantry);
	}
}
