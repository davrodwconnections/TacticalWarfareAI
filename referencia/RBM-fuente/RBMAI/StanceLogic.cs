using System;
using System.Collections.Generic;
using HarmonyLib;
using JetBrains.Annotations;
using RBMConfig;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace RBMAI;

public class StanceLogic : MissionLogic
{
	[HarmonyPatch(typeof(Mission))]
	[HarmonyPatch("MeleeHitCallback")]
	private class MeleeHitContextPatch
	{
		private static void Prefix()
		{
			_inMeleeHitContext = true;
		}

		private static void Finalizer()
		{
			_inMeleeHitContext = false;
		}
	}

	[HarmonyPatch(typeof(Agent))]
	[HarmonyPatch("EquipItemsFromSpawnEquipment")]
	private class EquipItemsFromSpawnEquipmentPatch
	{
		private static void Prefix(ref Agent __instance)
		{
			if (global::RBMConfig.RBMConfig.postureEnabled && __instance.IsHuman)
			{
				AgentStances.values[__instance] = new Stance();
				Stance stance = AgentStances.values[__instance];
				Stance.InitializeStamina(__instance, ref stance);
			}
		}
	}

	[HarmonyPatch(typeof(Agent))]
	[HarmonyPatch("OnWieldedItemIndexChange")]
	private class OnWieldedItemIndexChangePatch
	{
		private static void Postfix(ref Agent __instance, bool isOffHand, bool isWieldedInstantly, bool isWieldedOnSpawn)
		{
			if (global::RBMConfig.RBMConfig.postureEnabled)
			{
				Stance value = null;
				AgentStances.values.TryGetValue(__instance, out value);
				if (value == null)
				{
					AgentStances.values[__instance] = new Stance();
					value = AgentStances.values[__instance];
					Stance.InitializeStamina(__instance, ref value);
				}
				AgentStances.values.TryGetValue(__instance, out value);
				if (value != null)
				{
					Stance.InitializePosture(__instance, ref value);
				}
			}
		}
	}

	[HarmonyPatch(typeof(MissionState))]
	[HarmonyPatch("LoadMission")]
	public class LoadMissionPatch
	{
		private static void Postfix()
		{
			AgentStances.values.Clear();
			agentsToDropShield.Clear();
			agentsToDropWeapon.Clear();
			agentsToChangeFormation.Clear();
		}
	}

	[HarmonyPatch(typeof(MissionState))]
	[HarmonyPatch("OnDeactivate")]
	public class OnDeactivatePatch
	{
		private static void Postfix()
		{
			AgentStances.values.Clear();
			agentsToDropShield.Clear();
			agentsToDropWeapon.Clear();
			agentsToChangeFormation.Clear();
		}
	}

	[HarmonyPatch(typeof(Mission))]
	[HarmonyPatch("CreateMeleeBlow")]
	private class CreateMeleeBlowPatch
	{
		[HarmonyPatch(typeof(Mission))]
		[HarmonyPatch("OnAgentShootMissile")]
		[UsedImplicitly]
		[MBCallback(null, false)]
		private class OverrideOnAgentShootMissile
		{
			private static void Postfix(ref Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, bool isPrimaryWeaponShot, int forcedMissileIndex, Mission __instance)
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Expected I4, but got Unknown
				//IL_009b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
				//IL_0142: Unknown result type (might be due to invalid IL or missing references)
				if (!global::RBMConfig.RBMConfig.postureEnabled)
				{
					return;
				}
				MissionWeapon val = shooterAgent.Equipment[weaponIndex];
				WeaponClass weaponClass = ((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass;
				Stance value = null;
				AgentStances.values.TryGetValue(shooterAgent, out value);
				if (value != null)
				{
					float currentTime = Mission.Current.CurrentTime;
					float num = 0f;
					WeaponClass val2 = weaponClass;
					WeaponClass val3 = val2;
					switch (val3 - 16)
					{
					case 0:
						num = calculateRangedPostureLoss(35f, 25f, shooterAgent, weaponClass);
						break;
					case 1:
						num = calculateRangedPostureLoss(5f, 5f, shooterAgent, weaponClass);
						break;
					case 7:
						num = calculateRangedPostureLoss(25f, 25f, shooterAgent, weaponClass);
						break;
					case 5:
					case 6:
						num = calculateRangedPostureLoss(25f, 25f, shooterAgent, weaponClass);
						break;
					}
					if (value.posture - num <= 0f)
					{
						value.posture = 0f;
						float resetModifier = 0.5f;
						ResetPostureForAgent(ref value, resetModifier);
					}
					else
					{
						value.posture -= num;
					}
					if (global::RBMConfig.RBMConfig.staminaEnabled)
					{
						float value2 = calculateShootMissileStaminaLoss(shooterAgent, weaponClass);
						value.reduceStamina(value2);
					}
				}
			}
		}

		public static void TryToDropWeapon(Agent victimAgent)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Invalid comparison between Unknown and I4
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Invalid comparison between Unknown and I4
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Invalid comparison between Unknown and I4
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			EquipmentIndex primaryWieldedItemIndex = victimAgent.GetPrimaryWieldedItemIndex();
			if ((int)primaryWieldedItemIndex == -1)
			{
				return;
			}
			int num = 0;
			bool flag = default(bool);
			bool flag2 = default(bool);
			bool flag3 = default(bool);
			bool flag4 = default(bool);
			bool flag5 = default(bool);
			WeaponClass val3 = default(WeaponClass);
			for (EquipmentIndex val = (EquipmentIndex)0; (int)val < 5; val = (EquipmentIndex)(val + 1))
			{
				if (victimAgent.Equipment == null)
				{
					continue;
				}
				MissionWeapon val2 = victimAgent.Equipment[val];
				if (!((MissionWeapon)(ref val2)).IsEmpty)
				{
					val2 = victimAgent.Equipment[val];
					((MissionWeapon)(ref val2)).GatherInformationFromWeapon(ref flag, ref flag2, ref flag3, ref flag4, ref flag5, ref val3);
					if (flag && !flag5)
					{
						num++;
					}
				}
			}
			EquipmentIndex primaryWieldedItemIndex2 = victimAgent.GetPrimaryWieldedItemIndex();
			if ((int)primaryWieldedItemIndex2 != -1 && num > 1 && !agentsToDropWeapon.Contains(victimAgent))
			{
				agentsToDropWeapon.Add(victimAgent);
			}
		}

		public static void handleDefender(Stance stance, Agent victimAgent, Agent attackerAgent, ref AttackCollisionData collisionData, MissionWeapon attackerWeapon, float comHitModifier, ref Blow blow, ref Mission mission, float actionModifier, float staggerActionSpeed, bool dropWeapon, bool dropShield, bool damageShield, bool stagger, bool resetPosture, PostureDamage.MeleeHitType meleeHitType, bool crushThrough, bool isUnarmedAttack)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Expected O, but got Unknown
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Expected O, but got Unknown
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Expected O, but got Unknown
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Expected O, but got Unknown
			if (stance == null)
			{
				return;
			}
			float num = calculateDefenderPostureDamage(victimAgent, attackerAgent, actionModifier, ref collisionData, attackerWeapon, comHitModifier, meleeHitType, isUnarmedAttack);
			if (meleeHitType == PostureDamage.MeleeHitType.AgentHit)
			{
				num = blow.InflictedDamage;
			}
			if (global::RBMConfig.RBMConfig.staminaEnabled)
			{
				float num2 = stance.stamina / stance.maxStamina;
				num *= MBMath.Lerp(1.25f, 1f, num2, 1E-05f);
			}
			float num3 = Math.Abs(stance.posture - num);
			stance.posture = Math.Max(0f, stance.posture - num);
			if (global::RBMConfig.RBMConfig.staminaEnabled)
			{
				int effectiveSkill = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(victimAgent, DefaultSkills.Athletics);
				float num4 = effectiveSkill / 20;
				float num5 = Math.Max(0f, victimAgent.SpawnEquipment.GetTotalWeightOfArmor(true) - num4);
				float num6 = calculateDefenderStaminaLoss(victimAgent, attackerAgent, ref collisionData, meleeHitType, isUnarmedAttack);
				num6 *= 1f + num5 / 50f;
				stance.reduceStamina(num6);
			}
			addPosturedamageVisual(attackerAgent, victimAgent);
			if (!(stance.posture <= 0f))
			{
				return;
			}
			if (num3 >= stance.maxPosture * 0.5f)
			{
				if (dropWeapon)
				{
					TryToDropWeapon(victimAgent);
				}
				if (dropShield)
				{
					TryToDropShield(victimAgent);
				}
			}
			if (crushThrough)
			{
				int num7 = (int)Math.Floor(calculateHealthDamage(attackerWeapon, attackerAgent, victimAgent, num3, blow, isUnarmedAttack));
				makePostureCrashThroughBlow(ref mission, blow, attackerAgent, victimAgent, num7, ref collisionData, in attackerWeapon);
				MBTextManager.SetTextVariable("DMG", num7);
				if (victimAgent.IsPlayerControlled)
				{
					InformationManager.DisplayMessage(new InformationMessage(((object)new TextObject("{=RBM_AI_011}Posture break: Posture depleted, {DMG} damage crushed through", (Dictionary<string, object>)null)).ToString(), Color.FromUint(4282569842u)));
				}
				if (attackerAgent.IsPlayerControlled)
				{
					InformationManager.DisplayMessage(new InformationMessage(((object)new TextObject("{=RBM_AI_012}Enemy Posture break: Posture depleted, {DMG} damage crushed through", (Dictionary<string, object>)null)).ToString(), Color.FromUint(4282569842u)));
				}
			}
			if (stagger)
			{
				forceStaggerAnimation(victimAgent, collisionData, staggerActionSpeed, isAttacker: false);
			}
			if (resetPosture)
			{
				ResetPostureForAgent(ref stance, postureResetModifier);
			}
			if (attackerAgent.IsPlayerControlled)
			{
				HitStopLogic.TriggerPostureBreakHitStop();
			}
		}

