using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RBMConfig;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers.Logic;

namespace RBMAI;

public static class SiegePatches
{
	[HarmonyPatch(typeof(BehaviorAssaultWalls))]
	private class OverrideBehaviorAssaultWalls
	{
		[HarmonyPostfix]
		[HarmonyPatch("OnBehaviorActivatedAux")]
		private static void PostfixOnBehaviorActivatedAux(ref BehaviorShootFromCastleWalls __instance)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderScatter);
			((BehaviorComponent)__instance).Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
		}

		[HarmonyPostfix]
		[HarmonyPatch("CalculateCurrentOrder")]
		private static void PostfixCalculateCurrentOrder(ref BehaviorAssaultWalls __instance, ref MovementOrder ____wallSegmentMoveOrder, ref MovementOrder ____attackEntityOrderOuterGate, ref ArrangementOrder ___CurrentArrangementOrder, ref MovementOrder ____chargeOrder, ref TeamAISiegeComponent ____teamAISiegeComponent, ref MovementOrder ____currentOrder, ref MovementOrder ____attackEntityOrderInnerGate)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			___CurrentArrangementOrder = ArrangementOrder.ArrangementOrderScatter;
		}
	}

	[HarmonyPatch(typeof(BehaviorShootFromCastleWalls))]
	private class OverrideBehaviorShootFromCastleWalls
	{
		[HarmonyPrefix]
		[HarmonyPatch("OnBehaviorActivatedAux")]
		private static bool PrefixOnBehaviorActivatedAux(ref BehaviorShootFromCastleWalls __instance, ref FacingOrder ___CurrentFacingOrder, ref MovementOrder ____currentOrder)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			((BehaviorComponent)__instance).Formation.SetMovementOrder(____currentOrder);
			((BehaviorComponent)__instance).Formation.SetFacingOrder(___CurrentFacingOrder);
			((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderScatter);
			((BehaviorComponent)__instance).Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			((BehaviorComponent)__instance).Formation.SetFormOrder(FormOrder.FormOrderWider, true);
			return false;
		}

		[HarmonyPrefix]
		[HarmonyPatch("TickOccasionally")]
		private static bool PrefixTickOccasionally(ref BehaviorShootFromCastleWalls __instance, ref FacingOrder ___CurrentFacingOrder, ref MovementOrder ____currentOrder, ref TacticalPosition ____tacticalArcherPosition)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			if (((BehaviorComponent)__instance).Formation.ArrangementOrder == ArrangementOrder.ArrangementOrderLine)
			{
				((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderScatter);
			}
			((BehaviorComponent)__instance).Formation.SetMovementOrder(____currentOrder);
			((BehaviorComponent)__instance).Formation.SetFacingOrder(___CurrentFacingOrder);
			if (____tacticalArcherPosition != null)
			{
				((BehaviorComponent)__instance).Formation.SetFormOrder(FormOrder.FormOrderCustom(____tacticalArcherPosition.Width * 5f), true);
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(BehaviorUseSiegeMachines))]
	private class OverrideBehaviorUseSiegeMachines
	{
		[HarmonyPostfix]
		[HarmonyPatch("TickOccasionally")]
		private static void PrefixTickOccasionally(ref BehaviorUseSiegeMachines __instance)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderScatter);
		}
	}

	[HarmonyPatch(typeof(BehaviorWaitForLadders))]
	private class OverrideBehaviorWaitForLadders
	{
		[HarmonyPostfix]
		[HarmonyPatch("TickOccasionally")]
		private static void PrefixTickOccasionally(ref BehaviorWaitForLadders __instance)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderScatter);
		}
	}

	[HarmonyPatch(typeof(SiegeTower))]
	private class OverrideSiegeTower
	{
		[HarmonyPostfix]
		[HarmonyPatch("OnTick")]
		private static void PostfixOnTick(ref List<LadderQueueManager> ____queueManagers)
		{
			if (____queueManagers == null)
			{
				return;
			}
			foreach (LadderQueueManager ____queueManager in ____queueManagers)
			{
				FieldInfo field = typeof(LadderQueueManager).GetField("_agentSpacing", BindingFlags.Instance | BindingFlags.NonPublic);
				field.DeclaringType.GetField("_agentSpacing");
				field.SetValue(____queueManager, 1.5f);
				FieldInfo field2 = typeof(LadderQueueManager).GetField("_queueBeginDistance", BindingFlags.Instance | BindingFlags.NonPublic);
				field2.DeclaringType.GetField("_queueBeginDistance");
				field2.SetValue(____queueManager, 3f);
				FieldInfo field3 = typeof(LadderQueueManager).GetField("_queueRowSize", BindingFlags.Instance | BindingFlags.NonPublic);
				field3.DeclaringType.GetField("_queueRowSize");
				field3.SetValue(____queueManager, 1.5f);
			}
		}
	}

	[HarmonyPatch(typeof(SiegeLadder))]
	private class OverrideSiegeLadder
	{
		[HarmonyPrefix]
		[HarmonyPatch("IsDisabledForBattleSide")]
		private static bool PrefixIsDisabledForBattleSide(BattleSideEnum sideEnum, ref bool __result, LadderQueueManager ____queueManagerForAttackers)
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Invalid comparison between Unknown and I4
			if (____queueManagerForAttackers != null)
			{
				FieldInfo field = typeof(LadderQueueManager).GetField("_agentSpacing", BindingFlags.Instance | BindingFlags.NonPublic);
				field.DeclaringType.GetField("_agentSpacing");
				field.SetValue(____queueManagerForAttackers, 1.5f);
				FieldInfo field2 = typeof(LadderQueueManager).GetField("_queueBeginDistance", BindingFlags.Instance | BindingFlags.NonPublic);
				field2.DeclaringType.GetField("_queueBeginDistance");
				field2.SetValue(____queueManagerForAttackers, 3f);
				FieldInfo field3 = typeof(LadderQueueManager).GetField("_queueRowSize", BindingFlags.Instance | BindingFlags.NonPublic);
				field3.DeclaringType.GetField("_queueRowSize");
				field3.SetValue(____queueManagerForAttackers, 1.5f);
			}
			if ((int)sideEnum == 0)
			{
				__result = true;
				return false;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(AgentMoraleInteractionLogic))]
	private class AgentMoraleInteractionLogicPatch
	{
		[HarmonyPrefix]
		[HarmonyPatch("ApplyMoraleEffectOnAgentIncapacitated")]
		private static bool PrefixAfterStart(Agent affectedAgent, Agent affectorAgent, ref float affectedSideMaxMoraleLoss, ref float affectorSideMoraleMaxGain, ref float effectRadius)
		{
			if (affectedAgent != null && Mission.Current.IsSiegeBattle && affectedAgent.Team.IsDefender)
			{
				if (global::RBMConfig.RBMConfig.keepBattleEnabled && ((List<Agent>)(object)affectedAgent.Team.ActiveAgents).Count < 50)
				{
					float num = ((IEnumerable<Team>)Mission.Current.Teams).Where((Team team) => team.IsDefender).Sum(delegate(Team team)
					{
						float num3 = 0f;
						foreach (Agent item in (List<Agent>)(object)team.ActiveAgents)
						{
							num3 += item.CharacterPowerCached;
						}
						return num3;
					});
					float num2 = ((IEnumerable<Team>)Mission.Current.Teams).Where((Team team) => team.IsAttacker).Sum(delegate(Team team)
					{
						float num3 = 0f;
						foreach (Agent item2 in (List<Agent>)(object)team.ActiveAgents)
						{
							num3 += item2.CharacterPowerCached;
						}
						return num3;
					});
					if (num / num2 < 0.5f)
					{
						affectedSideMaxMoraleLoss *= 2f;
						effectRadius = 500f;
						return true;
					}
				}
				return false;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(TacticDefendCastle))]
	private class StopUsingStrategicAreasPatch
	{
		[HarmonyPrefix]
		[HarmonyPatch("StopUsingStrategicAreas")]
		private static bool Prefix()
		{
			return false;
		}
	}

	[HarmonyPatch(typeof(TacticComponent))]
	private class StopUsingAllMachinesPatch
	{
		[HarmonyPrefix]
		[HarmonyPatch("StopUsingAllMachines")]
		private static bool Prefix()
		{
			return false;
		}
	}

	[HarmonyPatch(typeof(TacticComponent))]
	private class StopUsingAllRangedSiegeWeaponsPatch
	{
		[HarmonyPrefix]
		[HarmonyPatch("StopUsingAllRangedSiegeWeapons")]
		private static bool Prefix()
		{
			return false;
		}
	}
}
