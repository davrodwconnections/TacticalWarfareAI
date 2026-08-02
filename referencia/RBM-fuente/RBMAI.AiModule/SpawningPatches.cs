using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.MissionSpawnHandlers;

namespace RBMAI.AiModule;

internal class SpawningPatches
{
	[HarmonyPatch(typeof(Mission))]
	private class SpawnTroopPatch
	{
		public static Vec2 ComputePolygonCentroid(IReadOnlyList<Vec2> vertices)
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			if (vertices == null || vertices.Count < 3)
			{
				throw new ArgumentException("Polygon must have at least 3 vertices.");
			}
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			for (int i = 0; i < vertices.Count; i++)
			{
				Vec2 val = vertices[i];
				Vec2 val2 = vertices[(i + 1) % vertices.Count];
				float num4 = ((Vec2)(ref val)).X * ((Vec2)(ref val2)).Y - ((Vec2)(ref val2)).X * ((Vec2)(ref val)).Y;
				num += num4;
				num2 += (((Vec2)(ref val)).X + ((Vec2)(ref val2)).X) * num4;
				num3 += (((Vec2)(ref val)).Y + ((Vec2)(ref val2)).Y) * num4;
			}
			num *= 0.5f;
			if (Math.Abs(num) < float.Epsilon)
			{
				throw new InvalidOperationException("Degenerate polygon with zero area.");
			}
			num2 /= 6f * num;
			num3 /= 6f * num;
			return new Vec2(num2, num3);
		}

