using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[MBCallback(null, false)]
[HarmonyPatch(typeof(HumanAIComponent))]
internal class AdjustSpeedLimitPatch
{
	[HarmonyPrefix]
	[HarmonyPatch("AdjustSpeedLimit")]
	private static bool AdjustSpeedLimitPrefix(ref HumanAIComponent __instance, ref Agent agent, ref float desiredSpeed, ref bool limitIsMultiplier, ref Agent ___Agent)
	{
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Invalid comparison between Unknown and I4
		if (___Agent != null && ___Agent.IsActive() && agent.Formation != null)
		{
			Formation formation = agent.Formation;
			if (((formation != null) ? formation.QuerySystem : null) != null)
			{
				Formation formation2 = agent.Formation;
				if (((formation2 != null) ? formation2.AI : null) != null)
				{
					if ((agent.Formation.QuerySystem.IsRangedCavalryFormation || agent.Formation.QuerySystem.IsCavalryFormation) && agent.MountAgent != null)
					{
						float mountSpeed = agent.MountAgent.AgentDrivenProperties.MountSpeed;
						___Agent.SetMaximumSpeedLimit(mountSpeed, false);
						agent.MountAgent.SetMaximumSpeedLimit(mountSpeed, false);
						return false;
					}
					Formation formation3 = agent.Formation;
					object obj;
					if (formation3 == null)
					{
						obj = null;
					}
					else
					{
						FormationAI aI = formation3.AI;
						obj = ((aI != null) ? aI.ActiveBehavior : null);
					}
					if (obj == null)
					{
						return true;
					}
					FormationQuerySystem querySystem = agent.Formation.QuerySystem;
					bool flag = querySystem != null && querySystem.UnderRangedAttackRatio >= 0.33f;
					if ((((object)agent.Formation.AI.ActiveBehavior).GetType() == typeof(RBMBehaviorForwardSkirmish) || ((object)agent.Formation.AI.ActiveBehavior).GetType() == typeof(RBMBehaviorInfantryAttackFlank)) && limitIsMultiplier && desiredSpeed < 0.9f)
					{
						desiredSpeed = 0.9f;
					}
					if (((object)agent.Formation.AI.ActiveBehavior).GetType() == typeof(BehaviorProtectFlank) && desiredSpeed < 0.9f)
					{
						desiredSpeed = 0.9f;
					}
					if (((object)agent.Formation.AI.ActiveBehavior).GetType() == typeof(BehaviorAdvance) && limitIsMultiplier && desiredSpeed < 0.6f && flag)
					{
						desiredSpeed = 0.6f;
					}
					if (((object)agent.Formation.AI.ActiveBehavior).GetType() == typeof(BehaviorRegroup) && limitIsMultiplier && desiredSpeed < 0.6f && flag)
					{
						desiredSpeed = 0.6f;
					}
					if (((object)agent.Formation.AI.ActiveBehavior).GetType() == typeof(BehaviorCharge))
					{
						float totalMissionTime = MBCommon.GetTotalMissionTime();
						ArrangementOrder arrangementOrder = agent.Formation.ArrangementOrder;
						if ((int)((ArrangementOrder)(ref arrangementOrder)).OrderType == 17 && !flag)
						{
							if (limitIsMultiplier && desiredSpeed > 0.5f)
							{
								desiredSpeed = 0.5f;
							}
						}
						else if (limitIsMultiplier && desiredSpeed < 0.9f)
						{
							desiredSpeed = 0.9f;
						}
					}
					if (((object)agent.Formation.AI.ActiveBehavior).GetType() == typeof(RBMBehaviorArcherFlank) && limitIsMultiplier && desiredSpeed < 0.9f)
					{
						desiredSpeed = 0.9f;
					}
					if (((object)agent.Formation.AI.ActiveBehavior).GetType() == typeof(RBMBehaviorArcherSkirmish) && limitIsMultiplier && desiredSpeed < 0.9f)
					{
						desiredSpeed = 0.9f;
					}
					return true;
				}
			}
		}
		return true;
	}
}