		public static void handleAttacker(Stance stance, Agent victimAgent, Agent attackerAgent, ref AttackCollisionData collisionData, MissionWeapon attackerWeapon, float comHitModifier, ref Blow blow, ref Mission mission, float actionModifier, float staggerActionSpeed, bool dropWeapon, bool stagger, bool resetPosture, bool tired, PostureDamage.MeleeHitType meleeHitType, bool isUnarmedAttack)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			if (stance == null)
			{
				return;
			}
			float num = calculateAttackerPostureDamage(victimAgent, attackerAgent, actionModifier, ref collisionData, attackerWeapon, comHitModifier, meleeHitType, isUnarmedAttack);
			if (global::RBMConfig.RBMConfig.staminaEnabled)
			{
				float num2 = stance.stamina / stance.maxStamina;
				num *= MBMath.Lerp(1.25f, 1f, num2, 1E-05f);
			}
			float num3 = Math.Abs(stance.posture - num);
			stance.posture = Math.Max(0f, stance.posture - num);
			if (global::RBMConfig.RBMConfig.staminaEnabled)
			{
				int effectiveSkill = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(attackerAgent, DefaultSkills.Athletics);
				float num4 = effectiveSkill / 20;
				float num5 = Math.Max(0f, attackerAgent.SpawnEquipment.GetTotalWeightOfArmor(true) - num4);
				float num6 = calculateAttackerStaminaLoss(victimAgent, attackerAgent, ref collisionData, meleeHitType, isUnarmedAttack);
				num6 *= 1f + num5 / 50f;
				stance.reduceStamina(num6);
			}
			addPosturedamageVisual(attackerAgent, victimAgent);
			if (!(stance.posture <= 0f))
			{
				return;
			}
			if (num3 >= stance.maxPosture * 0.5f && dropWeapon)
			{
				TryToDropWeapon(attackerAgent);
			}
			if (stagger)
			{
				forceStaggerAnimation(attackerAgent, collisionData, staggerActionSpeed, isAttacker: true);
			}
			if (tired)
			{
				forceTiredAnimation(attackerAgent, collisionData, staggerActionSpeed, isAttacker: false);
			}
			if (resetPosture)
			{
				if (meleeHitType == PostureDamage.MeleeHitType.AgentHit)
				{
					ResetPostureForAgent(ref stance, 0.33f);
				}
				else
				{
					ResetPostureForAgent(ref stance, postureResetModifier);
				}
			}
			if (victimAgent.IsPlayerControlled)
			{
				HitStopLogic.TriggerPostureBreakHitStop();
			}
		}

		public static void handleDefenderChamberBlock(Stance defenderPosture, Agent victimAgent, Agent attackerAgent, ref AttackCollisionData collisionData, MissionWeapon attackerWeapon, float comHitModifier, ref Blow blow, ref Mission mission, PostureDamage.MeleeHitType meleeHitType)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Invalid comparison between Unknown and I4
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected O, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Expected O, but got Unknown
			float actionTypeDamageModifier = 0.25f;
			defenderPosture.posture -= calculateDefenderPostureDamage(victimAgent, attackerAgent, actionTypeDamageModifier, ref collisionData, attackerWeapon, comHitModifier, meleeHitType, isUnarmedAttack: false);
			addPosturedamageVisual(attackerAgent, victimAgent);
			if (!(defenderPosture.posture <= 0f))
			{
				return;
			}
			EquipmentIndex primaryWieldedItemIndex = victimAgent.GetPrimaryWieldedItemIndex();
			if ((int)primaryWieldedItemIndex != -1)
			{
				if (victimAgent.IsPlayerControlled)
				{
					InformationManager.DisplayMessage(new InformationMessage(((object)new TextObject("{=RBM_AI_018}Posture break: Posture depleted, chamber block", (Dictionary<string, object>)null)).ToString(), Color.FromUint(4282569842u)));
				}
				makePostureBlow(ref mission, blow, attackerAgent, victimAgent, ref collisionData, in attackerWeapon, (BlowFlags)1024);
			}
			ResetPostureForAgent(ref defenderPosture, postureResetModifier);
			addPosturedamageVisual(attackerAgent, victimAgent);
		}

		public static void handleAttackerChamberBlock(Stance attackerPosture, Agent victimAgent, Agent attackerAgent, ref AttackCollisionData collisionData, MissionWeapon attackerWeapon, float comHitModifier, ref Blow blow, ref Mission mission, PostureDamage.MeleeHitType meleeHitType)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Expected O, but got Unknown
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Expected O, but got Unknown
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Expected O, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			float actionTypeDamageModifier = 2f;
			float num = calculateAttackerPostureDamage(victimAgent, attackerAgent, actionTypeDamageModifier, ref collisionData, attackerWeapon, comHitModifier, meleeHitType, isUnarmedAttack: false);
			attackerPosture.posture -= num;
			addPosturedamageVisual(attackerAgent, victimAgent);
			if (attackerPosture.posture <= 0f)
			{
				if (attackerAgent.IsPlayerControlled)
				{
					InformationManager.DisplayMessage(new InformationMessage(((object)new TextObject("{=RBM_AI_019}Posture break: Posture depleted, chamber block {DMG} damage crushed through", (Dictionary<string, object>)null)).ToString(), Color.FromUint(4282569842u)));
				}
				makePostureCrashThroughBlow(ref mission, blow, attackerAgent, victimAgent, 0, ref collisionData, in attackerWeapon);
				ResetPostureForAgent(ref attackerPosture, postureResetModifier);
				addPosturedamageVisual(attackerAgent, victimAgent);
			}
			else
			{
				if (attackerAgent.IsPlayerControlled)
				{
					InformationManager.DisplayMessage(new InformationMessage(((object)new TextObject("{=RBM_AI_020}Chamber block {DMG} damage crushed through", (Dictionary<string, object>)null)).ToString(), Color.FromUint(4282569842u)));
				}
				makePostureCrashThroughBlow(ref mission, blow, attackerAgent, victimAgent, 0, ref collisionData, in attackerWeapon);
			}
		}

		private static void Postfix(ref Mission __instance, ref Blow __result, Agent attackerAgent, Agent victimAgent, ref AttackCollisionData collisionData, in MissionWeapon attackerWeapon, CrushThroughState crushThroughState, Vec3 blowDirection, Vec3 swingDirection, bool cancelDamage)
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Invalid comparison between Unknown and I4
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Invalid comparison between Unknown and I4
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Invalid comparison between Unknown and I4
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Invalid comparison between Unknown and I4
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Invalid comparison between Unknown and I4
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0384: Invalid comparison between Unknown and I4
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Invalid comparison between Unknown and I4
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Invalid comparison between Unknown and I4
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0473: Unknown result type (might be due to invalid IL or missing references)
			if (!_inMeleeHitContext || victimAgent == null || !victimAgent.IsHuman || !global::RBMConfig.RBMConfig.postureEnabled || attackerAgent == null || attackerAgent.IsFriendOf(victimAgent))
			{
				return;
			}
			Stance value = null;
			Stance value2 = null;
			AgentStances.values.TryGetValue(victimAgent, out value);
			AgentStances.values.TryGetValue(attackerAgent, out value2);
			bool flag = false;
			MissionWeapon val = attackerWeapon;
			if (((MissionWeapon)(ref val)).IsEmpty && attackerAgent != null && victimAgent != null && ((AttackCollisionData)(ref collisionData)).DamageType == 2 && !((AttackCollisionData)(ref collisionData)).IsFallDamage && !((AttackCollisionData)(ref collisionData)).IsHorseCharge)
			{
				flag = true;
			}
			Blow blow = __result;
			Mission mission = __instance;
			float comHitModifier = (flag ? 1f : Utilities.GetComHitModifier(in collisionData, in attackerWeapon));
			if ((int)((AttackCollisionData)(ref collisionData)).CollisionResult == 5)
			{
				if (value != null)
				{
					handleDefenderChamberBlock(value, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, PostureDamage.MeleeHitType.ChamberBlock);
				}
				if (value2 != null)
				{
					handleAttackerChamberBlock(value2, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, PostureDamage.MeleeHitType.ChamberBlock);
				}
			}
			else if (!((AttackCollisionData)(ref collisionData)).AttackBlockedWithShield)
			{
				if ((int)((AttackCollisionData)(ref collisionData)).CollisionResult == 3)
				{
					if (value != null)
					{
						handleDefender(value, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 0.85f, 0.85f, dropWeapon: true, dropShield: false, damageShield: false, stagger: true, resetPosture: true, PostureDamage.MeleeHitType.WeaponBlock, crushThrough: true, flag);
					}
					if (value2 != null)
					{
						handleAttacker(value2, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 0.6f, 0.95f, dropWeapon: true, stagger: true, resetPosture: true, tired: false, PostureDamage.MeleeHitType.WeaponBlock, flag);
					}
				}
				else if ((int)((AttackCollisionData)(ref collisionData)).CollisionResult == 4)
				{
					if (value != null)
					{
						handleDefender(value, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 0.5f, 0.95f, dropWeapon: true, dropShield: false, damageShield: false, stagger: true, resetPosture: true, PostureDamage.MeleeHitType.WeaponParry, crushThrough: true, flag);
					}
					if (value2 != null)
					{
						handleAttacker(value2, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 0.75f, 0.85f, dropWeapon: true, stagger: true, resetPosture: true, tired: false, PostureDamage.MeleeHitType.WeaponParry, flag);
					}
					if (victimAgent.IsPlayerControlled)
					{
						HitStopLogic.TriggerParryHitStop();
					}
				}
				else if (victimAgent.IsHuman && attackerAgent.IsHuman && (int)((AttackCollisionData)(ref collisionData)).CollisionResult == 1)
				{
					if (value != null)
					{
						handleDefender(value, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 0.75f, 0.85f, dropWeapon: false, dropShield: false, damageShield: false, stagger: false, resetPosture: false, PostureDamage.MeleeHitType.AgentHit, crushThrough: false, flag);
					}
					if (value2 != null)
					{
						handleAttacker(value2, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 0.5f, 1f, dropWeapon: false, stagger: false, resetPosture: true, tired: true, PostureDamage.MeleeHitType.AgentHit, flag);
					}
				}
			}
			else if ((int)((AttackCollisionData)(ref collisionData)).CollisionResult == 3 && !((AttackCollisionData)(ref collisionData)).CorrectSideShieldBlock)
			{
				if (value != null)
				{
					handleDefender(value, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 1f, 0.85f, dropWeapon: false, dropShield: true, damageShield: true, stagger: true, resetPosture: true, PostureDamage.MeleeHitType.ShieldIncorrectBlock, crushThrough: false, flag);
				}
				if (value2 != null)
				{
					handleAttacker(value2, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 0.4f, 1f, dropWeapon: false, stagger: false, resetPosture: true, tired: true, PostureDamage.MeleeHitType.ShieldIncorrectBlock, flag);
				}
			}
			else if (((int)((AttackCollisionData)(ref collisionData)).CollisionResult == 3 && ((AttackCollisionData)(ref collisionData)).CorrectSideShieldBlock) || ((int)((AttackCollisionData)(ref collisionData)).CollisionResult == 4 && !((AttackCollisionData)(ref collisionData)).CorrectSideShieldBlock))
			{
				if (value != null)
				{
					handleDefender(value, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 0.9f, 0.9f, dropWeapon: false, dropShield: true, damageShield: true, stagger: true, resetPosture: true, PostureDamage.MeleeHitType.ShieldBlock, crushThrough: false, flag);
				}
				if (value2 != null)
				{
					handleAttacker(value2, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 0.5f, 0.9f, dropWeapon: false, stagger: true, resetPosture: true, tired: false, PostureDamage.MeleeHitType.ShieldBlock, flag);
				}
			}
			else if ((int)((AttackCollisionData)(ref collisionData)).CollisionResult == 4 && ((AttackCollisionData)(ref collisionData)).CorrectSideShieldBlock)
			{
				if (value != null)
				{
					handleDefender(value, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 0.8f, 0.95f, dropWeapon: false, dropShield: true, damageShield: true, stagger: true, resetPosture: true, PostureDamage.MeleeHitType.ShieldParry, crushThrough: false, flag);
				}
				if (value2 != null)
				{
					handleAttacker(value2, victimAgent, attackerAgent, ref collisionData, attackerWeapon, comHitModifier, ref blow, ref mission, 0.8f, 0.85f, dropWeapon: true, stagger: true, resetPosture: true, tired: false, PostureDamage.MeleeHitType.ShieldParry, flag);
				}
				if (victimAgent.IsPlayerControlled)
				{
					HitStopLogic.TriggerParryHitStop();
				}
			}
		}

		private static void applyShieldDamage(Agent victim, int amount)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Invalid comparison between Unknown and I4
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Invalid comparison between Unknown and I4
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			for (EquipmentIndex val = (EquipmentIndex)0; (int)val < 5; val = (EquipmentIndex)(val + 1))
			{
				if (victim.Equipment == null)
				{
					continue;
				}
				MissionWeapon val2 = victim.Equipment[val];
				if (((MissionWeapon)(ref val2)).IsEmpty)
				{
					continue;
				}
				val2 = victim.Equipment[val];
				if ((int)((MissionWeapon)(ref val2)).Item.Type != 8)
				{
					continue;
				}
				val2 = victim.WieldedOffhandWeapon;
				if (!((MissionWeapon)(ref val2)).IsEmpty)
				{
					val2 = victim.WieldedOffhandWeapon;
					MBGUID id = ((MBObjectBase)((MissionWeapon)(ref val2)).Item).Id;
					val2 = victim.Equipment[val];
					if (id == ((MBObjectBase)((MissionWeapon)(ref val2)).Item).Id)
					{
						val2 = victim.Equipment[val];
						int num = MathF.Max(0, ((MissionWeapon)(ref val2)).HitPoints - amount);
						victim.ChangeWeaponHitPoints(val, (short)num);
						break;
					}
				}
			}
		}

		private static bool isOneHandedWeapon(MissionWeapon weapon)
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Invalid comparison between Unknown and I4
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Invalid comparison between Unknown and I4
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Invalid comparison between Unknown and I4
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Invalid comparison between Unknown and I4
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Invalid comparison between Unknown and I4
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Invalid comparison between Unknown and I4
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Invalid comparison between Unknown and I4
			if (((MissionWeapon)(ref weapon)).IsEmpty || ((MissionWeapon)(ref weapon)).CurrentUsageItem == null)
			{
				return false;
			}
			WeaponClass weaponClass = ((MissionWeapon)(ref weapon)).CurrentUsageItem.WeaponClass;
			return (int)weaponClass == 4 || (int)weaponClass == 1 || (int)weaponClass == 9 || (int)weaponClass == 2 || (int)weaponClass == 6 || (int)weaponClass == 11 || (int)weaponClass == 7;
		}

		private static bool isSmallShield(MissionWeapon weapon)
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Invalid comparison between Unknown and I4
			if (((MissionWeapon)(ref weapon)).IsEmpty || ((MissionWeapon)(ref weapon)).CurrentUsageItem == null)
			{
				return false;
			}
			WeaponClass weaponClass = ((MissionWeapon)(ref weapon)).CurrentUsageItem.WeaponClass;
			return (int)weaponClass == 28;
		}

		private static float calculateDefenderStaminaSkillModifier(int skill)
		{
			return Math.Max(0f, 1f - (float)skill * 0.001f);
		}

		private static float calculateDefenderStaminaLoss(Agent defenderAgent, Agent attackerAgent, ref AttackCollisionData collisionData, PostureDamage.MeleeHitType meleeHitType, bool isUnarmedAttack)
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Invalid comparison between Unknown and I4
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			float result = (float)collisionData.InflictedDamage * 2f + 20f;
			float num = 40f;
			float num2 = 40f;
			float num3 = 40f;
			float num4 = 43f;
			float num5 = 46f;
			float num6 = 40f;
			float num7 = 0f;
			if (meleeHitType == PostureDamage.MeleeHitType.AgentHit)
			{
				return result;
			}
			if (isUnarmedAttack)
			{
				if (meleeHitType == PostureDamage.MeleeHitType.AgentHit)
				{
					return result;
				}
				int effectiveSkill = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(defenderAgent, DefaultSkills.Athletics);
				return num * calculateDefenderStaminaSkillModifier(effectiveSkill);
			}
			MissionWeapon wieldedWeapon = defenderAgent.WieldedWeapon;
			MissionWeapon wieldedWeapon2 = defenderAgent.WieldedWeapon;
			SkillObject val = ((((MissionWeapon)(ref wieldedWeapon2)).IsEmpty || ((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem == null) ? DefaultSkills.Athletics : WeaponComponentData.GetRelevantSkillFromWeaponClass(((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem.WeaponClass));
			int effectiveSkill2 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(defenderAgent, val);
			float num8 = calculateDefenderStaminaSkillModifier(effectiveSkill2);
			switch (meleeHitType)
			{
			case PostureDamage.MeleeHitType.WeaponBlock:
			case PostureDamage.MeleeHitType.WeaponParry:
			case PostureDamage.MeleeHitType.ChamberBlock:
				if (isOneHandedWeapon(wieldedWeapon))
				{
					return num2 * num8;
				}
				return num3 * num8;
			case PostureDamage.MeleeHitType.ShieldIncorrectBlock:
			case PostureDamage.MeleeHitType.ShieldBlock:
			case PostureDamage.MeleeHitType.ShieldParry:
			{
				bool flag = false;
				if ((int)defenderAgent.GetOffhandWieldedItemIndex() != -1)
				{
					MissionWeapon weapon = defenderAgent.Equipment[defenderAgent.GetOffhandWieldedItemIndex()];
					flag = isSmallShield(weapon);
				}
				if (flag)
				{
					return num4 * num8;
				}
				return num5 * num8;
			}
			default:
				return num6 * num8;
			}
		}

		private static float calculateAttackerStaminaLoss(Agent defenderAgent, Agent attackerAgent, ref AttackCollisionData collisionData, PostureDamage.MeleeHitType meleeHitType, bool isUnarmedAttack)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			float num = 0f;
			MissionWeapon wieldedWeapon = attackerAgent.WieldedWeapon;
			SkillObject val = null;
			if (!isUnarmedAttack && !((MissionWeapon)(ref wieldedWeapon)).IsEmpty && ((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem != null)
			{
				val = WeaponComponentData.GetRelevantSkillFromWeaponClass(((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem.WeaponClass);
			}
			int num2 = ((isUnarmedAttack || val == null) ? MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(attackerAgent, DefaultSkills.Athletics) : MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(attackerAgent, val));
			float num3 = 35f;
			float num4 = 35f;
			float num5 = 35f;
			float num6 = 40f;
			float num7 = 35f;
			float num8 = 1f - (float)num2 * 0.001f;
			if (isUnarmedAttack)
			{
				if (meleeHitType == PostureDamage.MeleeHitType.AgentHit)
				{
					return num3;
				}
				return num4 * num8;
			}
			bool flag = isOneHandedWeapon(wieldedWeapon);
			switch (meleeHitType)
			{
			case PostureDamage.MeleeHitType.AgentHit:
				return flag ? num3 : (num3 * 1.4f);
			case PostureDamage.MeleeHitType.WeaponBlock:
			case PostureDamage.MeleeHitType.WeaponParry:
			case PostureDamage.MeleeHitType.ShieldIncorrectBlock:
			case PostureDamage.MeleeHitType.ShieldBlock:
			case PostureDamage.MeleeHitType.ShieldParry:
			case PostureDamage.MeleeHitType.ChamberBlock:
				if (flag)
				{
					return num5 * num8;
				}
				return num6 * num8;
			default:
				return num7 * num8;
			}
		}

		private static float calculateDefenderPostureDamage(Agent defenderAgent, Agent attackerAgent, float actionTypeDamageModifier, ref AttackCollisionData collisionData, MissionWeapon weapon, float comHitModifier, PostureDamage.MeleeHitType meleeHitType, bool isUnarmedAttack)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Invalid comparison between Unknown and I4
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Invalid comparison between Unknown and I4
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			float num = 0f;
			float num2 = 1f;
			float num3 = 500f;
			float num4 = 500f;
			float defenderPostureDamage = PostureDamage.getDefenderPostureDamage(defenderAgent, attackerAgent, ((AttackCollisionData)(ref collisionData)).AttackDirection, (StrikeType)((AttackCollisionData)(ref collisionData)).StrikeType, meleeHitType);
			actionTypeDamageModifier = 1f;
			SkillObject val = null;
			if (!isUnarmedAttack && !((MissionWeapon)(ref weapon)).IsEmpty && ((MissionWeapon)(ref weapon)).CurrentUsageItem != null)
			{
				val = WeaponComponentData.GetRelevantSkillFromWeaponClass(((MissionWeapon)(ref weapon)).CurrentUsageItem.WeaponClass);
			}
			float num5 = 0f;
			float num6 = 0f;
			if (val != null)
			{
				num5 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(attackerAgent, val);
			}
			num6 = ((!attackerAgent.HasMount) ? ((float)MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(attackerAgent, DefaultSkills.Athletics)) : ((float)MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(attackerAgent, DefaultSkills.Riding)));
			float num7 = 0f;
			float num8 = 0f;
			if ((int)defenderAgent.GetPrimaryWieldedItemIndex() != -1)
			{
				MissionWeapon val2 = defenderAgent.Equipment[defenderAgent.GetPrimaryWieldedItemIndex()];
				if (((MissionWeapon)(ref val2)).CurrentUsageItem != null)
				{
					SkillObject relevantSkillFromWeaponClass = WeaponComponentData.GetRelevantSkillFromWeaponClass(((MissionWeapon)(ref val2)).CurrentUsageItem.WeaponClass);
					if (relevantSkillFromWeaponClass != null)
					{
						num7 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(defenderAgent, relevantSkillFromWeaponClass);
					}
				}
				if ((int)defenderAgent.GetOffhandWieldedItemIndex() != -1)
				{
					MissionWeapon val3 = defenderAgent.Equipment[defenderAgent.GetOffhandWieldedItemIndex()];
					if (((MissionWeapon)(ref val3)).IsShield())
					{
						num7 += 20f;
					}
				}
			}
			num8 = ((!defenderAgent.HasMount) ? ((float)MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(defenderAgent, DefaultSkills.Athletics)) : ((float)MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(defenderAgent, DefaultSkills.Riding)));
			if (isUnarmedAttack)
			{
				num5 = num6;
			}
			num7 /= num4;
			num8 /= num3;
			num5 /= num4;
			num6 /= num3;
			float num9 = (1f + num6 + num5) / (1f + num8 + num7);
			float relativeSpeedPostureModifier = getRelativeSpeedPostureModifier(attackerAgent, defenderAgent);
			defenderPostureDamage = (defenderPostureDamage + relativeSpeedPostureModifier) * num9;
			return defenderPostureDamage * actionTypeDamageModifier * num2 * comHitModifier;
		}

		private static float calculateAttackerPostureDamage(Agent defenderAgent, Agent attackerAgent, float actionTypeDamageModifier, ref AttackCollisionData collisionData, MissionWeapon weapon, float comHitModifier, PostureDamage.MeleeHitType meleeHitType, bool isUnarmedAttack)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Invalid comparison between Unknown and I4
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Invalid comparison between Unknown and I4
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			float num = 0f;
			float num2 = 500f;
			float num3 = 500f;
			float attackerPostureDamage = PostureDamage.getAttackerPostureDamage(defenderAgent, attackerAgent, ((AttackCollisionData)(ref collisionData)).AttackDirection, (StrikeType)((AttackCollisionData)(ref collisionData)).StrikeType, meleeHitType);
			actionTypeDamageModifier = 1f;
			SkillObject val = null;
			if (!isUnarmedAttack && !((MissionWeapon)(ref weapon)).IsEmpty && ((MissionWeapon)(ref weapon)).CurrentUsageItem != null)
			{
				val = WeaponComponentData.GetRelevantSkillFromWeaponClass(((MissionWeapon)(ref weapon)).CurrentUsageItem.WeaponClass);
			}
			float num4 = 0f;
			float num5 = 0f;
			if (val != null)
			{
				num4 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(attackerAgent, val);
			}
			num5 = ((!attackerAgent.HasMount) ? ((float)MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(attackerAgent, DefaultSkills.Athletics)) : ((float)MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(attackerAgent, DefaultSkills.Riding)));
			float num6 = 0f;
			float num7 = 0f;
			if ((int)defenderAgent.GetPrimaryWieldedItemIndex() != -1)
			{
				MissionWeapon val2 = defenderAgent.Equipment[defenderAgent.GetPrimaryWieldedItemIndex()];
				if (((MissionWeapon)(ref val2)).CurrentUsageItem != null)
				{
					SkillObject relevantSkillFromWeaponClass = WeaponComponentData.GetRelevantSkillFromWeaponClass(((MissionWeapon)(ref val2)).CurrentUsageItem.WeaponClass);
					if (relevantSkillFromWeaponClass != null)
					{
						num6 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(defenderAgent, relevantSkillFromWeaponClass);
					}
				}
				if ((int)defenderAgent.GetOffhandWieldedItemIndex() != -1)
				{
					MissionWeapon val3 = defenderAgent.Equipment[defenderAgent.GetOffhandWieldedItemIndex()];
					if (((MissionWeapon)(ref val3)).IsShield())
					{
						num6 += 20f;
					}
				}
			}
			num7 = ((!defenderAgent.HasMount) ? ((float)MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(defenderAgent, DefaultSkills.Athletics)) : ((float)MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(defenderAgent, DefaultSkills.Riding)));
			if (isUnarmedAttack)
			{
				num4 = num5;
			}
			num6 /= num3;
			num7 /= num2;
			num4 /= num3;
			num5 /= num2;
			float num8 = (1f + num7 + num6) / (1f + num5 + num4);
			float relativeSpeedPostureModifier = getRelativeSpeedPostureModifier(attackerAgent, defenderAgent);
			attackerPostureDamage = (attackerPostureDamage + relativeSpeedPostureModifier) * num8;
			return attackerPostureDamage * actionTypeDamageModifier * comHitModifier;
		}

		public static float getRelativeSpeedPostureModifier(Agent attackerAgent, Agent defenderAgent)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			float result = 0f;
			Vec3 val = defenderAgent.Velocity - attackerAgent.Velocity;
			float length = ((Vec3)(ref val)).Length;
			if (length > 0f)
			{
				result = length * 4f;
			}
			return result;
		}

		private static void makePostureRiposteBlow(ref Mission mission, Blow blow, Agent attackerAgent, Agent victimAgent, ref AttackCollisionData collisionData, in MissionWeapon attackerWeapon, BlowFlags addedBlowFlag)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			Blow val = blow;
			val.BaseMagnitude = collisionData.BaseMagnitude;
			val.MovementSpeedDamageModifier = collisionData.MovementSpeedDamageModifier;
			val.InflictedDamage = 0;
			val.SelfInflictedDamage = collisionData.SelfInflictedDamage;
			val.AbsorbedByArmor = collisionData.AbsorbedByArmor;
			MissionWeapon val2 = attackerWeapon;
			int num;
			if (!((MissionWeapon)(ref val2)).IsEmpty)
			{
				Monster monster = attackerAgent.Monster;
				val2 = attackerWeapon;
				num = monster.GetBoneToAttachForItemFlags(((MissionWeapon)(ref val2)).Item.ItemFlags);
			}
			else
			{
				num = -1;
			}
			sbyte b = (sbyte)num;
			ref BlowWeaponRecord weaponRecord = ref val.WeaponRecord;
			val2 = attackerWeapon;
			ItemObject item = ((MissionWeapon)(ref val2)).Item;
			val2 = attackerWeapon;
			((BlowWeaponRecord)(ref weaponRecord)).FillAsMeleeBlow(item, ((MissionWeapon)(ref val2)).CurrentUsageItem, ((AttackCollisionData)(ref collisionData)).AffectorWeaponSlotOrMissileIndex, b);
			val.StrikeType = (StrikeType)((AttackCollisionData)(ref collisionData)).StrikeType;
			val2 = attackerWeapon;
			val.DamageType = (DamageTypes)((!((MissionWeapon)(ref val2)).IsEmpty && !((AttackCollisionData)(ref collisionData)).IsAlternativeAttack) ? ((AttackCollisionData)(ref collisionData)).DamageType : 2);
			val.NoIgnore = ((AttackCollisionData)(ref collisionData)).IsAlternativeAttack;
			val.AttackerStunPeriod = ((AttackCollisionData)(ref collisionData)).AttackerStunPeriod;
			val.DefenderStunPeriod = ((AttackCollisionData)(ref collisionData)).DefenderStunPeriod;
			val.BlowFlag = (BlowFlags)0;
			val.GlobalPosition = ((AttackCollisionData)(ref collisionData)).CollisionGlobalPosition;
			val.BoneIndex = ((AttackCollisionData)(ref collisionData)).CollisionBoneIndex;
			val.Direction = blow.Direction;
			val.SwingDirection = blow.SwingDirection;
			val.VictimBodyPart = ((AttackCollisionData)(ref collisionData)).VictimHitBodyPart;
			attackerAgent.RegisterBlow(val, ref collisionData);
			foreach (MissionBehavior missionBehavior in mission.MissionBehaviors)
			{
				missionBehavior.OnRegisterBlow(victimAgent, attackerAgent, WeakGameEntity.Invalid, val, ref collisionData, ref attackerWeapon);
			}
			attackerAgent.SetActionChannel(0, ref ActionIndexCache.act_stagger_left, false, (AnimFlags)0, 0f, 0.9f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
		}

		private static void makePostureBlow(ref Mission mission, Blow blow, Agent attackerAgent, Agent victimAgent, ref AttackCollisionData collisionData, in MissionWeapon attackerWeapon, BlowFlags addedBlowFlag)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			Blow val = blow;
			val.BaseMagnitude = collisionData.BaseMagnitude;
			val.MovementSpeedDamageModifier = collisionData.MovementSpeedDamageModifier;
			val.SelfInflictedDamage = collisionData.SelfInflictedDamage;
			val.AbsorbedByArmor = collisionData.AbsorbedByArmor;
			val.InflictedDamage = 0;
			MissionWeapon val2 = attackerWeapon;
			int num;
			if (!((MissionWeapon)(ref val2)).IsEmpty)
			{
				Monster monster = attackerAgent.Monster;
				val2 = attackerWeapon;
				num = monster.GetBoneToAttachForItemFlags(((MissionWeapon)(ref val2)).Item.ItemFlags);
			}
			else
			{
				num = -1;
			}
			sbyte b = (sbyte)num;
			ref BlowWeaponRecord weaponRecord = ref val.WeaponRecord;
			val2 = attackerWeapon;
			ItemObject item = ((MissionWeapon)(ref val2)).Item;
			val2 = attackerWeapon;
			((BlowWeaponRecord)(ref weaponRecord)).FillAsMeleeBlow(item, ((MissionWeapon)(ref val2)).CurrentUsageItem, ((AttackCollisionData)(ref collisionData)).AffectorWeaponSlotOrMissileIndex, b);
			val.StrikeType = (StrikeType)((AttackCollisionData)(ref collisionData)).StrikeType;
			val2 = attackerWeapon;
			val.DamageType = (DamageTypes)((!((MissionWeapon)(ref val2)).IsEmpty && !((AttackCollisionData)(ref collisionData)).IsAlternativeAttack) ? ((AttackCollisionData)(ref collisionData)).DamageType : 2);
			val.NoIgnore = ((AttackCollisionData)(ref collisionData)).IsAlternativeAttack;
			val.AttackerStunPeriod = ((AttackCollisionData)(ref collisionData)).AttackerStunPeriod;
			val.DefenderStunPeriod = ((AttackCollisionData)(ref collisionData)).DefenderStunPeriod;
			val.BlowFlag = (BlowFlags)0;
			val.GlobalPosition = ((AttackCollisionData)(ref collisionData)).CollisionGlobalPosition;
			val.BoneIndex = ((AttackCollisionData)(ref collisionData)).CollisionBoneIndex;
			val.Direction = blow.Direction;
			val.SwingDirection = blow.SwingDirection;
			val.VictimBodyPart = ((AttackCollisionData)(ref collisionData)).VictimHitBodyPart;
			victimAgent.RegisterBlow(val, ref collisionData);
			foreach (MissionBehavior missionBehavior in mission.MissionBehaviors)
			{
				missionBehavior.OnRegisterBlow(attackerAgent, victimAgent, WeakGameEntity.Invalid, val, ref collisionData, ref attackerWeapon);
			}
			victimAgent.SetActionChannel(0, ref ActionIndexCache.act_stagger_left, false, (AnimFlags)0, 0f, 0.9f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
		}

		private static void makePostureCrashThroughBlow(ref Mission mission, Blow blow, Agent attackerAgent, Agent victimAgent, int hpDamage, ref AttackCollisionData collisionData, in MissionWeapon attackerWeapon)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			Blow val = blow;
			val.BaseMagnitude = collisionData.BaseMagnitude;
			val.MovementSpeedDamageModifier = collisionData.MovementSpeedDamageModifier;
			val.InflictedDamage = hpDamage;
			val.SelfInflictedDamage = collisionData.SelfInflictedDamage;
			val.AbsorbedByArmor = collisionData.AbsorbedByArmor;
			MissionWeapon val2 = attackerWeapon;
			int num;
			if (!((MissionWeapon)(ref val2)).IsEmpty)
			{
				Monster monster = attackerAgent.Monster;
				val2 = attackerWeapon;
				num = monster.GetBoneToAttachForItemFlags(((MissionWeapon)(ref val2)).Item.ItemFlags);
			}
			else
			{
				num = -1;
			}
			sbyte b = (sbyte)num;
			ref BlowWeaponRecord weaponRecord = ref val.WeaponRecord;
			val2 = attackerWeapon;
			ItemObject item = ((MissionWeapon)(ref val2)).Item;
			val2 = attackerWeapon;
			((BlowWeaponRecord)(ref weaponRecord)).FillAsMeleeBlow(item, ((MissionWeapon)(ref val2)).CurrentUsageItem, ((AttackCollisionData)(ref collisionData)).AffectorWeaponSlotOrMissileIndex, b);
			val.StrikeType = (StrikeType)((AttackCollisionData)(ref collisionData)).StrikeType;
			val2 = attackerWeapon;
			val.DamageType = (DamageTypes)((!((MissionWeapon)(ref val2)).IsEmpty && !((AttackCollisionData)(ref collisionData)).IsAlternativeAttack) ? ((AttackCollisionData)(ref collisionData)).DamageType : 2);
			val.NoIgnore = ((AttackCollisionData)(ref collisionData)).IsAlternativeAttack;
			val.AttackerStunPeriod = ((AttackCollisionData)(ref collisionData)).AttackerStunPeriod / 5f;
			val.DefenderStunPeriod = ((AttackCollisionData)(ref collisionData)).DefenderStunPeriod * 5f;
			val.BlowFlag = (BlowFlags)0;
			val.GlobalPosition = ((AttackCollisionData)(ref collisionData)).CollisionGlobalPosition;
			val.BoneIndex = ((AttackCollisionData)(ref collisionData)).CollisionBoneIndex;
			val.Direction = blow.Direction;
			val.SwingDirection = blow.SwingDirection;
			val.VictimBodyPart = ((AttackCollisionData)(ref collisionData)).VictimHitBodyPart;
			victimAgent.RegisterBlow(val, ref collisionData);
			foreach (MissionBehavior missionBehavior in mission.MissionBehaviors)
			{
				missionBehavior.OnRegisterBlow(attackerAgent, victimAgent, WeakGameEntity.Invalid, val, ref collisionData, ref attackerWeapon);
			}
		}

		public static float CalculateSweetSpotSwingMagnitude(BasicCharacterObject character, MissionWeapon weapon, int weaponUsageIndex, int relevantSkill)
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected I4, but got Unknown
			float num = 1f;
			float num2 = -1f;
			if (((MissionWeapon)(ref weapon)).Item != null && ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex) != null)
			{
				float num3 = (float)((MissionWeapon)(ref weapon)).GetModifiedSwingSpeedForCurrentUsage() / 4.5454545f * num;
				float effectiveSkillWithDR = Utilities.GetEffectiveSkillWithDR(relevantSkill);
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
					float num7 = 1f + effectiveSkillWithDR / 1000f;
					num3 = num3 * 0.83f * num7 * num;
					break;
				}
				case 9:
				{
					float num6 = 1f + effectiveSkillWithDR / 1000f;
					num3 = num3 * 0.83f * num6 * num;
					break;
				}
				case 4:
				{
					float num5 = 1f + effectiveSkillWithDR / 800f;
					num3 = num3 * 0.75f * num5 * num;
					break;
				}
				case 0:
				case 1:
				case 2:
				{
					float num4 = 1f + effectiveSkillWithDR / 800f;
					num3 = num3 * 0.83f * num4 * num;
					break;
				}
				}
				float weight = ((MissionWeapon)(ref weapon)).Item.Weight;
				float totalInertia = ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).TotalInertia;
				float centerOfMass = ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).CenterOfMass;
				for (float num8 = 1f; num8 > 0.35f; num8 -= 0.01f)
				{
					float num9 = CombatStatCalculator.CalculateStrikeMagnitudeForSwing(num3, num8, weight, ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).GetRealWeaponLength(), totalInertia, centerOfMass, 0f);
					if (num9 > num2)
					{
						num2 = num9;
					}
				}
			}
			return num2;
		}

		public static float CalculateThrustMagnitude(BasicCharacterObject character, MissionWeapon weapon, int weaponUsageIndex, int relevantSkill)
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Expected I4, but got Unknown
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Expected I4, but got Unknown
			float num = 1f;
			float result = -1f;
			if (((MissionWeapon)(ref weapon)).Item != null && ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex) != null)
			{
				float thrustSpeed = (float)((MissionWeapon)(ref weapon)).GetModifiedThrustSpeedForCurrentUsage() / 11.764706f * num;
				float effectiveSkillWithDR = Utilities.GetEffectiveSkillWithDR(relevantSkill);
				float weight = ((MissionWeapon)(ref weapon)).Item.Weight;
				float totalInertia = ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).TotalInertia;
				float centerOfMass = ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).CenterOfMass;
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
					float num5 = 1f + effectiveSkillWithDR / 1000f;
					thrustSpeed = Utilities.CalculateThrustSpeed(weight, totalInertia, centerOfMass);
					thrustSpeed = thrustSpeed * 0.75f * num5 * num;
					break;
				}
				case 9:
				{
					float num4 = 1f + effectiveSkillWithDR / 1000f;
					thrustSpeed = Utilities.CalculateThrustSpeed(weight, totalInertia, centerOfMass);
					thrustSpeed = thrustSpeed * 0.7f * num4 * num;
					break;
				}
				case 4:
				{
					float num3 = 1f + effectiveSkillWithDR / 1000f;
					thrustSpeed = Utilities.CalculateThrustSpeed(weight, totalInertia, centerOfMass);
					thrustSpeed = thrustSpeed * 0.9f * num3 * num;
					break;
				}
				case 0:
				case 1:
				case 2:
				{
					float num2 = 1f + effectiveSkillWithDR / 800f;
					thrustSpeed = Utilities.CalculateThrustSpeed(weight, totalInertia, centerOfMass);
					thrustSpeed = thrustSpeed * 0.7f * num2 * num;
					break;
				}
				}
				WeaponClass weaponClass2 = ((MissionWeapon)(ref weapon)).Item.GetWeaponWithUsageIndex(weaponUsageIndex).WeaponClass;
				WeaponClass val2 = weaponClass2;
				switch (val2 - 1)
				{
				case 0:
				case 1:
				case 5:
				case 8:
					result = Utilities.CalculateThrustMagnitudeForOneHandedWeapon(weight, effectiveSkillWithDR, thrustSpeed, 0f, (UsageDirection)1);
					break;
				case 2:
				case 9:
					result = Utilities.CalculateThrustMagnitudeForTwoHandedWeapon(weight, effectiveSkillWithDR, thrustSpeed, 0f, (UsageDirection)1);
					break;
				}
			}
			return result;
		}

		public static float calculateHealthDamage(MissionWeapon targetWeapon, Agent attacker, Agent victimAgent, float overPostureDamage, Blow b, bool isUnarmedAttack)
		{
			//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cb: Invalid comparison between Unknown and I4
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Expected I4, but got Unknown
			//IL_0501: Unknown result type (might be due to invalid IL or missing references)
			//IL_0503: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Invalid comparison between Unknown and I4
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0441: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			float baseArmorEffectivenessForBodyPart = victimAgent.GetBaseArmorEffectivenessForBodyPart((BoneBodyPartType)0);
			baseArmorEffectivenessForBodyPart += victimAgent.GetBaseArmorEffectivenessForBodyPart((BoneBodyPartType)1);
			baseArmorEffectivenessForBodyPart += victimAgent.GetBaseArmorEffectivenessForBodyPart((BoneBodyPartType)2);
			baseArmorEffectivenessForBodyPart += victimAgent.GetBaseArmorEffectivenessForBodyPart((BoneBodyPartType)3);
			baseArmorEffectivenessForBodyPart += victimAgent.GetBaseArmorEffectivenessForBodyPart((BoneBodyPartType)4);
			baseArmorEffectivenessForBodyPart += victimAgent.GetBaseArmorEffectivenessForBodyPart((BoneBodyPartType)5);
			baseArmorEffectivenessForBodyPart += victimAgent.GetBaseArmorEffectivenessForBodyPart((BoneBodyPartType)6);
			baseArmorEffectivenessForBodyPart += victimAgent.GetBaseArmorEffectivenessForBodyPart((BoneBodyPartType)7);
			baseArmorEffectivenessForBodyPart += victimAgent.GetBaseArmorEffectivenessForBodyPart((BoneBodyPartType)8);
			baseArmorEffectivenessForBodyPart /= 9f;
			float num = 20f;
			if (global::RBMConfig.RBMConfig.rbmCombatEnabled)
			{
				int num2 = 0;
				float num3 = 0f;
				float num4 = 0f;
				float weaponDamageFactor = 0f;
				float num5 = 0f;
				float num6 = 0f;
				float num7 = 0f;
				int currentUsageIndex = targetWeapon.CurrentUsageIndex;
				BasicCharacterObject character = attacker.Character;
				if (character != null && isUnarmedAttack)
				{
					int num8 = 0;
					int skillValue = character.GetSkillValue(DefaultSkills.Athletics);
					float effectiveSkillWithDR = Utilities.GetEffectiveSkillWithDR(skillValue);
					float skillModifier = Utilities.CalculateSkillModifier(skillValue);
					float num9 = 1f;
					if (isUnarmedAttack)
					{
						ArmorMaterialTypes armArmorMaterial = Utilities.getArmArmorMaterial(attacker);
						ArmorMaterialTypes val = armArmorMaterial;
						ArmorMaterialTypes val2 = val;
						switch ((int)val2)
						{
						case 0:
							num9 *= 0.25f;
							break;
						case 1:
							num9 *= 0.4f;
							break;
						case 2:
							num9 *= 0.5f;
							break;
						case 3:
							num9 *= 0.75f;
							break;
						case 4:
							num9 *= 1f;
							break;
						}
						float gauntletWeight = Utilities.getGauntletWeight(attacker);
						num9 += gauntletWeight;
					}
					float skillBasedDamage = Utilities.GetSkillBasedDamage(num9, isPassiveUsage: false, "unarmedAttack", (DamageTypes)2, effectiveSkillWithDR, skillModifier, (StrikeType)0, 5f);
					num8 = MBMath.ClampInt(MathF.Floor(Utilities.RBMComputeDamage("unarmedAttack", (DamageTypes)2, skillBasedDamage, baseArmorEffectivenessForBodyPart, 1f, out var _, out var _, weaponDamageFactor)), 0, 2000);
					num8 = MathF.Floor((float)num8 * 1f);
					if (overPostureDamage > num)
					{
						return num8;
					}
					return (float)num8 * (overPostureDamage / num);
				}
				if (character != null && !((MissionWeapon)(ref targetWeapon)).IsEmpty && ((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex) != null && ((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex).IsMeleeWeapon && character != null)
				{
					SkillObject relevantSkill = ((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex).RelevantSkill;
					int skillValue2 = character.GetSkillValue(relevantSkill);
					float effectiveSkillWithDR2 = Utilities.GetEffectiveSkillWithDR(skillValue2);
					float skillModifier2 = Utilities.CalculateSkillModifier(skillValue2);
					Utilities.CalculateVisualSpeeds(targetWeapon, currentUsageIndex, effectiveSkillWithDR2, out var swingSpeedReal, out var thrustSpeedReal, out var _);
					float num10 = (float)swingSpeedReal / Utilities.swingSpeedTransfer;
					float num11 = (float)thrustSpeedReal / Utilities.thrustSpeedTransfer;
					num2 = skillValue2;
					num3 = num10;
					num4 = num11;
					int num12 = 0;
					if ((int)b.StrikeType == 0)
					{
						float magnitude = CalculateSweetSpotSwingMagnitude(character, targetWeapon, currentUsageIndex, skillValue2);
						float skillBasedDamage2 = Utilities.GetSkillBasedDamage(magnitude, isPassiveUsage: false, ((object)((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex).WeaponClass/*cast due to constrained. prefix*/).ToString(), ((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex).SwingDamageType, effectiveSkillWithDR2, skillModifier2, (StrikeType)0, ((MissionWeapon)(ref targetWeapon)).Item.Weight);
						weaponDamageFactor = (float)Math.Sqrt(Utilities.getSwingDamageFactor(((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex), ((MissionWeapon)(ref targetWeapon)).ItemModifier));
						num12 = MBMath.ClampInt(MathF.Floor(Utilities.RBMComputeDamage(((object)((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex).WeaponClass/*cast due to constrained. prefix*/).ToString(), ((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex).SwingDamageType, skillBasedDamage2, baseArmorEffectivenessForBodyPart, 1f, out var _, out var _, weaponDamageFactor)), 0, 2000);
						num12 = MathF.Floor((float)num12 * 1f);
					}
					else
					{
						float magnitude2 = CalculateThrustMagnitude(character, targetWeapon, currentUsageIndex, skillValue2);
						float skillBasedDamage3 = Utilities.GetSkillBasedDamage(magnitude2, isPassiveUsage: false, ((object)((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex).WeaponClass/*cast due to constrained. prefix*/).ToString(), ((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex).ThrustDamageType, effectiveSkillWithDR2, skillModifier2, (StrikeType)1, ((MissionWeapon)(ref targetWeapon)).Item.Weight);
						num5 = (float)Math.Sqrt(Utilities.getThrustDamageFactor(((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex), ((MissionWeapon)(ref targetWeapon)).ItemModifier));
						num12 = MBMath.ClampInt(MathF.Floor(Utilities.RBMComputeDamage(((object)((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex).WeaponClass/*cast due to constrained. prefix*/).ToString(), ((MissionWeapon)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(currentUsageIndex).ThrustDamageType, skillBasedDamage3, baseArmorEffectivenessForBodyPart, 1f, out var _, out var _, num5)), 0, 2000);
						num12 = MathF.Floor((float)num12 * 1f);
					}
					if (overPostureDamage > num)
					{
						return num12;
					}
					return (float)num12 * (overPostureDamage / num);
				}
			}
			int num13 = 0;
			num13 = (((int)b.StrikeType != 0) ? (isUnarmedAttack ? 4 : ((MissionWeapon)(ref targetWeapon)).GetModifiedThrustDamageForCurrentUsage()) : (isUnarmedAttack ? 4 : ((MissionWeapon)(ref targetWeapon)).GetModifiedSwingDamageForCurrentUsage()));
			int num14 = MBMath.ClampInt(MathF.Ceiling(MissionGameModels.Current.StrikeMagnitudeModel.ComputeRawDamage(b.DamageType, (float)num13, baseArmorEffectivenessForBodyPart, 1f)), 0, 2000);
			if (overPostureDamage > num)
			{
				return num14;
			}
			return (float)num14 * (overPostureDamage / num);
		}

		public static float calculateRangedPostureLoss(float fixedPS, float dynamicPS, Agent shooterAgent, WeaponClass wc)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			SkillObject relevantSkillFromWeaponClass = WeaponComponentData.GetRelevantSkillFromWeaponClass(wc);
			float num = 0f;
			float num2 = 0f;
			float num3 = dynamicPS;
			if (relevantSkillFromWeaponClass != null)
			{
				num = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(shooterAgent, relevantSkillFromWeaponClass);
			}
			num2 = ((!shooterAgent.HasMount) ? ((float)MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(shooterAgent, DefaultSkills.Athletics)) : ((float)MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(shooterAgent, DefaultSkills.Riding)));
			num3 -= Math.Max(0f, 1f - num / 200f) * (dynamicPS * 0.5f);
			num3 -= Math.Max(0f, 1f - num2 / 200f) * (dynamicPS * 0.5f);
			return fixedPS + num3;
		}

		private static float calculateShootMissileStaminaLoss(Agent agent, WeaponClass wc)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected I4, but got Unknown
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			SkillObject relevantSkillFromWeaponClass = WeaponComponentData.GetRelevantSkillFromWeaponClass(wc);
			int effectiveSkill = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, relevantSkillFromWeaponClass);
			float result = 50f;
			MissionWeapon wieldedWeapon;
			switch (wc - 16)
			{
			case 0:
			{
				wieldedWeapon = agent.WieldedWeapon;
				int difficulty2 = ((MissionWeapon)(ref wieldedWeapon)).Item.Difficulty;
				int num4 = Math.Max(0, effectiveSkill - difficulty2);
				float num5 = (float)num4 * 0.5f;
				result = Math.Max(20f, 70f - num5);
				break;
			}
			case 1:
			{
				wieldedWeapon = agent.WieldedWeapon;
				int difficulty = ((MissionWeapon)(ref wieldedWeapon)).Item.Difficulty;
				int num2 = Math.Max(0, effectiveSkill - difficulty);
				float num3 = (float)num2 * 0.5f;
				result = Math.Max(20f, 70f - num3);
				break;
			}
			case 5:
			case 6:
			case 7:
			{
				float num = (float)effectiveSkill * 0.5f;
				result = Math.Max(50f, 100f - num);
				break;
			}
			}
			return result;
		}
	}

	[HarmonyPatch(typeof(Agent))]
	[HarmonyPatch("OnShieldDamaged")]
	private class OnShieldDamagedPatch
	{
		private static bool Prefix(ref Agent __instance, ref EquipmentIndex slotIndex, ref int inflictedDamage)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			MissionWeapon val = __instance.Equipment[slotIndex];
			int num = MathF.Max(0, ((MissionWeapon)(ref val)).HitPoints - inflictedDamage);
			__instance.ChangeWeaponHitPoints(slotIndex, (short)num);
			if (num == 0)
			{
				__instance.RemoveEquippedWeapon(slotIndex);
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(TournamentRound))]
	[HarmonyPatch("EndMatch")]
	private class EndMatchPatch
	{
		private static void Postfix(ref TournamentRound __instance)
		{
			foreach (KeyValuePair<Agent, Stance> value in AgentStances.values)
			{
				value.Value.posture = value.Value.maxPosture;
				if (global::RBMConfig.RBMConfig.postureGUIEnabled)
				{
					if (value.Key.IsPlayerControlled && AgentStances.postureVisual != null && AgentStances.postureVisual._dataSource.ShowPlayerPostureStatus)
					{
						AgentStances.postureVisual._dataSource.PlayerPosture = (int)value.Value.posture;
						AgentStances.postureVisual._dataSource.PlayerPostureMax = (int)value.Value.maxPosture;
						AgentStances.postureVisual._dataSource.PlayerPostureText = ((int)value.Value.posture).ToString();
						AgentStances.postureVisual._dataSource.PlayerPostureMaxText = ((int)value.Value.maxPosture).ToString();
						AgentStances.postureVisual._dataSource.PlayerStamina = (int)value.Value.stamina;
						AgentStances.postureVisual._dataSource.PlayerStaminaMax = (int)value.Value.maxStamina;
						AgentStances.postureVisual._dataSource.PlayerStaminaText = ((int)value.Value.stamina).ToString();
						AgentStances.postureVisual._dataSource.PlayerStaminaMaxText = ((int)value.Value.maxStamina).ToString();
					}
					if (AgentStances.postureVisual != null && AgentStances.postureVisual._dataSource.ShowEnemyStatus && AgentStances.postureVisual.affectedAgent == value.Key)
					{
						AgentStances.postureVisual._dataSource.EnemyPosture = (int)value.Value.posture;
						AgentStances.postureVisual._dataSource.EnemyPostureMax = (int)value.Value.maxPosture;
						AgentStances.postureVisual._dataSource.EnemyStamina = (int)value.Value.stamina;
						AgentStances.postureVisual._dataSource.EnemyStaminaMax = (int)value.Value.maxStamina;
					}
				}
			}
			agentsToDropShield.Clear();
			agentsToDropWeapon.Clear();
			agentsToChangeFormation.Clear();
			AgentStances.values.Clear();
		}
	}

	private static float timeToCalc = 0.5f;

	private static float timeToCalcStaminaHealth = 10f;

	private static float timeToUpdateAgents = 3f;

	private static float currentDt = 0f;

	private static float currentDtToUpdateAgents = 0f;

	private static float currentDtToUpdateStaminaHealth = 0f;

	public static MBArrayList<Agent> agentsToDropShield = new MBArrayList<Agent>();

	public static MBArrayList<Agent> agentsToDropWeapon = new MBArrayList<Agent>();

	public static Dictionary<Agent, FormationClass> agentsToChangeFormation = new Dictionary<Agent, FormationClass>();

	private readonly MBArrayList<Agent> _inactiveAgentsBuffer = new MBArrayList<Agent>();

	private readonly MBArrayList<Agent> _dropShieldBuffer = new MBArrayList<Agent>();

	private readonly MBArrayList<Agent> _dropWeaponBuffer = new MBArrayList<Agent>();

	private static float postureResetModifier = 0.75f;

	private static float shieldPostureResetModifier = 0.4f;

	[ThreadStatic]
	private static bool _inMeleeHitContext;

	public static void TryToDropShield(Agent victimAgent)
	{
		if (!agentsToDropShield.Contains(victimAgent))
		{
			agentsToDropShield.Add(victimAgent);
		}
	}

	public static void ResetPostureForAgent(ref Stance stance, float resetModifier)
	{
		if (stance != null)
		{
			stance.posture += stance.maxPosture * resetModifier;
			stance.posture = Math.Max(0f, stance.posture);
		}
	}

	private static void addPosturedamageVisual(Agent attackerAgent, Agent victimAgent)
	{
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Expected O, but got Unknown
		if (!global::RBMConfig.RBMConfig.postureEnabled || victimAgent == null || attackerAgent == null || (!victimAgent.IsPlayerControlled && !attackerAgent.IsPlayerControlled))
		{
			return;
		}
		Agent val = null;
		if (victimAgent.IsPlayerControlled)
		{
			val = attackerAgent;
			Stance value = null;
			if (AgentStances.values.TryGetValue(victimAgent, out value) && AgentStances.postureVisual != null && AgentStances.postureVisual._dataSource.ShowPlayerPostureStatus)
			{
				AgentStances.postureVisual._dataSource.PlayerPosture = (int)value.posture;
				AgentStances.postureVisual._dataSource.PlayerPostureMax = (int)value.maxPosture;
				AgentStances.postureVisual._dataSource.PlayerPostureText = ((int)value.posture).ToString();
				AgentStances.postureVisual._dataSource.PlayerPostureMaxText = ((int)value.maxPosture).ToString();
				AgentStances.postureVisual._dataSource.PlayerStamina = (int)value.stamina;
				AgentStances.postureVisual._dataSource.PlayerStaminaMax = (int)value.maxStamina;
				AgentStances.postureVisual._dataSource.PlayerStaminaText = ((int)value.stamina).ToString();
				AgentStances.postureVisual._dataSource.PlayerStaminaMaxText = ((int)value.maxStamina).ToString();
			}
		}
		else
		{
			val = victimAgent;
			Stance value2 = null;
			if (AgentStances.values.TryGetValue(attackerAgent, out value2) && AgentStances.postureVisual != null && AgentStances.postureVisual._dataSource.ShowPlayerPostureStatus)
			{
				AgentStances.postureVisual._dataSource.PlayerPosture = (int)value2.posture;
				AgentStances.postureVisual._dataSource.PlayerPostureMax = (int)value2.maxPosture;
				AgentStances.postureVisual._dataSource.PlayerPostureText = ((int)value2.posture).ToString();
				AgentStances.postureVisual._dataSource.PlayerPostureMaxText = ((int)value2.maxPosture).ToString();
				AgentStances.postureVisual._dataSource.PlayerStamina = (int)value2.stamina;
				AgentStances.postureVisual._dataSource.PlayerStaminaMax = (int)value2.maxStamina;
				AgentStances.postureVisual._dataSource.PlayerStaminaText = ((int)value2.stamina).ToString();
				AgentStances.postureVisual._dataSource.PlayerStaminaMaxText = ((int)value2.maxStamina).ToString();
			}
		}
		if (AgentStances.postureVisual == null)
		{
			return;
		}
		Stance value3 = null;
		if (!AgentStances.values.TryGetValue(val, out value3))
		{
			return;
		}
		AgentStances.postureVisual._dataSource.ShowEnemyStatus = true;
		AgentStances.postureVisual.affectedAgent = val;
		if (AgentStances.postureVisual._dataSource.ShowEnemyStatus && AgentStances.postureVisual.affectedAgent == val)
		{
			AgentStances.postureVisual.timer = AgentStances.postureVisual.DisplayTime;
			AgentStances.postureVisual._dataSource.EnemyPosture = (int)value3.posture;
			AgentStances.postureVisual._dataSource.EnemyPostureMax = (int)value3.maxPosture;
			AgentStances.postureVisual._dataSource.EnemyStamina = (int)value3.stamina;
			AgentStances.postureVisual._dataSource.EnemyStaminaMax = (int)value3.maxStamina;
			AgentStances.postureVisual._dataSource.EnemyHealth = (int)val.Health;
			AgentStances.postureVisual._dataSource.EnemyHealthMax = (int)val.HealthLimit;
			if (val.IsMount)
			{
				StanceVisualVM dataSource = AgentStances.postureVisual._dataSource;
				Agent riderAgent = val.RiderAgent;
				dataSource.EnemyName = ((riderAgent != null) ? riderAgent.Name : null) + " (" + ((object)new TextObject("{=mountnoun}Mount", (Dictionary<string, object>)null)).ToString() + ")";
			}
			else
			{
				AgentStances.postureVisual._dataSource.EnemyName = val.Name;
			}
		}
	}

	public static ActionIndexCache DecideAnimation(AttackCollisionData collisionData, bool isAttacker)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected I4, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		UsageDirection attackDirection = ((AttackCollisionData)(ref collisionData)).AttackDirection;
		UsageDirection val = attackDirection;
		switch ((int)val)
		{
		case 2:
			if (isAttacker)
			{
				return ActionIndexCache.act_stagger_left;
			}
			return ActionIndexCache.act_stagger_right;
		case 3:
			if (isAttacker)
			{
				return ActionIndexCache.act_stagger_right;
			}
			return ActionIndexCache.act_stagger_left;
		case 0:
		case 1:
			if (isAttacker)
			{
				return ActionIndexCache.act_stagger_forward;
			}
			return ActionIndexCache.act_stagger_backward;
		default:
			return ActionIndexCache.act_stagger_left;
		}
	}

	public static void forceStaggerAnimation(Agent agent, AttackCollisionData collisionData, float actionSpeed, bool isAttacker)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		int num = (agent.HasMount ? 1 : 0);
		ActionIndexCache val = DecideAnimation(collisionData, isAttacker);
		agent.SetActionChannel(num, ref val, false, (AnimFlags)0, 0f, actionSpeed, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
	}

	public static void forceTiredAnimation(Agent agent, AttackCollisionData collisionData, float actionSpeed, bool isAttacker)
	{
		agent.SetActionChannel(agent.HasMount ? 1 : 0, ref ActionIndexCache.act_pickup_down_begin_left_stance, false, (AnimFlags)0, 0f, actionSpeed, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
	}

	private static bool IsAgentInQuickStaminaRegen(Agent agent, Stance stance)
	{
		float num = 0.7f;
		if (stance.stamina >= num * stance.maxStamina)
		{
			return false;
		}
		float totalMissionTime = MBCommon.GetTotalMissionTime();
		if (totalMissionTime - agent.LastMeleeAttackTime > 10f && totalMissionTime - agent.LastMeleeHitTime > 10f && totalMissionTime - agent.LastRangedAttackTime > 10f && totalMissionTime - agent.LastRangedHitTime > 10f)
		{
			return true;
		}
		return false;
	}

	private static bool IsAgentInQuickPostureRegen(Agent agent)
	{
		float totalMissionTime = MBCommon.GetTotalMissionTime();
		if (totalMissionTime - agent.LastMeleeAttackTime > 10f && totalMissionTime - agent.LastMeleeHitTime > 10f && totalMissionTime - agent.LastRangedAttackTime > 10f && totalMissionTime - agent.LastRangedHitTime > 10f)
		{
			return true;
		}
		return false;
	}

	public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		if (!Mission.Current.IsFieldBattle || affectedAgent == null || affectedAgent.IsHuman)
		{
			return;
		}
		Vec2 val = affectedAgent.MovementVelocity;
		float length = ((Vec2)(ref val)).Length;
		if (length >= 5f)
		{
			List<Agent> list = new List<Agent>();
			Vec3 position = affectedAgent.Position;
			Vec2 asVec = ((Vec3)(ref position)).AsVec2;
			val = affectedAgent.GetMovementDirection();
			Vec2 val2 = asVec + ((Vec2)(ref val)).Normalized();
			ProximityMapSearchStruct val3 = AgentProximityMap.BeginSearch(Mission.Current, val2, 0f, true);
			while (((ProximityMapSearchStruct)(ref val3)).LastFoundAgent != null)
			{
				Agent lastFoundAgent = ((ProximityMapSearchStruct)(ref val3)).LastFoundAgent;
				if ((int)lastFoundAgent.CurrentMortalityState != 1 && !lastFoundAgent.HasMount)
				{
					list.Add(lastFoundAgent);
				}
				AgentProximityMap.FindNext(Mission.Current, ref val3);
			}
			foreach (Agent item in list)
			{
				item.SetActionChannel(0, ref ActionIndexCache.act_stagger_backward_3, false, (AnimFlags)0, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			}
		}
		((MissionBehavior)this).OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
	}

	public override void OnMissionTick(float dt)
	{
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Invalid comparison between Unknown and I4
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Invalid comparison between Unknown and I4
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Invalid comparison between Unknown and I4
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Invalid comparison between Unknown and I4
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Invalid comparison between Unknown and I4
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Invalid comparison between Unknown and I4
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Invalid comparison between Unknown and I4
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Invalid comparison between Unknown and I4
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Invalid comparison between Unknown and I4
		//IL_085b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Invalid comparison between Unknown and I4
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		((MissionBehavior)this).OnMissionTick(dt);
		if (!global::RBMConfig.RBMConfig.postureEnabled || !Mission.Current.AllowAiTicking)
		{
			return;
		}
		if (currentDtToUpdateAgents < timeToUpdateAgents)
		{
			currentDtToUpdateAgents += dt;
		}
		else
		{
			foreach (Agent item in (List<Agent>)(object)Mission.Current.Agents)
			{
				if (item.IsActive() && item.IsHuman)
				{
					item.UpdateAgentStats();
				}
			}
			currentDtToUpdateAgents = 0f;
		}
		currentDtToUpdateStaminaHealth += dt;
		if (currentDt < timeToCalc)
		{
			currentDt += dt;
			return;
		}
		_inactiveAgentsBuffer.Clear();
		foreach (KeyValuePair<Agent, Stance> value in AgentStances.values)
		{
			if (value.Key != null && value.Key.Mission != null && !value.Key.IsActive())
			{
				_inactiveAgentsBuffer.Add(value.Key);
				continue;
			}
			if (value.Key.IsPlayerControlled && AgentStances.postureVisual != null && AgentStances.postureVisual._dataSource.ShowPlayerPostureStatus)
			{
				AgentStances.postureVisual._dataSource.PlayerPosture = (int)value.Value.posture;
				AgentStances.postureVisual._dataSource.PlayerPostureMax = (int)value.Value.maxPosture;
				AgentStances.postureVisual._dataSource.PlayerPostureText = ((int)value.Value.posture).ToString();
				AgentStances.postureVisual._dataSource.PlayerPostureMaxText = ((int)value.Value.maxPosture).ToString();
				AgentStances.postureVisual._dataSource.PlayerStamina = (int)value.Value.stamina;
				AgentStances.postureVisual._dataSource.PlayerStaminaMax = (int)value.Value.maxStamina;
				AgentStances.postureVisual._dataSource.PlayerStaminaText = ((int)value.Value.stamina).ToString();
				AgentStances.postureVisual._dataSource.PlayerStaminaMaxText = ((int)value.Value.maxStamina).ToString();
			}
			if (value.Value.posture < value.Value.maxPosture)
			{
				if (global::RBMConfig.RBMConfig.postureGUIEnabled && AgentStances.postureVisual != null && AgentStances.postureVisual._dataSource.ShowEnemyStatus && AgentStances.postureVisual.affectedAgent == value.Key)
				{
					AgentStances.postureVisual._dataSource.EnemyPosture = (int)value.Value.posture;
					AgentStances.postureVisual._dataSource.EnemyPostureMax = (int)value.Value.maxPosture;
					AgentStances.postureVisual._dataSource.EnemyStamina = (int)value.Value.stamina;
					AgentStances.postureVisual._dataSource.EnemyStaminaMax = (int)value.Value.maxStamina;
				}
				if (IsAgentInQuickPostureRegen(value.Key))
				{
					value.Value.tickPostureRegen(30, 3f);
				}
				else
				{
					value.Value.tickPostureRegen();
				}
			}
			if (!global::RBMConfig.RBMConfig.staminaEnabled)
			{
				continue;
			}
			if (value.Value.stamina < value.Value.maxStamina)
			{
				if (IsAgentInQuickStaminaRegen(value.Key, value.Value))
				{
					value.Value.tickStaminaRegen(30, 3f);
				}
				else
				{
					value.Value.tickStaminaRegen();
				}
			}
			float num = value.Value.stamina / value.Value.maxStamina;
			if (currentDtToUpdateStaminaHealth > timeToCalcStaminaHealth && num > 0.85f)
			{
				value.Key.Health = Math.Min(value.Key.HealthLimit, value.Key.Health + 0.9f);
			}
		}
		if (currentDtToUpdateStaminaHealth > timeToCalcStaminaHealth)
		{
			currentDtToUpdateStaminaHealth = 0f;
		}
		foreach (Agent item2 in _inactiveAgentsBuffer)
		{
			AgentStances.values.Remove(item2);
		}
		foreach (KeyValuePair<Agent, FormationClass> item3 in agentsToChangeFormation)
		{
			if (item3.Key != null && item3.Key.Mission != null && item3.Key.IsActive() && item3.Key.Team != null)
			{
				item3.Key.Formation = item3.Key.Team.GetFormation(item3.Value);
				item3.Key.DisableScriptedMovement();
			}
		}
		agentsToChangeFormation.Clear();
		_dropShieldBuffer.Clear();
		for (int num2 = agentsToDropShield.Count - 1; num2 >= 0; num2--)
		{
			if (agentsToDropShield[num2] != null && agentsToDropShield[num2].Mission != null && agentsToDropShield[num2].IsActive())
			{
				ActionCodeType currentActionType = agentsToDropShield[num2].GetCurrentActionType(1);
				if ((int)currentActionType != 20 && (int)currentActionType != 16 && (int)currentActionType != 17 && (int)currentActionType != 31)
				{
					_dropShieldBuffer.Add(agentsToDropShield[num2]);
				}
			}
			else
			{
				_dropShieldBuffer.Add(agentsToDropShield[num2]);
			}
		}
		foreach (Agent item4 in _dropShieldBuffer)
		{
			if (item4 != null && item4.Mission != null && item4.IsActive())
			{
				EquipmentIndex offhandWieldedItemIndex = item4.GetOffhandWieldedItemIndex();
				if ((int)offhandWieldedItemIndex != -1)
				{
					item4.DropItem(offhandWieldedItemIndex, (WeaponClass)0);
					item4.UpdateAgentProperties();
				}
			}
			agentsToDropShield.Remove(item4);
		}
		_dropWeaponBuffer.Clear();
		for (int num3 = agentsToDropWeapon.Count - 1; num3 >= 0; num3--)
		{
			if (agentsToDropWeapon[num3] != null && agentsToDropWeapon[num3].Mission != null && agentsToDropWeapon[num3].IsActive())
			{
				ActionCodeType currentActionType2 = agentsToDropWeapon[num3].GetCurrentActionType(1);
				if ((int)currentActionType2 != 20 && (int)currentActionType2 != 16 && (int)currentActionType2 != 17 && (int)currentActionType2 != 31)
				{
					_dropWeaponBuffer.Add(agentsToDropWeapon[num3]);
				}
			}
			else
			{
				_dropWeaponBuffer.Add(agentsToDropWeapon[num3]);
			}
		}
		foreach (Agent item5 in _dropWeaponBuffer)
		{
			if (item5 != null && item5.Mission != null && item5.IsActive())
			{
				EquipmentIndex primaryWieldedItemIndex = item5.GetPrimaryWieldedItemIndex();
				if ((int)primaryWieldedItemIndex != -1)
				{
					item5.DropItem(primaryWieldedItemIndex, (WeaponClass)0);
					item5.UpdateAgentProperties();
				}
			}
			agentsToDropWeapon.Remove(item5);
		}
		currentDt = 0f;
	}

	public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon, in Blow blow, in AttackCollisionData attackCollisionData)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected I4, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected I4, but got Unknown
		((MissionBehavior)this).OnAgentHit(affectedAgent, affectorAgent, ref affectorWeapon, ref blow, ref attackCollisionData);
		if (affectedAgent == null || !affectedAgent.IsActive() || !affectedAgent.IsHuman || !global::RBMConfig.RBMConfig.postureEnabled)
		{
			return;
		}
		Stance value = null;
		AgentStances.values.TryGetValue(affectedAgent, out value);
		if (value == null)
		{
			return;
		}
		Blow val = blow;
		if (!((Blow)(ref val)).IsMissile)
		{
			return;
		}
		MissionWeapon val2 = affectorWeapon;
		if (((MissionWeapon)(ref val2)).CurrentUsageItem == null)
		{
			return;
		}
		AttackCollisionData val3 = attackCollisionData;
		bool flag = !((AttackCollisionData)(ref val3)).AttackBlockedWithShield;
		val2 = affectorWeapon;
		WeaponClass weaponClass = ((MissionWeapon)(ref val2)).CurrentUsageItem.WeaponClass;
		float num = 25f;
		float num2 = 100f;
		float num3 = 20f;
		float num4 = 70f;
		if (flag)
		{
			if ((int)blow.VictimBodyPart == 0 || (int)blow.VictimBodyPart == 0)
			{
				num = 50f;
				num2 = 200f;
			}
			WeaponClass val4 = weaponClass;
			WeaponClass val5 = val4;
			switch (val5 - 12)
			{
			case 0:
			case 1:
			case 4:
			case 5:
			case 10:
				value.posture = Math.Max(0f, value.posture - num);
				if (global::RBMConfig.RBMConfig.staminaEnabled)
				{
					value.reduceStamina(num * 2f);
				}
				break;
			case 9:
			case 11:
				value.posture = Math.Max(0f, value.posture - num2);
				if (global::RBMConfig.RBMConfig.staminaEnabled)
				{
					value.reduceStamina(num2 * 3f);
				}
				break;
			}
		}
		else
		{
			WeaponClass val6 = weaponClass;
			WeaponClass val7 = val6;
			switch (val7 - 12)
			{
			case 0:
			case 1:
			case 4:
			case 5:
			case 10:
				value.posture = Math.Max(0f, value.posture - num3);
				if (global::RBMConfig.RBMConfig.staminaEnabled)
				{
					value.reduceStamina(num3 * 2f);
				}
				break;
			case 9:
			case 11:
				value.posture = Math.Max(0f, value.posture - num4);
				if (global::RBMConfig.RBMConfig.staminaEnabled)
				{
					value.reduceStamina(num4 * 3f);
				}
				break;
			}
		}
		if (value.posture <= 0f)
		{
			value.posture = 0f;
			forceStaggerAnimation(affectedAgent, attackCollisionData, 0.85f, isAttacker: false);
			ResetPostureForAgent(ref value, postureResetModifier);
		}
		addPosturedamageVisual(affectorAgent, affectedAgent);
	}
}
