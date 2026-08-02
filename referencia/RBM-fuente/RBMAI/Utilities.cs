using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using RBMConfig;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace RBMAI;

public static class Utilities
{
	public static float swingSpeedTransfer = 4.5454545f;

	public static float thrustSpeedTransfer = 11.764706f;

	public const float oneHandedPolearmThrustStrength = 2.5f;

	public const float twoHandedPolearmThrustStrength = 5f;

	public static bool IsBannerWeapon(MissionWeapon weapon)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if (((MissionWeapon)(ref weapon)).IsEmpty || ((MissionWeapon)(ref weapon)).CurrentUsageItem == null)
		{
			return false;
		}
		if ((int)((MissionWeapon)(ref weapon)).CurrentUsageItem.WeaponClass == 30)
		{
			return true;
		}
		string itemUsage = ((MissionWeapon)(ref weapon)).CurrentUsageItem.ItemUsage;
		if (itemUsage != null && itemUsage.Contains("banner"))
		{
			return true;
		}
		ItemObject item = ((MissionWeapon)(ref weapon)).Item;
		return item != null && ((MBObjectBase)item).StringId != null && ((MBObjectBase)item).StringId.StartsWith("RYB_");
	}

	public static bool IsBannerBearer(Agent agent)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (agent == null)
		{
			return false;
		}
		return IsBannerWeapon(agent.WieldedOffhandWeapon) || IsBannerWeapon(agent.WieldedWeapon);
	}

	public static float FormationRatioWieldingShockWeapons(Formation formation)
	{
		float num = 0f;
		float countOfAgents = 0f;
		float countOfAgentsWieldingShockWeapons = 0f;
		formation.ApplyActionOnEachUnit((Action<Agent>)delegate(Agent agent)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Invalid comparison between Unknown and I4
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Invalid comparison between Unknown and I4
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Invalid comparison between Unknown and I4
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Invalid comparison between Unknown and I4
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			if (agent.IsActive())
			{
				countOfAgents++;
				MissionWeapon wieldedWeapon = agent.WieldedWeapon;
				if (!((MissionWeapon)(ref wieldedWeapon)).IsEmpty)
				{
					wieldedWeapon = agent.WieldedWeapon;
					if (((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem != null)
					{
						wieldedWeapon = agent.WieldedWeapon;
						if ((int)((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem.WeaponClass != 5)
						{
							wieldedWeapon = agent.WieldedWeapon;
							if ((int)((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem.WeaponClass != 8)
							{
								wieldedWeapon = agent.WieldedWeapon;
								if ((int)((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem.WeaponClass != 3)
								{
									wieldedWeapon = agent.WieldedWeapon;
									if ((int)((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem.WeaponClass == 10)
									{
										wieldedWeapon = agent.WieldedWeapon;
										if (((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem.SwingSpeed != 0)
										{
											countOfAgentsWieldingShockWeapons++;
										}
									}
									return;
								}
							}
						}
						countOfAgentsWieldingShockWeapons++;
					}
				}
			}
		}, (Agent)null);
		return countOfAgentsWieldingShockWeapons / countOfAgents;
	}

	public static float FormationRatioShieldWallEligible(Formation formation)
	{
		float num = 0f;
		float countOfAgents = 0f;
		float countOfAgentsWieldingLargeShield = 0f;
		formation.ApplyActionOnEachUnit((Action<Agent>)delegate(Agent agent)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Invalid comparison between Unknown and I4
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Invalid comparison between Unknown and I4
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			if (agent.IsActive())
			{
				countOfAgents++;
				MissionWeapon val = agent.WieldedOffhandWeapon;
				if (!((MissionWeapon)(ref val)).IsEmpty)
				{
					val = agent.WieldedWeapon;
					if (((MissionWeapon)(ref val)).CurrentUsageItem != null)
					{
						val = agent.WieldedOffhandWeapon;
						if ((int)((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass == 29)
						{
							int num2 = 0;
							for (EquipmentIndex val2 = (EquipmentIndex)0; (int)val2 < 5; val2 = (EquipmentIndex)(val2 + 1))
							{
								if (agent.Equipment != null)
								{
									val = agent.Equipment[val2];
									if (!((MissionWeapon)(ref val)).IsEmpty)
									{
										val = agent.Equipment[val2];
										if (!((MissionWeapon)(ref val)).IsShield())
										{
											int num3 = num2;
											val = agent.Equipment[val2];
											num2 = num3 + ((MissionWeapon)(ref val)).Amount;
										}
									}
								}
							}
							if (num2 <= 1)
							{
								countOfAgentsWieldingLargeShield++;
							}
						}
					}
				}
			}
		}, (Agent)null);
		return countOfAgentsWieldingLargeShield / countOfAgents;
	}

	public static void DecideArrangementOrderForFormation(Formation formation)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		bool flag = FormationRatioWieldingShockWeapons(formation) > 0.5f;
		if (FormationRatioShieldWallEligible(formation) > 0.7f)
		{
			formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderShieldWall);
		}
		else if (flag)
		{
			formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
		}
		else
		{
			formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
		}
	}

	public static bool HasBattleBeenJoined(Formation mainInfantry, bool hasBattleBeenJoined, float battleJoinRange = 75f)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (CheckIfOnlyCavRemaining(mainInfantry))
		{
			return true;
		}
		if (mainInfantry != null)
		{
			if (FormationFightingInMelee(mainInfantry, 0.35f))
			{
				return true;
			}
			if (mainInfantry != null && mainInfantry.CountOfUnits > 0)
			{
				Formation val = FindSignificantEnemy(mainInfantry, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
				if (val != null)
				{
					WorldPosition cachedMedianPosition = mainInfantry.CachedMedianPosition;
					Vec2 asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					cachedMedianPosition = val.CachedMedianPosition;
					float num = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2) + mainInfantry.Depth / 2f + val.Depth / 2f;
					return num <= battleJoinRange + (hasBattleBeenJoined ? 5f : 0f);
				}
			}
		}
		return true;
	}

	public static void FixCharge(ref Formation formation)
	{
		if (formation != null)
		{
			formation.AI.ResetBehaviorWeights();
			formation.AI.SetBehaviorWeight<BehaviorCharge>(1f);
		}
	}

	public static bool CheckIfMountedSkirmishFormation(Formation formation, float desiredRatio)
	{
		if (formation != null && formation.QuerySystem.IsCavalryFormation)
		{
			float ratio = 0f;
			int mountedSkirmishersCount = 0;
			int countedUnits = 0;
			formation.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
			{
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cb: Invalid comparison between Unknown and I4
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_0086: Unknown result type (might be due to invalid IL or missing references)
				//IL_008b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0094: Unknown result type (might be due to invalid IL or missing references)
				//IL_009b: Invalid comparison between Unknown and I4
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
				bool flag = false;
				if (ratio <= desiredRatio && (float)countedUnits / (float)formation.CountOfUnits <= desiredRatio)
				{
					for (EquipmentIndex val = (EquipmentIndex)0; (int)val < 5; val = (EquipmentIndex)(val + 1))
					{
						if (agent.Equipment != null)
						{
							MissionWeapon val2 = agent.Equipment[val];
							if (!((MissionWeapon)(ref val2)).IsEmpty && agent.MountAgent != null)
							{
								val2 = agent.Equipment[val];
								if ((int)((MissionWeapon)(ref val2)).Item.Type == 12)
								{
									val2 = agent.Equipment[val];
									if (((MissionWeapon)(ref val2)).Amount > 0)
									{
										flag = true;
										break;
									}
								}
							}
						}
					}
				}
				if (flag)
				{
					mountedSkirmishersCount++;
				}
				countedUnits++;
				ratio = (float)mountedSkirmishersCount / (float)formation.CountOfUnits;
			});
			if (ratio > desiredRatio)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckIfTwoHandedPolearmInfantry(Agent agent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Invalid comparison between Unknown and I4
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
				if ((int)((MissionWeapon)(ref val2)).Item.PrimaryWeapon.WeaponClass == 10)
				{
					return true;
				}
				val2 = agent.Equipment[val];
				if ((int)((MissionWeapon)(ref val2)).Item.PrimaryWeapon.WeaponClass == 8)
				{
					return true;
				}
				val2 = agent.Equipment[val];
				if ((int)((MissionWeapon)(ref val2)).Item.PrimaryWeapon.WeaponClass == 3)
				{
					return true;
				}
				val2 = agent.Equipment[val];
				if ((int)((MissionWeapon)(ref val2)).Item.PrimaryWeapon.WeaponClass == 5)
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public static int GetHarnessTier(Agent agent)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		int result = 10;
		EquipmentElement val = agent.SpawnEquipment[(EquipmentIndex)11];
		if (agent != null && agent.MountAgent != null && agent.SpawnEquipment != null && ((EquipmentElement)(ref val)).Item != null && ((EquipmentElement)(ref val)).Item.Effectiveness < 50f)
		{
			result = 1;
		}
		return result;
	}

	public unsafe static Agent GetCorrectTarget(Agent agent)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Invalid comparison between Unknown and I4
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		if (agent != null)
		{
			Formation formation = agent.Formation;
			if (formation != null)
			{
				MovementOrder readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)formation.GetReadonlyMovementOrderReference());
				Vec3 position;
				if ((formation.QuerySystem.IsInfantryFormation || formation.QuerySystem.IsRangedFormation) && (int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType == 5)
				{
					List<Formation> list = FindSignificantFormations(formation);
					Formation val = null;
					if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType == 5 && ((MovementOrder)(ref readonlyMovementOrderReference)).TargetFormation != null && !list.Contains(((MovementOrder)(ref readonlyMovementOrderReference)).TargetFormation))
					{
						val = ((MovementOrder)(ref readonlyMovementOrderReference)).TargetFormation;
					}
					if (list.Count > 0 || val != null)
					{
						position = agent.Position;
						return NearestAgentFromMultipleFormations(((Vec3)(ref position)).AsVec2, list, val);
					}
				}
				if (formation.QuerySystem.IsCavalryFormation && (int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType == 5)
				{
					List<Formation> list = FindSignificantFormations(formation);
					Formation val2 = null;
					if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType == 5 && ((MovementOrder)(ref readonlyMovementOrderReference)).TargetFormation != null && !list.Contains(((MovementOrder)(ref readonlyMovementOrderReference)).TargetFormation))
					{
						val2 = ((MovementOrder)(ref readonlyMovementOrderReference)).TargetFormation;
					}
					if (list.Count > 0 || val2 != null)
					{
						position = agent.Position;
						return NearestAgentFromMultipleFormations(((Vec3)(ref position)).AsVec2, list, val2);
					}
				}
			}
		}
		return null;
	}

	public static Agent NearestAgentFromFormation(Vec2 unitPosition, Formation targetFormation)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Agent targetAgent = null;
		float distance = 10000f;
		if (targetFormation != null)
		{
			targetFormation.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				ref Vec2 reference = ref unitPosition;
				WorldPosition worldPosition = agent.GetWorldPosition();
				float num = ((Vec2)(ref reference)).Distance(((WorldPosition)(ref worldPosition)).AsVec2);
				if (num < distance)
				{
					targetAgent = agent;
					distance = num;
				}
			});
		}
		return targetAgent;
	}

	public static Agent NearestAgentFromMultipleFormations(Vec2 unitPosition, List<Formation> formations, Formation priorityFormation = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Agent targetAgent = null;
		float distance = 10000f;
		foreach (Formation item in formations.ToList())
		{
			item.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
			{
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				WorldPosition worldPosition;
				if (agent.IsAIControlled)
				{
					if (!agent.IsRunningAway)
					{
						ref Vec2 reference = ref unitPosition;
						worldPosition = agent.GetWorldPosition();
						float num = ((Vec2)(ref reference)).Distance(((WorldPosition)(ref worldPosition)).AsVec2);
						if (num < distance)
						{
							targetAgent = agent;
							distance = num;
						}
					}
				}
				else
				{
					ref Vec2 reference2 = ref unitPosition;
					worldPosition = agent.GetWorldPosition();
					float num2 = ((Vec2)(ref reference2)).Distance(((WorldPosition)(ref worldPosition)).AsVec2);
					if (num2 < distance)
					{
						targetAgent = agent;
						distance = num2;
					}
				}
			});
		}
		if (priorityFormation != null && distance > 30f)
		{
			distance = 10000f;
			priorityFormation.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				ref Vec2 reference = ref unitPosition;
				WorldPosition worldPosition = agent.GetWorldPosition();
				float num = ((Vec2)(ref reference)).Distance(((WorldPosition)(ref worldPosition)).AsVec2);
				if (num < distance)
				{
					targetAgent = agent;
					distance = num;
				}
			});
		}
		return targetAgent;
	}

	public static Agent NearestEnemyAgent(Agent unit)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Agent targetAgent = null;
		float distance = 10000f;
		WorldPosition worldPosition = unit.GetWorldPosition();
		Vec2 unitPosition = ((WorldPosition)(ref worldPosition)).AsVec2;
		foreach (Team item in ((IEnumerable<Team>)Mission.Current.Teams).ToList())
		{
			if (!item.IsEnemyOf(unit.Formation.Team))
			{
				continue;
			}
			foreach (Formation item2 in ((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList())
			{
				item2.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
				{
					//IL_0008: Unknown result type (might be due to invalid IL or missing references)
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					ref Vec2 reference = ref unitPosition;
					WorldPosition worldPosition2 = agent.GetWorldPosition();
					float num = ((Vec2)(ref reference)).Distance(((WorldPosition)(ref worldPosition2)).AsVec2);
					if (num < distance)
					{
						targetAgent = agent;
						distance = num;
					}
				});
			}
		}
		return targetAgent;
	}

	public static float RatioOfCrossbowmen(Formation formation)
	{
		float result = 0f;
		int crossCount = 0;
		if (formation != null)
		{
			formation.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Invalid comparison between Unknown and I4
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Invalid comparison between Unknown and I4
				bool flag = false;
				for (EquipmentIndex val = (EquipmentIndex)0; (int)val < 5; val = (EquipmentIndex)(val + 1))
				{
					if (agent.Equipment != null)
					{
						MissionWeapon val2 = agent.Equipment[val];
						if (!((MissionWeapon)(ref val2)).IsEmpty)
						{
							val2 = agent.Equipment[val];
							if ((int)((MissionWeapon)(ref val2)).Item.Type == 10)
							{
								flag = true;
								break;
							}
						}
					}
				}
				if (flag)
				{
					crossCount++;
				}
			});
			return (float)crossCount / (float)formation.CountOfUnits;
		}
		return result;
	}

	public static bool IsFormationShooting(Formation formation, float desiredRatio = 0.3f, float lastAttackTimeTreshold = 10f)
	{
		float ratio = 0f;
		int countOfShooting = 0;
		if (formation != null && Mission.Current != null)
		{
			float ratioOfCrossbowmen;
			if (global::RBMConfig.RBMConfig.rbmCombatEnabled)
			{
				ratioOfCrossbowmen = RatioOfCrossbowmen(formation);
			}
			else
			{
				ratioOfCrossbowmen = 0f;
			}
			formation.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
			{
				float totalMissionTime = MBCommon.GetTotalMissionTime();
				if (agent.LastRangedAttackTime > 0f && totalMissionTime > agent.LastRangedAttackTime && totalMissionTime - agent.LastRangedAttackTime < lastAttackTimeTreshold + 20f * ratioOfCrossbowmen)
				{
					int num = countOfShooting;
					countOfShooting = num + 1;
				}
				ratio = (float)countOfShooting / (float)formation.CountOfUnits;
			});
			if (ratio > desiredRatio)
			{
				return true;
			}
		}
		return false;
	}

	public static bool FormationActiveSkirmishersRatio(Formation formation, float desiredRatio)
	{
		float ratio = 0f;
		int countOfSkirmishers = 0;
		if (formation != null && Mission.Current != null)
		{
			formation.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
			{
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e9: Invalid comparison between Unknown and I4
				//IL_007b: Unknown result type (might be due to invalid IL or missing references)
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0082: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
				//IL_009e: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b5: Invalid comparison between Unknown and I4
				//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
				bool flag = false;
				float num = 0f;
				float totalMissionTime = MBCommon.GetTotalMissionTime();
				if (agent.LastRangedAttackTime > 0f && totalMissionTime - agent.LastRangedAttackTime < 6f && totalMissionTime > agent.LastRangedAttackTime && ratio <= desiredRatio && num / (float)formation.CountOfUnits <= desiredRatio)
				{
					for (EquipmentIndex val = (EquipmentIndex)0; (int)val < 5; val = (EquipmentIndex)(val + 1))
					{
						if (agent.Equipment != null)
						{
							MissionWeapon val2 = agent.Equipment[val];
							if (!((MissionWeapon)(ref val2)).IsEmpty)
							{
								val2 = agent.Equipment[val];
								if ((int)((MissionWeapon)(ref val2)).Item.Type == 12)
								{
									val2 = agent.Equipment[val];
									if (((MissionWeapon)(ref val2)).Amount > 1)
									{
										flag = true;
										break;
									}
								}
							}
						}
					}
				}
				if (flag)
				{
					countOfSkirmishers++;
				}
				num += 1f;
				ratio = (float)countOfSkirmishers / (float)formation.CountOfUnits;
			});
			if (ratio > desiredRatio)
			{
				return true;
			}
		}
		return false;
	}

	public static bool FormationFightingInMelee(Formation formation, float desiredRatio)
	{
		float currentTime = MBCommon.GetTotalMissionTime();
		float countedUnits = 0f;
		float ratio = 0f;
		float countOfUnitsFightingInMelee = 0f;
		formation.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
		{
			if (agent != null && ratio <= desiredRatio && countedUnits / (float)formation.CountOfUnits <= desiredRatio)
			{
				float lastMeleeAttackTime = agent.LastMeleeAttackTime;
				float lastMeleeHitTime = agent.LastMeleeHitTime;
				if (currentTime - lastMeleeAttackTime < 6f || currentTime - lastMeleeHitTime < 6f)
				{
					countOfUnitsFightingInMelee++;
				}
				countedUnits++;
			}
		});
		if (countOfUnitsFightingInMelee / (float)formation.CountOfUnits >= desiredRatio)
		{
			return true;
		}
		return false;
	}

	public static List<Formation> FindSignificantFormations(Formation formation, bool includeCavalry = false)
	{
		List<Formation> list = new List<Formation>();
		foreach (Team item in ((IEnumerable<Team>)Mission.Current.Teams).ToList())
		{
			if (!item.IsEnemyOf(formation.Team))
			{
				continue;
			}
			if (((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList().Count == 1)
			{
				list.Add(((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList()[0]);
				return list;
			}
			foreach (Formation item2 in ((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList())
			{
				if (item2.QuerySystem.IsInfantryFormation)
				{
					list.Add(item2);
				}
				if (item2.QuerySystem.IsRangedFormation)
				{
					list.Add(item2);
				}
				if (includeCavalry && (item2.QuerySystem.IsCavalryFormation || item2.QuerySystem.IsRangedCavalryFormation))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public static List<Formation> FindSignificantArcherFormations(Formation formation)
	{
		List<Formation> list = new List<Formation>();
		if (formation != null)
		{
			foreach (Team item in ((IEnumerable<Team>)Mission.Current.Teams).ToList())
			{
				if (!item.IsEnemyOf(formation.Team))
				{
					continue;
				}
				if (((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList().Count == 1)
				{
					list.Add(((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList()[0]);
					return list;
				}
				foreach (Formation item2 in ((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList())
				{
					if (formation != null && item2.CountOfUnits > 0 && item2.QuerySystem.IsRangedFormation)
					{
						list.Add(item2);
					}
				}
			}
		}
		return list;
	}

	public static Formation FindSignificantEnemyToPosition(Formation formation, WorldPosition position, bool includeInfantry, bool includeRanged, bool includeCavalry, bool includeMountedSkirmishers, bool includeHorseArchers, bool withSide, bool unitCountMatters = false, float unitCountModifier = 1f)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		Formation val = null;
		List<Formation> list = new List<Formation>();
		float num = 10000f;
		float num2 = 0.6f;
		List<Formation> list2 = new List<Formation>();
		if (formation != null)
		{
			foreach (Team item in ((IEnumerable<Team>)Mission.Current.Teams).ToList())
			{
				if (!item.IsEnemyOf(formation.Team))
				{
					continue;
				}
				foreach (Formation item2 in ((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList())
				{
					list2.Add(item2);
				}
			}
			if (list2.ToList().Count == 1)
			{
				return list2[0];
			}
			Vec2 asVec;
			WorldPosition cachedMedianPosition;
			foreach (Formation item3 in list2.ToList())
			{
				if (withSide && formation.AI.Side != item3.AI.Side)
				{
					continue;
				}
				if (formation != null && includeInfantry && item3.CountOfUnits > 0 && item3.QuerySystem.IsInfantryFormation)
				{
					asVec = ((WorldPosition)(ref position)).AsVec2;
					cachedMedianPosition = item3.CachedMedianPosition;
					float num3 = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
					if (num3 < num)
					{
						val = item3;
						num = num3;
					}
					float num4 = (float)item3.CountOfUnits * unitCountModifier / (float)formation.CountOfUnits;
					if (unitCountMatters && num4 > num2)
					{
						list.Add(item3);
					}
				}
				if (formation != null && includeRanged && item3.CountOfUnits > 0 && item3.QuerySystem.IsRangedFormation)
				{
					asVec = ((WorldPosition)(ref position)).AsVec2;
					cachedMedianPosition = item3.CachedMedianPosition;
					float num5 = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
					if (num5 < num)
					{
						val = item3;
						num = num5;
					}
					float num6 = (float)item3.CountOfUnits * unitCountModifier / (float)formation.CountOfUnits;
					if (unitCountMatters && num6 > num2)
					{
						list.Add(item3);
					}
				}
			}
			if (unitCountMatters)
			{
				if (list.Count > 0)
				{
					num = 10000f;
					foreach (Formation item4 in list)
					{
						asVec = ((WorldPosition)(ref position)).AsVec2;
						cachedMedianPosition = item4.CachedMedianPosition;
						float num7 = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
						if (num7 < num)
						{
							val = item4;
							num = num7;
						}
					}
				}
				else
				{
					num = 10000f;
					foreach (Formation item5 in list2)
					{
						asVec = ((WorldPosition)(ref position)).AsVec2;
						cachedMedianPosition = item5.CachedMedianPosition;
						float num8 = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
						if (num8 < num)
						{
							val = item5;
							num = num8;
						}
					}
				}
			}
			if (val == null)
			{
				num = 10000f;
				float num9 = 0f;
				foreach (Formation item6 in list2)
				{
					float num10 = (float)item6.CountOfUnits / (float)formation.CountOfUnits;
					cachedMedianPosition = formation.CachedMedianPosition;
					asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					cachedMedianPosition = item6.CachedMedianPosition;
					float num11 = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
					if (num11 < num * num10 * 1.5f)
					{
						val = item6;
						num9 = num10;
						num = num11;
					}
				}
			}
		}
		return val;
	}

	public static Formation FindSignificantEnemy(Formation formation, bool includeInfantry, bool includeRanged, bool includeCavalry, bool includeMountedSkirmishers, bool includeHorseArchers, bool unitCountMatters = true)
	{
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		unitCountMatters = true;
		Formation val = null;
		List<Formation> list = new List<Formation>();
		float num = 10000f;
		float num2 = 0.6f;
		List<Formation> list2 = new List<Formation>();
		if (formation != null)
		{
			foreach (Team item in ((IEnumerable<Team>)Mission.Current.Teams).ToList())
			{
				if (!item.IsEnemyOf(formation.Team))
				{
					continue;
				}
				foreach (Formation item2 in ((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList())
				{
					list2.Add(item2);
				}
			}
			if (list2.ToList().Count == 1)
			{
				return list2[0];
			}
			foreach (Formation item3 in list2.ToList())
			{
				if (formation != null && includeInfantry && item3.CountOfUnits > 0 && item3.QuerySystem.IsInfantryFormation && unitCountMatters)
				{
					list.Add(item3);
				}
				if (formation != null && includeRanged && item3.CountOfUnits > 0 && item3.QuerySystem.IsRangedFormation && unitCountMatters)
				{
					list.Add(item3);
				}
				if (formation != null && includeCavalry && item3.CountOfUnits > 0 && item3.QuerySystem.IsCavalryFormation && !item3.QuerySystem.IsRangedCavalryFormation && unitCountMatters)
				{
					list.Add(item3);
				}
				if (formation != null && includeHorseArchers && item3.CountOfUnits > 0 && item3.QuerySystem.IsRangedCavalryFormation && unitCountMatters)
				{
					list.Add(item3);
				}
			}
			if (unitCountMatters)
			{
				WorldPosition cachedMedianPosition;
				Vec2 asVec;
				if (list.Count > 0)
				{
					float num3 = 10000f;
					foreach (Formation item4 in list)
					{
						bool flag = false;
						if (item4.AI != null)
						{
							flag = item4.AI.IsMainFormation;
						}
						float num4 = formation.CountOfUnits;
						cachedMedianPosition = formation.CachedMedianPosition;
						asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						cachedMedianPosition = item4.CachedMedianPosition;
						float num5 = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
						float num6 = num5 / num4 / (flag ? 1.5f : 1f);
						if (num6 < num3)
						{
							val = item4;
							num3 = num6;
						}
					}
				}
				else
				{
					float num7 = 0f;
					num = 10000f;
					foreach (Formation item5 in list2)
					{
						float num8 = (float)item5.CountOfUnits / (float)formation.CountOfUnits;
						cachedMedianPosition = formation.CachedMedianPosition;
						asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						cachedMedianPosition = item5.CachedMedianPosition;
						float num9 = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
						if (formation != null && includeInfantry && item5.CountOfUnits > 0 && item5.QuerySystem.IsInfantryFormation && num9 < num * num8 * 1.5f)
						{
							val = item5;
							num7 = num8;
							num = num9;
						}
						if (formation != null && includeRanged && item5.CountOfUnits > 0 && item5.QuerySystem.IsRangedFormation && num9 < num * num8 * 1.5f)
						{
							val = item5;
							num = num9;
						}
						if (formation != null && includeCavalry && item5.CountOfUnits > 0 && item5.QuerySystem.IsCavalryFormation && !item5.QuerySystem.IsRangedCavalryFormation && num9 < num * num8 * 1.5f)
						{
							val = item5;
							num = num9;
						}
						if (formation != null && includeHorseArchers && item5.CountOfUnits > 0 && item5.QuerySystem.IsRangedCavalryFormation && num9 < num * num8 * 1.5f)
						{
							val = item5;
							num = num9;
						}
					}
				}
				if (val == null)
				{
					num = 10000f;
					float num10 = 0f;
					foreach (Formation item6 in list2)
					{
						float num11 = (float)item6.CountOfUnits / (float)formation.CountOfUnits;
						cachedMedianPosition = formation.CachedMedianPosition;
						asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						cachedMedianPosition = item6.CachedMedianPosition;
						float num12 = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
						if (num12 < num * num11 * 1.5f)
						{
							val = item6;
							num10 = num11;
							num = num12;
						}
					}
				}
			}
		}
		return val;
	}

	[HandleProcessCorruptedStateExceptions]
	public static bool CheckIfOnlyCavRemaining(Formation formation)
	{
		List<Formation> list = new List<Formation>();
		bool result = true;
		try
		{
			if (formation != null)
			{
				foreach (Team item in ((IEnumerable<Team>)Mission.Current.Teams).ToList())
				{
					if (!item.IsEnemyOf(formation.Team))
					{
						continue;
					}
					foreach (Formation item2 in ((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList())
					{
						list.Add(item2);
					}
				}
				foreach (Formation item3 in list.ToList())
				{
					if (!item3.QuerySystem.IsCavalryFormation && !item3.QuerySystem.IsRangedCavalryFormation)
					{
						result = false;
					}
				}
			}
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	public static Formation FindSignificantAlly(Formation formation, bool includeInfantry, bool includeRanged, bool includeCavalry, bool includeMountedSkirmishers, bool includeHorseArchers, bool unitCountMatters = false)
	{
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		Formation result = null;
		float num = 10000f;
		List<Formation> list = new List<Formation>();
		if (formation != null)
		{
			foreach (Team item in ((IEnumerable<Team>)Mission.Current.Teams).ToList())
			{
				if (item.IsEnemyOf(formation.Team))
				{
					continue;
				}
				if (((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList().Count == 1)
				{
					result = ((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList()[0];
					return result;
				}
				if (unitCountMatters)
				{
					int num2 = -1;
					foreach (Formation item2 in ((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList())
					{
						if (formation != null && includeInfantry && item2.CountOfUnits > 0 && item2.QuerySystem.IsInfantryFormation && item2.CountOfUnits > num2)
						{
							result = item2;
							num2 = item2.CountOfUnits;
						}
						if (formation != null && includeRanged && item2.CountOfUnits > 0 && item2.QuerySystem.IsRangedFormation && item2.CountOfUnits > num2)
						{
							result = item2;
							num2 = item2.CountOfUnits;
						}
						if (formation != null && includeCavalry && item2.CountOfUnits > 0 && item2.QuerySystem.IsCavalryFormation && !item2.QuerySystem.IsRangedCavalryFormation && item2.CountOfUnits > num2)
						{
							result = item2;
							num2 = item2.CountOfUnits;
						}
					}
					continue;
				}
				foreach (Formation item3 in ((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList())
				{
					WorldPosition cachedMedianPosition;
					Vec2 asVec;
					if (formation != null && includeInfantry && item3.CountOfUnits > 0 && item3.QuerySystem.IsInfantryFormation)
					{
						cachedMedianPosition = formation.CachedMedianPosition;
						asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						cachedMedianPosition = item3.CachedMedianPosition;
						float num3 = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
						if (num3 < num)
						{
							result = item3;
							num = num3;
						}
					}
					if (formation != null && includeRanged && item3.CountOfUnits > 0 && item3.QuerySystem.IsRangedFormation)
					{
						cachedMedianPosition = formation.CachedMedianPosition;
						asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						cachedMedianPosition = item3.CachedMedianPosition;
						float num4 = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
						if (num4 < num)
						{
							result = item3;
							num = num4;
						}
					}
					if (formation != null && includeCavalry && item3.CountOfUnits > 0 && item3.QuerySystem.IsCavalryFormation && !item3.QuerySystem.IsRangedCavalryFormation)
					{
						cachedMedianPosition = formation.CachedMedianPosition;
						asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						cachedMedianPosition = item3.CachedMedianPosition;
						float num5 = ((Vec2)(ref asVec)).Distance(((WorldPosition)(ref cachedMedianPosition)).AsVec2);
						if (num5 < num)
						{
							result = item3;
							num = num5;
						}
					}
				}
			}
		}
		return result;
	}

	public static float GetCombatAIDifficultyMultiplier()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected I4, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected I4, but got Unknown
		GameState activeState = Game.Current.GameStateManager.ActiveState;
		MissionState val = (MissionState)(object)((activeState is MissionState) ? activeState : null);
		if (val != null)
		{
			if (!global::RBMConfig.RBMConfig.vanillaCombatAi)
			{
				if (val.MissionName.Equals("EnhancedBattleTestFieldBattle") || val.MissionName.Equals("EnhancedBattleTestSiegeBattle"))
				{
					return 1f;
				}
				Difficulty combatAIDifficulty = CampaignOptions.CombatAIDifficulty;
				Difficulty val2 = combatAIDifficulty;
				return (int)val2 switch
				{
					0 => 0.7f, 
					1 => 0.85f, 
					2 => 1f, 
					_ => 1f, 
				};
			}
			Difficulty combatAIDifficulty2 = CampaignOptions.CombatAIDifficulty;
			Difficulty val3 = combatAIDifficulty2;
			return (int)val3 switch
			{
				0 => 0.1f, 
				1 => 0.32f, 
				2 => 0.96f, 
				_ => 0.5f, 
			};
		}
		return 1f;
	}

	public static float CalculateAILevel(Agent agent, int relevantSkillLevel)
	{
		float combatAIDifficultyMultiplier = GetCombatAIDifficultyMultiplier();
		return MBMath.ClampFloat((float)relevantSkillLevel / 250f * combatAIDifficultyMultiplier, 0f, 1f);
	}

	public static float sign(Vec2 p1, Vec2 p2, Vec2 p3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		return (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
	}

	public static bool PointInTriangle(Vec2 pt, Vec2 v1, Vec2 v2, Vec2 v3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		float num = sign(pt, v1, v2);
		float num2 = sign(pt, v2, v3);
		float num3 = sign(pt, v3, v1);
		bool flag = num < 0f || num2 < 0f || num3 < 0f;
		bool flag2 = num > 0f || num2 > 0f || num3 > 0f;
		return !(flag && flag2);
	}

	public static bool CheckIfSkirmisherAgent(Agent agent, float ammoAmout = 0f)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		BasicCharacterObject character = agent.Character;
		CharacterObject val = (CharacterObject)(object)((character is CharacterObject) ? character : null);
		if (val != null && val.Tier > 3)
		{
			return false;
		}
		for (EquipmentIndex val2 = (EquipmentIndex)0; (int)val2 < 5; val2 = (EquipmentIndex)(val2 + 1))
		{
			if (agent.Equipment == null)
			{
				continue;
			}
			MissionWeapon val3 = agent.Equipment[val2];
			if (((MissionWeapon)(ref val3)).IsEmpty)
			{
				continue;
			}
			val3 = agent.Equipment[val2];
			WeaponStatsData[] weaponStatsData = ((MissionWeapon)(ref val3)).GetWeaponStatsData();
			if (weaponStatsData[0].WeaponClass == 23)
			{
				val3 = agent.Equipment[val2];
				if ((float)((MissionWeapon)(ref val3)).Amount > ammoAmout)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool CheckIfCanBrace(Agent agent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		for (EquipmentIndex val = (EquipmentIndex)0; (int)val < 5; val = (EquipmentIndex)(val + 1))
		{
			if (agent.Equipment == null)
			{
				continue;
			}
			MissionWeapon val2 = agent.Equipment[val];
			if (((MissionWeapon)(ref val2)).IsEmpty)
			{
				continue;
			}
			MissionWeapon val3 = agent.Equipment[val];
			if (((MissionWeapon)(ref val3)).IsEmpty)
			{
				return false;
			}
			foreach (WeaponComponentData item in (List<WeaponComponentData>)(object)((MissionWeapon)(ref val3)).Item.Weapons)
			{
				string weaponDescriptionId = item.WeaponDescriptionId;
				if (weaponDescriptionId != null && weaponDescriptionId.IndexOf("bracing", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public static bool ShouldFormationCopyShieldWall(Formation formation, float haveShieldThreshold = 0.6f)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		int countAll = 0;
		int countHasShield = 0;
		if (formation.Team.HasTeamAi)
		{
			FieldInfo field = typeof(TeamAIComponent).GetField("_currentTactic", BindingFlags.Instance | BindingFlags.NonPublic);
			field.DeclaringType.GetField("_currentTactic");
			TacticComponent val = (TacticComponent)field.GetValue(formation.Team.TeamAI);
			if (val != null && (val is RBMTacticAttackSplitInfantry || val is RBMTacticAttackSplitInfantry))
			{
				return false;
			}
		}
		formation.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
		{
			if (agent != null)
			{
				if (agent.HasShieldCached)
				{
					countHasShield++;
				}
				countAll++;
			}
		});
		if ((float)(countHasShield / countAll) >= haveShieldThreshold)
		{
			return true;
		}
		return false;
	}

	public static IEnumerable<Agent> CountSoldiersInPolygon(Formation formation, Vec2[] polygon)
	{
		List<Agent> enemyAgents = new List<Agent>();
		int result = 0;
		foreach (Team item in ((IEnumerable<Team>)Mission.Current.Teams).ToList())
		{
			if (!item.IsEnemyOf(formation.Team))
			{
				continue;
			}
			foreach (Formation item2 in ((IEnumerable<Formation>)item.FormationsIncludingEmpty).Where((Formation f) => f.CountOfUnits > 0).ToList())
			{
				formation.ApplyActionOnEachUnitViaBackupList((Action<Agent>)delegate(Agent agent)
				{
					//IL_0008: Unknown result type (might be due to invalid IL or missing references)
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					Vec2[] polygon2 = polygon;
					Vec3 position = agent.Position;
					if (IsPointInPolygon(polygon2, ((Vec3)(ref position)).AsVec2))
					{
						result++;
						enemyAgents.Add(agent);
					}
				});
			}
		}
		return enemyAgents;
	}

	public static bool IsPointInPolygon(Vec2[] polygon, Vec2 testPoint)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (polygon.Length < 3)
		{
			return flag;
		}
		Vec2 val = default(Vec2);
		((Vec2)(ref val))._002Ector(((Vec2)(ref polygon[polygon.Length - 1])).X, ((Vec2)(ref polygon[polygon.Length - 1])).Y);
		Vec2 val2 = default(Vec2);
		for (int i = 0; i < polygon.Length; i++)
		{
			((Vec2)(ref val2))._002Ector(((Vec2)(ref polygon[i])).X, ((Vec2)(ref polygon[i])).Y);
			Vec2 val3;
			Vec2 val4;
			if (((Vec2)(ref val2)).X > ((Vec2)(ref val)).X)
			{
				val3 = val;
				val4 = val2;
			}
			else
			{
				val3 = val2;
				val4 = val;
			}
			if (((Vec2)(ref val2)).X < ((Vec2)(ref testPoint)).X == ((Vec2)(ref testPoint)).X <= ((Vec2)(ref val)).X && (((Vec2)(ref testPoint)).Y - (float)(long)((Vec2)(ref val3)).Y) * (((Vec2)(ref val4)).X - ((Vec2)(ref val3)).X) < (((Vec2)(ref val4)).Y - (float)(long)((Vec2)(ref val3)).Y) * (((Vec2)(ref testPoint)).X - ((Vec2)(ref val3)).X))
			{
				flag = !flag;
			}
			val = val2;
		}
		return flag;
	}

	public static float GetPowerOfAgentsSum(IEnumerable<Agent> agents)
	{
		float num = 0f;
		foreach (Agent agent in agents)
		{
			num += (float)MBMath.ClampInt((int)Math.Floor(agent.CharacterPowerCached * 65f), 75, 200);
		}
		return num;
	}

	public static string GetSiegeArcherPointsPath()
	{
		return BasePath.Name + "Modules/RBM/ModuleData/scene_positions/";
	}

	private static float GetPowerOriginal(int tier, bool isHero = false, bool isMounted = false)
	{
		return (float)((2 + tier) * (8 + tier)) * 0.02f * (isHero ? 1.5f : (isMounted ? 1.2f : 1f));
	}

	public static bool HitWithWeaponBladeTip(in AttackCollisionData collisionData, in MissionWeapon attackerWeapon)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		MissionWeapon val = attackerWeapon;
		WeaponComponentData currentUsageItem = ((MissionWeapon)(ref val)).CurrentUsageItem;
		if (currentUsageItem != null)
		{
			val = attackerWeapon;
			WeaponClass weaponClass = ((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass;
			AttackCollisionData val2 = collisionData;
			if (((AttackCollisionData)(ref val2)).CollisionDistanceOnWeapon > currentUsageItem.GetRealWeaponLength() * 0.95f)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public static bool HitWithWeaponBlade(in AttackCollisionData collisionData, in MissionWeapon attackerWeapon)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		MissionWeapon val = attackerWeapon;
		WeaponComponentData currentUsageItem = ((MissionWeapon)(ref val)).CurrentUsageItem;
		val = attackerWeapon;
		if (((MissionWeapon)(ref val)).Item != null && currentUsageItem != null)
		{
			val = attackerWeapon;
			if (((MissionWeapon)(ref val)).Item.WeaponDesign != (WeaponDesign)null)
			{
				val = attackerWeapon;
				if (((MissionWeapon)(ref val)).Item.WeaponDesign.UsedPieces != null)
				{
					val = attackerWeapon;
					if (((MissionWeapon)(ref val)).Item.WeaponDesign.UsedPieces.Length != 0)
					{
						bool flag = false;
						val = attackerWeapon;
						if (((MissionWeapon)(ref val)).CurrentUsageItem != null)
						{
							val = attackerWeapon;
							WeaponClass weaponClass = ((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass;
							WeaponClass val2 = weaponClass;
							if (val2 - 1 <= 2)
							{
								flag = true;
							}
						}
						val = attackerWeapon;
						float num = ((MissionWeapon)(ref val)).Item.WeaponDesign.UsedPieces[0].ScaledBladeLength + (flag ? 0f : 0.15f);
						float realWeaponLength = currentUsageItem.GetRealWeaponLength();
						AttackCollisionData val3 = collisionData;
						if (((AttackCollisionData)(ref val3)).CollisionDistanceOnWeapon < realWeaponLength - num)
						{
							return false;
						}
						return true;
					}
				}
			}
		}
		return true;
	}

	public static float GetComHitModifier(in AttackCollisionData collisionData, in MissionWeapon attackerWeapon)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected I4, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		MissionWeapon val = attackerWeapon;
		WeaponComponentData currentUsageItem = ((MissionWeapon)(ref val)).CurrentUsageItem;
		AttackCollisionData val2 = collisionData;
		if (((AttackCollisionData)(ref val2)).StrikeType == 1)
		{
			val2 = collisionData;
			if ((int)((AttackCollisionData)(ref val2)).CollisionHitResultFlags == 0)
			{
				return 1f;
			}
			return 0.3f;
		}
		float result = 0f;
		val = attackerWeapon;
		if (((MissionWeapon)(ref val)).Item != null && currentUsageItem != null)
		{
			val = attackerWeapon;
			if (((MissionWeapon)(ref val)).Item.WeaponDesign != (WeaponDesign)null)
			{
				val = attackerWeapon;
				if (((MissionWeapon)(ref val)).Item.WeaponDesign.UsedPieces != null)
				{
					val = attackerWeapon;
					if (((MissionWeapon)(ref val)).Item.WeaponDesign.UsedPieces.Length != 0)
					{
						val2 = collisionData;
						float num = MBMath.ClampFloat(((AttackCollisionData)(ref val2)).CollisionDistanceOnWeapon, -0.2f, currentUsageItem.GetRealWeaponLength()) / currentUsageItem.GetRealWeaponLength();
						float num2 = MBMath.ClampFloat(currentUsageItem.CenterOfMass, -0.2f, currentUsageItem.GetRealWeaponLength()) / currentUsageItem.GetRealWeaponLength();
						result = 1f - Math.Abs(num2 - num);
						val = attackerWeapon;
						if (((MissionWeapon)(ref val)).CurrentUsageItem != null)
						{
							val = attackerWeapon;
							WeaponClass weaponClass = ((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass;
							WeaponClass val3 = weaponClass;
							switch (val3 - 1)
							{
							case 3:
							case 4:
							case 5:
							case 7:
							case 9:
								val2 = collisionData;
								if (((AttackCollisionData)(ref val2)).StrikeType == 0)
								{
									if (HitWithWeaponBlade(in collisionData, in attackerWeapon))
									{
										return 1f;
									}
									return 0.3f;
								}
								break;
							case 0:
							case 1:
							case 2:
							{
								val = attackerWeapon;
								float num3 = ((MissionWeapon)(ref val)).Item.WeaponDesign.UsedPieces[0].ScaledBladeLength + 0f;
								float realWeaponLength = currentUsageItem.GetRealWeaponLength();
								val2 = collisionData;
								if (((AttackCollisionData)(ref val2)).CollisionDistanceOnWeapon < realWeaponLength - num3)
								{
									return 1f;
								}
								break;
							}
							}
						}
						if (result > 0.66f)
						{
							return 1f;
						}
						if (result > 0.33f)
						{
							return 0.66f;
						}
						return 0.33f;
					}
				}
			}
		}
		return result;
	}

	public static float CalculateSkillModifier(int relevantSkillLevel)
	{
		return MBMath.ClampFloat((float)relevantSkillLevel / 250f, 0f, 1f);
	}

	public static float CalculateSkillModifier(float relevantSkillLevel)
	{
		return MBMath.ClampFloat(relevantSkillLevel / 250f, 0f, 1f);
	}

	public static float GetEffectiveSkillWithDR(int effectiveSkill)
	{
		float num = 0f;
		return 600f / (600f + (float)effectiveSkill) * (float)effectiveSkill;
	}

	public static float CalculateThrustMagnitudeForOneHandedWeapon(float weaponWeight, float effectiveSkill, float thrustSpeed, float exraLinearSpeed, UsageDirection attackDirection)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		float num = 0f;
		bool flag = (int)attackDirection == 0;
		thrustSpeed = (flag ? (thrustSpeed * 1.33f) : thrustSpeed);
		if (thrustSpeed > 9f)
		{
			thrustSpeed = 9f;
		}
		float num2 = thrustSpeed + exraLinearSpeed;
		float num3 = CalculateSkillModifier(effectiveSkill) * 2f;
		float num4 = 0.5f * weaponWeight * (num2 * num2);
		float num5 = (flag ? 1.5f : 2.5f);
		float num6 = weaponWeight + num5 * (1f + num3);
		float num7 = weaponWeight + num5 * (1f + num3);
		float num8 = MathF.Clamp(0.5f * num6 * (thrustSpeed * thrustSpeed) * 1.5f, 0f, 180f);
		float num9 = 0.5f * num7 * (num2 * num2);
		if (num9 > num8)
		{
			num9 = num8;
		}
		num = num9;
		if (num4 > num)
		{
			num = num4;
		}
		if (num > num8)
		{
			num = num8;
		}
		return num * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier;
	}

	public static float CalculateThrustMagnitudeForTwoHandedWeapon(float weaponWeight, float effectiveSkill, float thrustSpeed, float exraLinearSpeed, UsageDirection attackDirection)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		float num = 0f;
		bool flag = (int)attackDirection == 0;
		thrustSpeed = (flag ? (thrustSpeed + 1f) : thrustSpeed);
		if (thrustSpeed > 6f)
		{
			thrustSpeed = 6f;
		}
		float num2 = thrustSpeed + exraLinearSpeed;
		float num3 = CalculateSkillModifier(effectiveSkill) * 2f;
		float num4 = 0.5f * weaponWeight * (num2 * num2);
		float num5 = (flag ? 4f : 5f);
		float num6 = num5 * (1f + num3);
		float num7 = weaponWeight + num5 * (1f + num3);
		float num8 = MathF.Clamp(0.5f * num6 * (thrustSpeed * thrustSpeed) * 1.5f, 0f, 250f);
		float num9 = 0.5f * num7 * (num2 * num2);
		if (num9 > num8)
		{
			num9 = num8;
		}
		num = num9;
		if (num4 > num)
		{
			num = num4;
		}
		if (num > num8)
		{
			num = num8;
		}
		return num * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier;
	}

	private static float WeaponTypeDamage(RBMCombatConfigWeaponType weaponTypeFactors, float magnitude, float armorReduction, DamageTypes damageType, float armorEffectiveness, BasicCharacterObject player, bool isPlayerVictim, float weaponDamageFactor, out float penetratedDamage, out float bluntTraumaAfterArmor, float partialPenetrationThreshold = 2f)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected O, but got Unknown
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Expected O, but got Unknown
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected O, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected O, but got Unknown
		float num = 0f;
		float num2 = global::RBMConfig.RBMConfig.armorThresholdModifier / weaponDamageFactor;
		switch ((int)damageType)
		{
		case 2:
		{
			penetratedDamage = Math.Max(0f, magnitude - armorEffectiveness * 5f * num2);
			float num8 = 0f;
			if (magnitude > 0f)
			{
				num8 = (magnitude - penetratedDamage) / magnitude;
			}
			num += penetratedDamage;
			float num9 = magnitude * (0.5f * global::RBMConfig.RBMConfig.maceBluntModifier) * num8;
			bluntTraumaAfterArmor = Math.Max(0f, num9 * armorReduction);
			num += bluntTraumaAfterArmor;
			break;
		}
		case 0:
		{
			penetratedDamage = Math.Max(0f, magnitude - armorEffectiveness * weaponTypeFactors.ExtraArmorThresholdFactorCut * num2);
			float num6 = 0f;
			if (magnitude > 0f)
			{
				num6 = (magnitude - penetratedDamage) / magnitude;
			}
			num += penetratedDamage;
			float num7 = magnitude * (weaponTypeFactors.ExtraBluntFactorCut + global::RBMConfig.RBMConfig.bluntTraumaBonus) * num6;
			bluntTraumaAfterArmor = Math.Max(0f, num7 * armorReduction);
			num += bluntTraumaAfterArmor;
			if (!global::RBMConfig.RBMConfig.armorPenetrationMessage)
			{
				break;
			}
			MBTextManager.SetTextVariable("DMG1", (int)bluntTraumaAfterArmor);
			MBTextManager.SetTextVariable("DMG2", (int)penetratedDamage);
			if (player != null)
			{
				if (isPlayerVictim)
				{
					InformationManager.DisplayMessage(new InformationMessage(((object)new TextObject("{=RBM_AI_021}You received {DMG1} blunt trauma, {DMG2} armor penetration damage", (Dictionary<string, object>)null)).ToString()));
				}
				else
				{
					InformationManager.DisplayMessage(new InformationMessage(((object)new TextObject("{=RBM_AI_022}You dealt {DMG1} blunt trauma, {DMG2} armor penetration damage", (Dictionary<string, object>)null)).ToString()));
				}
			}
			break;
		}
		case 1:
		{
			float num3 = Math.Max(0f, magnitude - armorEffectiveness * partialPenetrationThreshold * num2);
			if (num3 > 15f)
			{
				num3 = 15f;
			}
			penetratedDamage = Math.Max(0f, magnitude - armorEffectiveness * weaponTypeFactors.ExtraArmorThresholdFactorPierce * num2) - num3;
			float num4 = 0f;
			if (magnitude > 0f)
			{
				num4 = (magnitude - (penetratedDamage + num3)) / magnitude;
			}
			penetratedDamage += num3;
			num += penetratedDamage;
			float num5 = magnitude * (weaponTypeFactors.ExtraBluntFactorPierce + global::RBMConfig.RBMConfig.bluntTraumaBonus) * num4;
			bluntTraumaAfterArmor = Math.Max(0f, num5 * armorReduction);
			num += bluntTraumaAfterArmor;
			if (!global::RBMConfig.RBMConfig.armorPenetrationMessage)
			{
				break;
			}
			MBTextManager.SetTextVariable("DMG1", (int)bluntTraumaAfterArmor);
			MBTextManager.SetTextVariable("DMG2", (int)penetratedDamage);
			if (player != null)
			{
				if (isPlayerVictim)
				{
					InformationManager.DisplayMessage(new InformationMessage(((object)new TextObject("{=RBM_AI_021}You received {DMG1} blunt trauma, {DMG2} armor penetration damage", (Dictionary<string, object>)null)).ToString()));
				}
				else
				{
					InformationManager.DisplayMessage(new InformationMessage(((object)new TextObject("{=RBM_AI_022}You dealt {DMG1} blunt trauma, {DMG2} armor penetration damage", (Dictionary<string, object>)null)).ToString()));
				}
			}
			break;
		}
		default:
			penetratedDamage = 0f;
			bluntTraumaAfterArmor = 0f;
			num = 0f;
			break;
		}
		return num;
	}

	public static float RBMComputeDamage(string weaponType, DamageTypes damageType, float magnitude, float armorEffectiveness, float absorbedDamageRatio, out float penetratedDamage, out float bluntTraumaAfterArmor, float weaponDamageFactor = 1f, BasicCharacterObject player = null, bool isPlayerVictim = false)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		float armorReduction = 100f / (100f + armorEffectiveness * global::RBMConfig.RBMConfig.armorMultiplier);
		float magnitude2;
		float magnitude3;
		float magnitude4;
		float magnitude5;
		if ((int)damageType == 1)
		{
			magnitude2 = magnitude * global::RBMConfig.RBMConfig.OneHandedThrustDamageBonus;
			magnitude3 = magnitude * 1f * global::RBMConfig.RBMConfig.TwoHandedThrustDamageBonus;
			magnitude4 = magnitude * 1f * global::RBMConfig.RBMConfig.OneHandedThrustDamageBonus;
			magnitude5 = magnitude * 1f * global::RBMConfig.RBMConfig.TwoHandedThrustDamageBonus;
		}
		else if ((int)damageType == 0)
		{
			magnitude2 = magnitude;
			magnitude3 = magnitude;
			magnitude4 = magnitude * 1f;
			magnitude5 = magnitude * 1f;
		}
		else
		{
			magnitude2 = magnitude;
			magnitude3 = magnitude;
			magnitude4 = magnitude;
			magnitude5 = magnitude;
		}
		switch (weaponType)
		{
		case "Dagger":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude4, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "ThrowingKnife":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude4, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "OneHandedSword":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude4, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "TwoHandedSword":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude5, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "OneHandedAxe":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "OneHandedBastardAxe":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "TwoHandedAxe":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "OneHandedPolearm":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude2, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "TwoHandedPolearm":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude3, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "Mace":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude2, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor, 0f);
			break;
		case "TwoHandedMace":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude3, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "Arrow":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor, 0f);
			break;
		case "Bolt":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor, 0f);
			break;
		case "Javelin":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude2, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "ThrowingAxe":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude2, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		case "SlingStone":
			num = WeaponTypeDamage(global::RBMConfig.RBMConfig.getWeaponTypeFactors(weaponType), magnitude, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor, 0f);
			break;
		default:
		{
			RBMCombatConfigWeaponType weaponTypeFactors = new RBMCombatConfigWeaponType("default", 1f, 1f, 1f, 1f, 1f, 1f);
			num = WeaponTypeDamage(weaponTypeFactors, magnitude, armorReduction, damageType, armorEffectiveness, player, isPlayerVictim, weaponDamageFactor, out penetratedDamage, out bluntTraumaAfterArmor);
			break;
		}
		}
		return num * absorbedDamageRatio;
	}

	public static float GetSkillBasedDamage(float magnitude, bool isPassiveUsage, string weaponType, DamageTypes damageType, float effectiveSkill, float skillModifier, StrikeType strikeType, float weaponWeight)
	{
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Invalid comparison between Unknown and I4
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Invalid comparison between Unknown and I4
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Invalid comparison between Unknown and I4
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Invalid comparison between Unknown and I4
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Invalid comparison between Unknown and I4
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Invalid comparison between Unknown and I4
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Invalid comparison between Unknown and I4
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Invalid comparison between Unknown and I4
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Invalid comparison between Unknown and I4
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Invalid comparison between Unknown and I4
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Invalid comparison between Unknown and I4
		//IL_09ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ad: Invalid comparison between Unknown and I4
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Invalid comparison between Unknown and I4
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Invalid comparison between Unknown and I4
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a02: Invalid comparison between Unknown and I4
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Invalid comparison between Unknown and I4
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0add: Invalid comparison between Unknown and I4
		float num = 0f;
		float num2 = 0f;
		float num3 = 1f;
		switch (weaponType)
		{
		case "Dagger":
		case "OneHandedSword":
		case "ThrowingKnife":
			if ((int)damageType != 0)
			{
				num = (((int)damageType == 2) ? (MBMath.ClampFloat(magnitude + effectiveSkill * 0.075f, 15f * (1f + skillModifier), 20f * (1f + 2f * skillModifier)) * 4f * 0.4f) : (((int)strikeType != 0) ? magnitude : (MBMath.ClampFloat(magnitude + effectiveSkill * 0.133f, 5f * (1f + skillModifier), 15f * (1f + 2f * skillModifier)) * 4f * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier)));
			}
			else
			{
				float num35 = magnitude + effectiveSkill * 0.133f;
				float num36 = 5f * (1f + skillModifier);
				float num37 = 15f * (1f + 2f * skillModifier);
				num = MBMath.ClampFloat(num35, num36, num37) * 4f;
			}
			if (magnitude > 1f)
			{
				magnitude = num;
			}
			break;
		case "TwoHandedSword":
			if ((int)damageType != 0)
			{
				num = (((int)damageType == 2) ? (MBMath.ClampFloat(magnitude + effectiveSkill * 0.0975f, 20f * (1f + skillModifier), 26f * (1f + 2f * skillModifier)) * 4f * 0.4f) : (((int)strikeType != 0) ? magnitude : (MBMath.ClampFloat(magnitude + effectiveSkill * 0.133f, 12f * (1f + skillModifier), 20f * (1f + 2f * skillModifier)) * 4f * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier)));
			}
			else
			{
				float num19 = magnitude + effectiveSkill * 0.173f;
				float num20 = 12f * (1f + skillModifier);
				float num21 = 20f * (1f + 2f * skillModifier);
				num = MBMath.ClampFloat(num19, num20, num21) * 4f;
			}
			if (magnitude > 1f)
			{
				magnitude = num;
			}
			break;
		case "OneHandedAxe":
		case "ThrowingAxe":
		{
			float num29 = magnitude + effectiveSkill * 0.1f;
			float num30 = 10f * (1f + skillModifier);
			float num31 = 18f * (1f + 2f * skillModifier);
			num = MBMath.ClampFloat(num29, num30, num31) * 4f;
			if ((int)damageType == 2)
			{
				num = MBMath.ClampFloat(magnitude + effectiveSkill * 0.075f, 15f * (1f + skillModifier), 20f * (1f + 2f * skillModifier)) * 4f * 0.3f;
			}
			if (magnitude > 1f)
			{
				magnitude = num;
			}
			break;
		}
		case "OneHandedBastardAxe":
			num = MBMath.ClampFloat(magnitude + effectiveSkill * 0.115f, 12f * (1f + skillModifier), 20f * (1f + 2f * skillModifier)) * 4f;
			if ((int)damageType == 2)
			{
				num = MBMath.ClampFloat(magnitude + effectiveSkill * 0.08625f, 20f * (1f + skillModifier), 26f * (1f + 2f * skillModifier)) * 4f * 0.3f;
			}
			if (magnitude > 1f)
			{
				magnitude = num;
			}
			break;
		case "TwoHandedAxe":
		{
			float num13 = magnitude + effectiveSkill * 0.13f;
			float num14 = 15f * (1f + skillModifier);
			float num15 = 24f * (1f + 2f * skillModifier);
			num = MBMath.ClampFloat(num13, num14, num15) * 4f;
			if ((int)damageType == 2)
			{
				num = MBMath.ClampFloat(magnitude + effectiveSkill * 0.0975f, 20f * (1f + skillModifier), 26f * (1f + 2f * skillModifier)) * 4f * 0.3f;
			}
			if (magnitude > 1f)
			{
				magnitude = num;
			}
			break;
		}
		case "Mace":
			if ((int)damageType == 1)
			{
				num = magnitude;
			}
			else
			{
				float num16 = magnitude + effectiveSkill * 0.075f;
				float num17 = 10f * (1f + skillModifier);
				float num18 = 15f * (1f + 2f * skillModifier);
				num = MBMath.ClampFloat(num16, num17, num18) * 4f;
			}
			if (magnitude > 1f)
			{
				magnitude = num;
			}
			break;
		case "unarmedAttack":
		{
			float num32 = magnitude + effectiveSkill * 0.2f;
			float num33 = 5f * (1f + skillModifier);
			float num34 = 10f * (1f + 2f * skillModifier);
			num = MBMath.ClampFloat(num32, num33, num34) * 2.5f;
			magnitude = num;
			break;
		}
		case "TwoHandedMace":
			num = (((int)damageType != 1) ? (MBMath.ClampFloat(magnitude + effectiveSkill * 0.0975f, 20f * (1f + skillModifier), 26f * (1f + 2f * skillModifier)) * 4f) : ((magnitude * 0.2f + 40f * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier + effectiveSkill * 0.4f * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier) * 1.3f));
			if (magnitude > 1f)
			{
				magnitude = num;
			}
			break;
		case "OneHandedPolearm":
			if ((int)damageType == 0)
			{
				num = MBMath.ClampFloat(magnitude + effectiveSkill * 0.1f, 15f * (1f + skillModifier), 24f * (1f + 2f * skillModifier)) * 4f;
			}
			else if ((int)damageType == 2 && !isPassiveUsage)
			{
				num = MBMath.ClampFloat(magnitude + effectiveSkill * 0.075f, 15f * (1f + skillModifier), 20f * (1f + 2f * skillModifier)) * 4f * 0.3f;
			}
			else if (isPassiveUsage)
			{
				float num22 = 0.5f + effectiveSkill * 0.02f;
				float num23 = 150f + effectiveSkill * 1.5f;
				if (weaponWeight < 2.1f)
				{
					num2 += 0.5f;
					num3 *= 1f;
				}
				float num24 = magnitude * num3 / weaponWeight;
				float num25 = num24 * (weaponWeight + num22 + num2);
				float num26 = magnitude * num3 / weaponWeight * global::RBMConfig.RBMConfig.OneHandedThrustDamageBonus;
				float num27 = num24 * (weaponWeight + num22 + num2) * global::RBMConfig.RBMConfig.OneHandedThrustDamageBonus;
				magnitude = num25;
				if ((int)damageType == 2)
				{
					magnitude = num27;
					if (num27 > num23 && num26 * (weaponWeight + num2) < num23)
					{
						magnitude = num23;
					}
					if (num26 * (weaponWeight + num2) >= num23)
					{
						magnitude = num26 * (weaponWeight + num2);
					}
					if (magnitude > 260f)
					{
						magnitude = 260f;
					}
					magnitude *= 1f;
				}
				else
				{
					if (num25 > num23 * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier && num24 * (weaponWeight + num2) < num23 * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier)
					{
						magnitude = num23 * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier;
					}
					if (num24 * (weaponWeight + num2) >= num23 * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier)
					{
						magnitude = num24 * (weaponWeight + num2);
					}
					if (magnitude > 430f * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier)
					{
						magnitude = 430f * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier;
					}
				}
			}
			else
			{
				float num28 = (float)Math.Sqrt(magnitude * 2f / 8f);
				num = magnitude;
			}
			if (magnitude > 0.15f && !isPassiveUsage)
			{
				magnitude = num;
			}
			break;
		case "TwoHandedPolearm":
			if ((int)damageType == 0)
			{
				float num4 = magnitude + effectiveSkill * 0.1495f;
				float num5 = 18f * (1f + skillModifier);
				float num6 = 28f * (1f + 2f * skillModifier);
				num = MBMath.ClampFloat(num4, num5, num6) * 4f;
			}
			else if ((int)damageType == 2 && !isPassiveUsage)
			{
				num = MBMath.ClampFloat(magnitude + effectiveSkill * 0.0975f, 20f * (1f + skillModifier), 26f * (1f + 2f * skillModifier)) * 4f * 0.3f;
			}
			else if (isPassiveUsage)
			{
				float num7 = 0.5f + effectiveSkill * 0.02f;
				float num8 = 150f + effectiveSkill * 1.5f;
				if (weaponWeight < 2.1f)
				{
					num2 += 0.5f;
					num3 *= 1f;
				}
				float num9 = magnitude * num3 / weaponWeight;
				float num10 = num9 * (weaponWeight + num7 + num2);
				float num11 = magnitude * num3 / weaponWeight * global::RBMConfig.RBMConfig.OneHandedThrustDamageBonus;
				float num12 = num9 * (weaponWeight + num7 + num2) * global::RBMConfig.RBMConfig.OneHandedThrustDamageBonus;
				magnitude = num10;
				if ((int)damageType == 2)
				{
					magnitude = num12;
					if (num12 > num8 && num11 * (weaponWeight + num2) < num8)
					{
						magnitude = num8;
					}
					if (num11 * (weaponWeight + num2) >= num8)
					{
						magnitude = num11 * (weaponWeight + num2);
					}
					if (magnitude > 260f)
					{
						magnitude = 260f;
					}
					magnitude *= 1f;
				}
				else
				{
					if (num10 > num8 * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier && num9 * (weaponWeight + num2) < num8 * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier)
					{
						magnitude = num8 * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier;
					}
					if (num9 * (weaponWeight + num2) >= num8 * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier)
					{
						magnitude = num9 * (weaponWeight + num2);
					}
					if (magnitude > 430f * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier)
					{
						magnitude = 430f * global::RBMConfig.RBMConfig.ThrustMagnitudeModifier;
					}
				}
			}
			else
			{
				num = magnitude;
			}
			if (magnitude > 0.15f && !isPassiveUsage)
			{
				magnitude = num;
			}
			break;
		}
		return magnitude;
	}

	public static ArmorMaterialTypes getArmArmorMaterial(Agent agent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		ArmorMaterialTypes result = (ArmorMaterialTypes)0;
		for (EquipmentIndex val = (EquipmentIndex)5; (int)val < 10; val = (EquipmentIndex)(val + 1))
		{
			EquipmentElement val2 = agent.SpawnEquipment[val];
			if (((EquipmentElement)(ref val2)).Item != null && (int)((EquipmentElement)(ref val2)).Item.ItemType == 17 && ((EquipmentElement)(ref val2)).Item.ArmorComponent != null)
			{
				return ((EquipmentElement)(ref val2)).Item.ArmorComponent.MaterialType;
			}
		}
		return result;
	}

	public static float getGauntletWeight(Agent agent)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		float result = 0f;
		for (EquipmentIndex val = (EquipmentIndex)5; (int)val < 10; val = (EquipmentIndex)(val + 1))
		{
			EquipmentElement val2 = agent.SpawnEquipment[val];
			if (((EquipmentElement)(ref val2)).Item != null && (int)((EquipmentElement)(ref val2)).Item.ItemType == 17 && ((EquipmentElement)(ref val2)).Item.ArmorComponent != null)
			{
				return ((EquipmentElement)(ref val2)).Item.Weight / 2f;
			}
		}
		return result;
	}

	public static void CalculateVisualSpeeds(EquipmentElement weapon, int weaponUsageIndex, float effectiveSkillDR, out int swingSpeedReal, out int thrustSpeedReal, out int handlingReal)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected I4, but got Unknown
		swingSpeedReal = -1;
		thrustSpeedReal = -1;
		handlingReal = -1;
		if (!((EquipmentElement)(ref weapon)).IsEmpty && ((EquipmentElement)(ref weapon)).Item != null && ((EquipmentElement)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex) != null)
		{
			int modifiedSwingSpeedForUsage = ((EquipmentElement)(ref weapon)).GetModifiedSwingSpeedForUsage(weaponUsageIndex);
			int modifiedHandlingForUsage = ((EquipmentElement)(ref weapon)).GetModifiedHandlingForUsage(weaponUsageIndex);
			WeaponClass weaponClass = ((EquipmentElement)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).WeaponClass;
			WeaponClass val = weaponClass;
			switch (val - 1)
			{
			case 3:
			case 5:
			case 7:
			case 8:
			case 10:
			{
				float num10 = 1f + effectiveSkillDR / 1000f;
				float num11 = 1f + effectiveSkillDR / 1000f;
				float num12 = 1f + effectiveSkillDR / 700f;
				swingSpeedReal = MathF.Ceiling((float)modifiedSwingSpeedForUsage * 0.83f * num10);
				thrustSpeedReal = MathF.Floor(CalculateThrustSpeed(((EquipmentElement)(ref weapon)).Weight, ((EquipmentElement)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).TotalInertia, ((EquipmentElement)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).CenterOfMass) * thrustSpeedTransfer);
				thrustSpeedReal = MathF.Ceiling((float)thrustSpeedReal * 1.1f * num11);
				handlingReal = MathF.Ceiling((float)modifiedHandlingForUsage * 0.83f * num12);
				break;
			}
			case 9:
			{
				float num7 = 1f + effectiveSkillDR / 1000f;
				float num8 = 1f + effectiveSkillDR / 1000f;
				float num9 = 1f + effectiveSkillDR / 700f;
				swingSpeedReal = MathF.Ceiling((float)modifiedSwingSpeedForUsage * 0.83f * num7);
				thrustSpeedReal = MathF.Floor(CalculateThrustSpeed(((EquipmentElement)(ref weapon)).Weight, ((EquipmentElement)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).TotalInertia, ((EquipmentElement)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).CenterOfMass) * thrustSpeedTransfer);
				thrustSpeedReal = MathF.Ceiling((float)thrustSpeedReal * 1.05f * num8);
				handlingReal = MathF.Ceiling((float)modifiedHandlingForUsage * 5f * num9);
				break;
			}
			case 4:
			{
				float num4 = 1f + effectiveSkillDR / 800f;
				float num5 = 1f + effectiveSkillDR / 1000f;
				float num6 = 1f + effectiveSkillDR / 700f;
				swingSpeedReal = MathF.Ceiling((float)modifiedSwingSpeedForUsage * 0.75f * num4);
				thrustSpeedReal = MathF.Ceiling((float)((EquipmentElement)(ref weapon)).GetModifiedThrustSpeedForUsage(weaponUsageIndex) * 0.9f * num5);
				handlingReal = MathF.Ceiling((float)modifiedHandlingForUsage * 0.83f * num6);
				break;
			}
			case 0:
			case 1:
			case 2:
			{
				float num = 1f + effectiveSkillDR / 800f;
				float num2 = 1f + effectiveSkillDR / 800f;
				float num3 = 1f + effectiveSkillDR / 800f;
				swingSpeedReal = MathF.Ceiling((float)modifiedSwingSpeedForUsage * 0.83f * num);
				thrustSpeedReal = MathF.Floor(CalculateThrustSpeed(((EquipmentElement)(ref weapon)).Weight, ((EquipmentElement)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).TotalInertia, ((EquipmentElement)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).CenterOfMass) * thrustSpeedTransfer);
				thrustSpeedReal = MathF.Ceiling((float)thrustSpeedReal * 1.15f * num2);
				handlingReal = MathF.Ceiling((float)modifiedHandlingForUsage * 0.9f * num3);
				break;
			}
			case 6:
				break;
			}
		}
	}

	public static void CalculateVisualSpeeds(MissionWeapon weapon, int weaponUsageIndex, float effectiveSkillDR, out int swingSpeedReal, out int thrustSpeedReal, out int handlingReal)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected I4, but got Unknown
		swingSpeedReal = -1;
		thrustSpeedReal = -1;
		handlingReal = -1;
		if (!((MissionWeapon)(ref weapon)).IsEmpty && ((MissionWeapon)(ref weapon)).Item != null && ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex) != null)
		{
			int modifiedSwingSpeedForCurrentUsage = ((MissionWeapon)(ref weapon)).GetModifiedSwingSpeedForCurrentUsage();
			int modifiedHandlingForCurrentUsage = ((MissionWeapon)(ref weapon)).GetModifiedHandlingForCurrentUsage();
			WeaponClass weaponClass = ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).WeaponClass;
			WeaponClass val = weaponClass;
			switch (val - 1)
			{
			case 3:
			case 5:
			case 7:
			case 8:
			case 10:
			{
				float num10 = 1f + effectiveSkillDR / 1000f;
				float num11 = 1f + effectiveSkillDR / 1000f;
				float num12 = 1f + effectiveSkillDR / 700f;
				swingSpeedReal = MathF.Ceiling((float)modifiedSwingSpeedForCurrentUsage * 0.83f * num10);
				thrustSpeedReal = MathF.Floor(CalculateThrustSpeed(((MissionWeapon)(ref weapon)).GetWeight(), ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).TotalInertia, ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).CenterOfMass) * thrustSpeedTransfer);
				thrustSpeedReal = MathF.Ceiling((float)thrustSpeedReal * 1.1f * num11);
				handlingReal = MathF.Ceiling((float)modifiedHandlingForCurrentUsage * 0.83f * num12);
				break;
			}
			case 9:
			{
				float num7 = 1f + effectiveSkillDR / 1000f;
				float num8 = 1f + effectiveSkillDR / 1000f;
				float num9 = 1f + effectiveSkillDR / 700f;
				swingSpeedReal = MathF.Ceiling((float)modifiedSwingSpeedForCurrentUsage * 0.83f * num7);
				thrustSpeedReal = MathF.Floor(CalculateThrustSpeed(((MissionWeapon)(ref weapon)).GetWeight(), ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).TotalInertia, ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).CenterOfMass) * thrustSpeedTransfer);
				thrustSpeedReal = MathF.Ceiling((float)thrustSpeedReal * 1.05f * num8);
				handlingReal = MathF.Ceiling((float)modifiedHandlingForCurrentUsage * 5f * num9);
				break;
			}
			case 4:
			{
				float num4 = 1f + effectiveSkillDR / 800f;
				float num5 = 1f + effectiveSkillDR / 1000f;
				float num6 = 1f + effectiveSkillDR / 700f;
				swingSpeedReal = MathF.Ceiling((float)modifiedSwingSpeedForCurrentUsage * 0.75f * num4);
				thrustSpeedReal = MathF.Ceiling((float)((MissionWeapon)(ref weapon)).GetModifiedThrustSpeedForCurrentUsage() * 0.9f * num5);
				handlingReal = MathF.Ceiling((float)modifiedHandlingForCurrentUsage * 0.83f * num6);
				break;
			}
			case 0:
			case 1:
			case 2:
			{
				float num = 1f + effectiveSkillDR / 800f;
				float num2 = 1f + effectiveSkillDR / 800f;
				float num3 = 1f + effectiveSkillDR / 800f;
				swingSpeedReal = MathF.Ceiling((float)modifiedSwingSpeedForCurrentUsage * 0.83f * num);
				thrustSpeedReal = MathF.Floor(CalculateThrustSpeed(((MissionWeapon)(ref weapon)).GetWeight(), ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).TotalInertia, ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).CenterOfMass) * thrustSpeedTransfer);
				thrustSpeedReal = MathF.Ceiling((float)thrustSpeedReal * 1.15f * num2);
				handlingReal = MathF.Ceiling((float)modifiedHandlingForCurrentUsage * 0.9f * num3);
				break;
			}
			case 6:
				break;
			}
		}
	}

	public static float getSwingDamageFactor(WeaponComponentData wcd, ItemModifier itemModifier)
	{
		if (itemModifier == null)
		{
			return wcd.SwingDamageFactor;
		}
		float num = (float)(itemModifier.ModifyDamage(100) - 100) / 100f;
		return wcd.SwingDamageFactor + num;
	}

	public static float getThrustDamageFactor(WeaponComponentData wcd, ItemModifier itemModifier)
	{
		if (itemModifier == null)
		{
			return wcd.ThrustDamageFactor;
		}
		float num = (float)(itemModifier.ModifyDamage(100) - 100) / 100f;
		return wcd.ThrustDamageFactor + num;
	}

	public static void SimulateThrustLayer(double distance, double usablePower, double maxUsableForce, double mass, out double finalSpeed, out double finalTime)
	{
		double num = 0.0;
		double num2 = 0.01;
		double num3 = 0.0;
		while (num < distance)
		{
			double num4 = usablePower / num2;
			if (num4 > maxUsableForce)
			{
				num4 = maxUsableForce;
			}
			double num5 = 0.01 * num4 / mass;
			num2 += num5;
			num += num2 * 0.01;
			num3 += 0.01;
		}
		finalSpeed = num2;
		finalTime = num3;
	}

	public static float CalculateThrustSpeed(float _currentWeaponWeight, float inertia, float com)
	{
		float num = inertia + _currentWeaponWeight * com * com;
		double num2 = 1.8 + (double)_currentWeaponWeight + (double)num * 0.2;
		double usablePower = 170.0;
		double usablePower2 = 90.0;
		double maxUsableForce = 24.0;
		double maxUsableForce2 = 15.0;
		SimulateThrustLayer(0.6, 250.0, 48.0, 4.0 + num2, out var _, out var finalTime);
		SimulateThrustLayer(0.6, usablePower, maxUsableForce, 2.0 + num2, out var _, out var finalTime2);
		SimulateThrustLayer(0.6, usablePower2, maxUsableForce2, 0.5 + num2, out var _, out var finalTime3);
		double num3 = 0.33 * (finalTime + finalTime2 + finalTime3);
		return (float)(3.8500000000000005 / num3);
	}
}