		[HarmonyPrefix]
		[HarmonyPatch("SpawnTroop")]
		private static bool PrefixSpawnTroop(ref Mission __instance, IAgentOriginBase troopOrigin, bool isPlayerSide, bool hasFormation, bool spawnWithHorse, bool isReinforcement, int formationTroopCount, int formationTroopIndex, bool isAlarmed, bool wieldInitialWeapons, ref Vec3? initialPosition, ref Vec2? initialDirection, string specialActionSetSuffix = null)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I4
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			if (Mission.Current != null && (int)Mission.Current.MissionTeamAIType == 1 && isReinforcement && hasFormation)
			{
				BasicCharacterObject troop = troopOrigin.Troop;
				Team agentTeam = Mission.GetAgentTeam(troopOrigin, isPlayerSide);
				Formation val = agentTeam.GetFormation(troop.GetFormationClass());
				if (val.CountOfUnits == 0)
				{
					foreach (Formation item in ((IEnumerable<Formation>)agentTeam.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0))
					{
						if (item.CountOfUnits > 0)
						{
							val = item;
							break;
						}
					}
				}
				if (val.CountOfUnits == 0)
				{
					return true;
				}
				WorldPosition medianPosition = agentTeam.GetMedianPosition(agentTeam.GetAveragePosition());
				MBReadOnlyList<Vec2> val2 = new MBReadOnlyList<Vec2>();
				foreach (var item2 in (List<(string, MBList<Vec2>)>)(object)__instance.DeploymentPlan.GetDeploymentBoundaries(agentTeam))
				{
					foreach (Vec2 item3 in (List<Vec2>)(object)item2.Item2)
					{
						((List<Vec2>)(object)val2).Add(item3);
					}
				}
				Vec2 val3 = ComputePolygonCentroid((IReadOnlyList<Vec2>)val2);
				((WorldPosition)(ref medianPosition)).SetVec2(val3);
				float num = 0f;
				if (Mission.Current.IsPositionInsideAnyBlockerNavMeshFace2D(val3))
				{
					return true;
				}
				WorldPosition alternatePositionForNavmeshlessOrOutOfBoundsPosition = Mission.Current.GetAlternatePositionForNavmeshlessOrOutOfBoundsPosition(agentTeam.GetAveragePosition(), medianPosition, ref num);
				initialPosition = ((WorldPosition)(ref alternatePositionForNavmeshlessOrOutOfBoundsPosition)).GetGroundVec3();
				initialDirection = val3 - val.CurrentPosition;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(SandBoxSiegeMissionSpawnHandler))]
	private class OverrideSandBoxSiegeMissionSpawnHandler
	{
		[HarmonyPrefix]
		[HarmonyPatch("AfterStart")]
		private static bool PrefixAfterStart(ref MapEvent ____mapEvent, ref DefaultBattleMissionAgentSpawnLogic ____missionAgentSpawnLogic)
		{
			if (____mapEvent != null)
			{
				int reinforcementWaveCount = BannerlordConfig.GetReinforcementWaveCount();
				int battleSize = ____missionAgentSpawnLogic.BattleSize;
				int numberOfInvolvedMen = ____mapEvent.GetNumberOfInvolvedMen((BattleSideEnum)0);
				int numberOfInvolvedMen2 = ____mapEvent.GetNumberOfInvolvedMen((BattleSideEnum)1);
				int num = numberOfInvolvedMen;
				int num2 = numberOfInvolvedMen2;
				int num3 = num + num2;
				if (num3 > battleSize)
				{
					float num4 = (float)battleSize / ((float)num * ((float)battleSize * 2f / (float)num3));
					if ((float)num < (float)battleSize / 2f)
					{
						num4 = (float)num3 / (float)battleSize;
					}
					____missionAgentSpawnLogic.SetSpawnHorses((BattleSideEnum)0, false);
					____missionAgentSpawnLogic.SetSpawnHorses((BattleSideEnum)1, false);
					MissionSpawnSettings val = default(MissionSpawnSettings);
					((MissionSpawnSettings)(ref val))._002Ector((InitialSpawnMethod)0, (ReinforcementTimingMethod)0, (ReinforcementSpawnMethod)1, 3f, 0f, 0f, 0.5f, reinforcementWaveCount, 0f, 0f, num4, 0.75f);
					____missionAgentSpawnLogic.InitWithSinglePhase(numberOfInvolvedMen, numberOfInvolvedMen2, num, num2, true, true, ref val);
					return false;
				}
				return true;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(CustomSiegeMissionSpawnHandler))]
	private class OverrideCustomSiegeMissionSpawnHandler
	{
		[HarmonyPrefix]
		[HarmonyPatch("AfterStart")]
		private static bool PrefixAfterStart(ref DefaultBattleMissionAgentSpawnLogic ____missionAgentSpawnLogic, ref CustomBattleCombatant[] ____battleCombatants)
		{
			int battleSize = ____missionAgentSpawnLogic.BattleSize;
			int numberOfHealthyMembers = ____battleCombatants[0].NumberOfHealthyMembers;
			int numberOfHealthyMembers2 = ____battleCombatants[1].NumberOfHealthyMembers;
			int num = numberOfHealthyMembers;
			int num2 = numberOfHealthyMembers2;
			int num3 = num + num2;
			if (num3 > battleSize)
			{
				float num4 = (float)battleSize / ((float)num * ((float)battleSize * 2f / (float)num3));
				if ((float)num < (float)battleSize / 2f)
				{
					num4 = (float)num3 / (float)battleSize;
				}
				____missionAgentSpawnLogic.SetSpawnHorses((BattleSideEnum)0, false);
				____missionAgentSpawnLogic.SetSpawnHorses((BattleSideEnum)1, false);
				MissionSpawnSettings val = default(MissionSpawnSettings);
				((MissionSpawnSettings)(ref val))._002Ector((InitialSpawnMethod)0, (ReinforcementTimingMethod)0, (ReinforcementSpawnMethod)1, 3f, 0f, 0f, 0.5f, 0, 0f, 0f, num4, 0.75f);
				____missionAgentSpawnLogic.InitWithSinglePhase(numberOfHealthyMembers, numberOfHealthyMembers2, num, num2, true, true, ref val);
				return false;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(CustomBattleMissionSpawnHandler))]
	private class OverrideAfterStartCustomBattleMissionSpawnHandler
	{
		[HarmonyPrefix]
		[HarmonyPatch("AfterStart")]
		private static bool PrefixAfterStart(ref DefaultBattleMissionAgentSpawnLogic ____missionAgentSpawnLogic, ref CustomBattleCombatant ____defenderParty, ref CustomBattleCombatant ____attackerParty)
		{
			int battleSize = ____missionAgentSpawnLogic.BattleSize;
			int numberOfHealthyMembers = ____defenderParty.NumberOfHealthyMembers;
			int numberOfHealthyMembers2 = ____attackerParty.NumberOfHealthyMembers;
			int num = numberOfHealthyMembers;
			int num2 = numberOfHealthyMembers2;
			int num3 = num + num2;
			if (num3 > battleSize)
			{
				float num4 = (float)battleSize / ((float)num * ((float)battleSize * 2f / (float)num3));
				if ((float)num < (float)battleSize / 2f)
				{
					num4 = (float)num3 / (float)battleSize;
				}
				____missionAgentSpawnLogic.SetSpawnHorses((BattleSideEnum)0, !Mission.Current.IsSiegeBattle);
				____missionAgentSpawnLogic.SetSpawnHorses((BattleSideEnum)1, !Mission.Current.IsSiegeBattle);
				MissionSpawnSettings val = default(MissionSpawnSettings);
				((MissionSpawnSettings)(ref val))._002Ector((InitialSpawnMethod)0, (ReinforcementTimingMethod)0, (ReinforcementSpawnMethod)1, 3f, 0f, 0f, 0.5f, 0, 0f, 0f, num4, 0.75f);
				____missionAgentSpawnLogic.InitWithSinglePhase(numberOfHealthyMembers, numberOfHealthyMembers2, num, num2, true, true, ref val);
				return false;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(SandBoxBattleMissionSpawnHandler))]
	private class OverrideAfterStartSandBoxBattleMissionSpawnHandler
	{
		[HarmonyPrefix]
		[HarmonyPatch("AfterStart")]
		private static bool PrefixAfterStart(ref DefaultBattleMissionAgentSpawnLogic ____missionAgentSpawnLogic, ref MapEvent ____mapEvent)
		{
			if (____mapEvent != null)
			{
				int reinforcementWaveCount = BannerlordConfig.GetReinforcementWaveCount();
				int battleSize = ____missionAgentSpawnLogic.BattleSize;
				int numberOfInvolvedMen = ____mapEvent.GetNumberOfInvolvedMen((BattleSideEnum)0);
				int numberOfInvolvedMen2 = ____mapEvent.GetNumberOfInvolvedMen((BattleSideEnum)1);
				int num = numberOfInvolvedMen;
				int num2 = numberOfInvolvedMen2;
				int num3 = num + num2;
				if (num3 > battleSize)
				{
					float num4 = (float)battleSize / ((float)num * ((float)battleSize * 2f / (float)num3));
					if ((float)num < (float)battleSize / 2f)
					{
						num4 = (float)num3 / (float)battleSize;
					}
					____missionAgentSpawnLogic.SetSpawnHorses((BattleSideEnum)0, !Mission.Current.IsSiegeBattle);
					____missionAgentSpawnLogic.SetSpawnHorses((BattleSideEnum)1, !Mission.Current.IsSiegeBattle);
					MissionSpawnSettings val = default(MissionSpawnSettings);
					((MissionSpawnSettings)(ref val))._002Ector((InitialSpawnMethod)0, (ReinforcementTimingMethod)0, (ReinforcementSpawnMethod)1, 3f, 0f, 0f, 0.5f, reinforcementWaveCount, 0f, 0f, num4, 0.75f);
					____missionAgentSpawnLogic.InitWithSinglePhase(numberOfInvolvedMen, numberOfInvolvedMen2, num, num2, true, true, ref val);
					return false;
				}
				return true;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(PlayerEncounter))]
	[HarmonyPatch("CheckIfBattleShouldContinueAfterBattleMission")]
	private class SetRoutedPatch
	{
		private static bool Prefix(ref PlayerEncounter __instance, ref MapEvent ____mapEvent, ref CampaignBattleResult ____campaignBattleResult, ref bool __result)
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			if (____mapEvent != null && ____mapEvent.IsFieldBattle && ____campaignBattleResult != null && ____campaignBattleResult.PlayerVictory && ____campaignBattleResult.BattleResolved)
			{
				List<UniqueTroopDescriptor> list = null;
				____mapEvent.GetMapEventSide(____mapEvent.DefeatedSide).GetAllTroops(ref list);
				foreach (UniqueTroopDescriptor item in list)
				{
					UniqueTroopDescriptor current = item;
					if (((UniqueTroopDescriptor)(ref current)).IsValid)
					{
						try
						{
							____mapEvent.GetMapEventSide(____mapEvent.DefeatedSide).OnTroopWounded(current);
						}
						catch (Exception ex)
						{
							ex.ToString();
						}
					}
				}
				__result = false;
				return false;
			}
			return true;
		}
	}
}
