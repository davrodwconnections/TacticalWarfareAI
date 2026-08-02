using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Helpers;
using JetBrains.Annotations;
using RBMConfig;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

public static class AgentAi
{
	[HarmonyPatch(typeof(AgentStatCalculateModel))]
	[HarmonyPatch("SetAiRelatedProperties")]
	private class OverrideSetAiRelatedProperties
	{
		private static readonly MethodInfo _getMeleeSkillMethod = typeof(AgentStatCalculateModel).GetMethod("GetMeleeSkill", BindingFlags.Instance | BindingFlags.NonPublic);

		private static readonly MBList<Agent> _nearbyEnemiesBuffer = new MBList<Agent>();

		private static void Postfix(Agent agent, ref AgentDrivenProperties agentDrivenProperties, WeaponComponentData equippedItem, WeaponComponentData secondaryItem, AgentStatCalculateModel __instance)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Invalid comparison between Unknown and I4
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Invalid comparison between Unknown and I4
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Invalid comparison between Unknown and I4
			//IL_0412: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Unknown result type (might be due to invalid IL or missing references)
			//IL_0423: Unknown result type (might be due to invalid IL or missing references)
			//IL_0428: Unknown result type (might be due to invalid IL or missing references)
			//IL_0431: Unknown result type (might be due to invalid IL or missing references)
			//IL_0438: Invalid comparison between Unknown and I4
			//IL_048b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0490: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b1: Invalid comparison between Unknown and I4
			//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_093d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0942: Unknown result type (might be due to invalid IL or missing references)
			//IL_0946: Unknown result type (might be due to invalid IL or missing references)
			bool flag = false;
			MissionWeapon val;
			if ((int)agent.GetOffhandWieldedItemIndex() != -1)
			{
				val = agent.Equipment[agent.GetOffhandWieldedItemIndex()];
				if ((int)((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass != 28)
				{
					val = agent.Equipment[agent.GetOffhandWieldedItemIndex()];
					if ((int)((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass != 29)
					{
						goto IL_006a;
					}
				}
				flag = true;
			}
			goto IL_006a;
			IL_006a:
			SkillObject val2 = ((equippedItem == null) ? DefaultSkills.Athletics : equippedItem.RelevantSkill);
			int relevantSkillLevel = (int)_getMeleeSkillMethod.Invoke(__instance, new object[3] { agent, equippedItem, secondaryItem });
			int effectiveSkill = __instance.GetEffectiveSkill(agent, val2);
			float num = Utilities.CalculateAILevel(agent, relevantSkillLevel);
			float num2 = Utilities.CalculateAILevel(agent, effectiveSkill);
			if (global::RBMConfig.RBMConfig.rbmCombatEnabled)
			{
				agentDrivenProperties.AiChargeHorsebackTargetDistFactor = 7f;
			}
			else
			{
				agentDrivenProperties.AiChargeHorsebackTargetDistFactor = 3.5f;
			}
			if (!global::RBMConfig.RBMConfig.vanillaCombatAi)
			{
				if (global::RBMConfig.RBMConfig.postureEnabled)
				{
					agentDrivenProperties.AIBlockOnDecideAbility = MBMath.ClampFloat(num * 2f, 0.3f, 1f);
					if (flag)
					{
						agentDrivenProperties.AIParryOnDecideAbility = MBMath.ClampFloat(num * 0.5f, 0f, 0.6f);
						agentDrivenProperties.AIAttackOnDecideChance = MBMath.ClampFloat(num * 0.3f, 0.1f, 0.15f);
						agentDrivenProperties.AIRealizeBlockingFromIncorrectSideAbility = MBMath.ClampFloat(num * 0.3f, 0f, 0.2f);
						agentDrivenProperties.AIDecideOnRealizeEnemyBlockingAttackAbility = MBMath.ClampFloat(num * 0.46f, 0f, 0.35f);
						agentDrivenProperties.AIAttackOnParryChance = MBMath.ClampFloat(num * 0.3f, 0.05f, 0.2f);
					}
					else
					{
						agentDrivenProperties.AIParryOnDecideAbility = MBMath.ClampFloat(num, 0.1f, 0.6f);
						agentDrivenProperties.AIAttackOnDecideChance = 0.15f;
						agentDrivenProperties.AIRealizeBlockingFromIncorrectSideAbility = MBMath.ClampFloat(num * 0.8f, 0.05f, 0.5f);
						agentDrivenProperties.AIDecideOnRealizeEnemyBlockingAttackAbility = MBMath.ClampFloat(num * 0.46f, 0f, 0.35f);
						agentDrivenProperties.AIAttackOnParryChance = MBMath.ClampFloat(num * 0.45f, 0.2f, 0.4f);
					}
					if (agent.HasMount)
					{
						agentDrivenProperties.AIAttackOnDecideChance = 0.3f;
					}
					agentDrivenProperties.AIDecideOnAttackChance = 0.5f;
					agentDrivenProperties.AiDefendWithShieldDecisionChanceValue = 1f;
					agentDrivenProperties.AiAttackCalculationMaxTimeFactor = num;
					agentDrivenProperties.AiRaiseShieldDelayTimeBase = MBMath.ClampFloat(-0.25f + num * 0.6f, -0.25f, -0.05f);
					agentDrivenProperties.AiAttackingShieldDefenseChance = 1f;
					agentDrivenProperties.AiAttackingShieldDefenseTimer = MBMath.ClampFloat(-0.3f + num * 0.6f, -0.3f, 0f);
				}
				else
				{
					agentDrivenProperties.AIBlockOnDecideAbility = MBMath.ClampFloat(0.1f + num * 0.6f, 0.2f, 0.45f);
					agentDrivenProperties.AIParryOnDecideAbility = MBMath.ClampFloat(num * 0.3f + 0.15f, 0.1f, 0.45f);
					agentDrivenProperties.AIRealizeBlockingFromIncorrectSideAbility = MBMath.ClampFloat(num * 0.3f - 0.05f, 0.01f, 0.25f);
					agentDrivenProperties.AIDecideOnRealizeEnemyBlockingAttackAbility = MBMath.ClampFloat(num + 0.1f, 0f, 0.95f);
					agentDrivenProperties.AIAttackOnParryChance = MBMath.ClampFloat(num * 0.4f, 0.1f, 0.3f);
					agentDrivenProperties.AIDecideOnAttackChance = MBMath.ClampFloat(num * 0.3f, 0.15f, 0.5f);
					agentDrivenProperties.AIAttackOnDecideChance = 0.5f;
				}
			}
			if (global::RBMConfig.RBMConfig.rbmCombatEnabled)
			{
				agentDrivenProperties.AiRangedHorsebackMissileRange = 0.35f;
			}
			else
			{
				agentDrivenProperties.AiRangedHorsebackMissileRange = 0.235f;
			}
			agentDrivenProperties.AiUseShieldAgainstEnemyMissileProbability = 0.95f;
			float num3 = 1f - num2;
			val = agent.WieldedWeapon;
			if (!((MissionWeapon)(ref val)).IsEmpty)
			{
				val = agent.WieldedWeapon;
				if ((int)((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass == 17)
				{
					agentDrivenProperties.AiShooterError = 0.015f - 0.007f * num2;
					AgentDrivenProperties obj = agentDrivenProperties;
					obj.WeaponMaxMovementAccuracyPenalty *= 0.33f;
					agentDrivenProperties.WeaponBestAccuracyWaitTime = 1f - 0.75f * num2;
					goto IL_0539;
				}
			}
			val = agent.WieldedWeapon;
			if (!((MissionWeapon)(ref val)).IsEmpty)
			{
				val = agent.WieldedWeapon;
				if ((int)((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass == 16)
				{
					agentDrivenProperties.AiShooterError = 0.015f - 0.015f * num2;
					AgentDrivenProperties obj2 = agentDrivenProperties;
					obj2.WeaponMaxMovementAccuracyPenalty *= 0.33f;
					agentDrivenProperties.WeaponBestAccuracyWaitTime = 2f - 1.5f * num2;
					goto IL_0539;
				}
			}
			agentDrivenProperties.AiShooterError = 0.01f - 0.01f * num2;
			AgentDrivenProperties obj3 = agentDrivenProperties;
			obj3.WeaponMaxMovementAccuracyPenalty *= 0.1f;
			agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.1f;
			goto IL_0539;
			IL_0539:
			if (!agent.IsRangedCached)
			{
				agentDrivenProperties.AIHoldingReadyMaxDuration = 1f;
				agentDrivenProperties.AIHoldingReadyVariationPercentage = 1f;
			}
			agentDrivenProperties.AiRangerLeadErrorMin = (float)((0.0 - (double)num3) * 0.349999994039536) + 0.3f;
			agentDrivenProperties.AiRangerLeadErrorMax = num3 * 0.2f + 0.3f;
			if (equippedItem != null && equippedItem.RelevantSkill == DefaultSkills.Bow)
			{
				if (agent.MountAgent != null)
				{
					agentDrivenProperties.AiRangerVerticalErrorMultiplier = MBMath.ClampFloat(0.025f - (float)effectiveSkill * 0.0001f, 0.01f, 0.025f);
					agentDrivenProperties.AiRangerHorizontalErrorMultiplier = MBMath.ClampFloat(0.025f - (float)effectiveSkill * 0.0001f, 0.01f, 0.025f);
					AgentDrivenProperties obj4 = agentDrivenProperties;
					obj4.WeaponMaxMovementAccuracyPenalty *= 0.25f;
					AgentDrivenProperties obj5 = agentDrivenProperties;
					obj5.WeaponMaxUnsteadyAccuracyPenalty *= 0.4f;
					agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.015f;
				}
				else
				{
					agentDrivenProperties.AiRangerVerticalErrorMultiplier = MBMath.ClampFloat(0.025f - (float)effectiveSkill * 0.0001f, 0.01f, 0.025f);
					agentDrivenProperties.AiRangerHorizontalErrorMultiplier = MBMath.ClampFloat(0.025f - (float)effectiveSkill * 0.0001f, 0.01f, 0.025f);
				}
			}
			else if (equippedItem != null && equippedItem.RelevantSkill == DefaultSkills.Crossbow)
			{
				if (agent.MountAgent != null)
				{
					agentDrivenProperties.AiRangerVerticalErrorMultiplier = MBMath.ClampFloat(0.02f - (float)effectiveSkill * 0.0001f, 0.005f, 0.02f);
					agentDrivenProperties.AiRangerHorizontalErrorMultiplier = MBMath.ClampFloat(0.02f - (float)effectiveSkill * 0.0001f, 0.005f, 0.02f);
					AgentDrivenProperties obj6 = agentDrivenProperties;
					obj6.WeaponMaxMovementAccuracyPenalty *= 0.2f;
					AgentDrivenProperties obj7 = agentDrivenProperties;
					obj7.WeaponMaxUnsteadyAccuracyPenalty *= 0.3f;
					agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.01f;
				}
				else
				{
					agentDrivenProperties.AiRangerVerticalErrorMultiplier = MBMath.ClampFloat(0.02f - (float)effectiveSkill * 0.0001f, 0.005f, 0.02f);
					agentDrivenProperties.AiRangerHorizontalErrorMultiplier = MBMath.ClampFloat(0.02f - (float)effectiveSkill * 0.0001f, 0.005f, 0.02f);
				}
			}
			else if (agent.MountAgent != null)
			{
				agentDrivenProperties.AiRangerVerticalErrorMultiplier = MBMath.ClampFloat(0.03f - (float)effectiveSkill * 0.0001f, 0.005f, 0.02f);
				agentDrivenProperties.AiRangerHorizontalErrorMultiplier = MBMath.ClampFloat(0.03f - (float)effectiveSkill * 0.0001f, 0.005f, 0.02f);
				AgentDrivenProperties obj8 = agentDrivenProperties;
				obj8.WeaponMaxMovementAccuracyPenalty *= 0.2f;
				AgentDrivenProperties obj9 = agentDrivenProperties;
				obj9.WeaponMaxUnsteadyAccuracyPenalty *= 0.3f;
				agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.01f;
			}
			else
			{
				agentDrivenProperties.AiRangerVerticalErrorMultiplier = MBMath.ClampFloat(0.03f - (float)effectiveSkill * 0.0001f, 0.005f, 0.02f);
				agentDrivenProperties.AiRangerHorizontalErrorMultiplier = MBMath.ClampFloat(0.03f - (float)effectiveSkill * 0.0001f, 0.005f, 0.02f);
			}
			agentDrivenProperties.AiShootFreq = MBMath.ClampFloat(num2 * 1.5f, 0.1f, 0.9f);
			if (agent.Formation != null && agent.Formation.QuerySystem.IsInfantryFormation && !agent.IsRangedCached)
			{
				agentDrivenProperties.ReloadMovementPenaltyFactor = 0.1f;
			}
			if (agent.IsRangedCached)
			{
				agent.SetScriptedCombatFlags((AISpecialCombatModeFlags)(agent.GetScriptedCombatFlags() | 0x400));
			}
			if (agent != null && agent.IsActive() && Mission.Current != null && Mission.Current.IsDeploymentFinished)
			{
				((List<Agent>)(object)_nearbyEnemiesBuffer).Clear();
				Mission current = Mission.Current;
				WorldPosition worldPosition = agent.GetWorldPosition();
				current.GetNearbyEnemyAgents(((WorldPosition)(ref worldPosition)).AsVec2, 2.5f, agent.Team, _nearbyEnemiesBuffer);
				if (((List<Agent>)(object)_nearbyEnemiesBuffer).Count > 0)
				{
					agent.AgentDrivenProperties.AiWeaponFavorMultiplierMelee = 55f;
				}
				else
				{
					agent.AgentDrivenProperties.AiWeaponFavorMultiplierPolearm = 35f;
				}
			}
			agentDrivenProperties.SetStat((DrivenProperty)59, 1f);
			agentDrivenProperties.MissileSpeedMultiplier = 1f;
			if (agent.IsRangedCached)
			{
				agentDrivenProperties.AiUseShieldAgainstEnemyMissileProbability = 0f;
				agentDrivenProperties.AiFacingMissileWatch = 0f;
				agentDrivenProperties.AiFlyingMissileCheckRadius = 0f;
			}
			if (global::RBMConfig.RBMConfig.postureEnabled)
			{
				Stance value = null;
				AgentStances.values.TryGetValue(agent, out value);
				if (agent != null && value != null)
				{
					float num4 = value.stamina / value.maxStamina;
					AgentDrivenProperties obj10 = agentDrivenProperties;
					obj10.HandlingMultiplier *= MBMath.Lerp(0.5f, 1f, num4, 1E-05f);
					agentDrivenProperties.OffhandWeaponDefendSpeedMultiplier = MBMath.Lerp(0.5f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj11 = agentDrivenProperties;
					obj11.MaxSpeedMultiplier *= MBMath.Lerp(0.85f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj12 = agentDrivenProperties;
					obj12.SwingSpeedMultiplier *= MBMath.Lerp(0.85f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj13 = agentDrivenProperties;
					obj13.ThrustOrRangedReadySpeedMultiplier *= MBMath.Lerp(0.85f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj14 = agentDrivenProperties;
					obj14.ReloadSpeed *= MBMath.Lerp(0.8f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj15 = agentDrivenProperties;
					obj15.WeaponMaxMovementAccuracyPenalty *= MBMath.Lerp(1.15f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj16 = agentDrivenProperties;
					obj16.WeaponMaxUnsteadyAccuracyPenalty *= MBMath.Lerp(1.15f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj17 = agentDrivenProperties;
					obj17.WeaponBestAccuracyWaitTime *= MBMath.Lerp(1.3f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj18 = agentDrivenProperties;
					obj18.AIRealizeBlockingFromIncorrectSideAbility *= MBMath.Lerp(0.85f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj19 = agentDrivenProperties;
					obj19.AIDecideOnRealizeEnemyBlockingAttackAbility *= MBMath.Lerp(0.85f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj20 = agentDrivenProperties;
					obj20.AIAttackOnParryChance *= MBMath.Lerp(0.85f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj21 = agentDrivenProperties;
					obj21.AIDecideOnAttackChance *= MBMath.Lerp(0.85f, 1f, num4, 1E-05f);
					AgentDrivenProperties obj22 = agentDrivenProperties;
					obj22.AiAttackCalculationMaxTimeFactor *= MBMath.Lerp(0.85f, 1f, num4, 1E-05f);
				}
			}
		}
	}

	[HarmonyPatch(typeof(SandboxAgentStatCalculateModel))]
	[HarmonyPatch("SetWeaponSkillEffectsOnAgent")]
	internal class SetWeaponSkillEffectsOnAgentPatch
	{
		private static void AddToStat(ref ExplainedNumber stat, EffectIncrementType effectIncrementType, float number, TextObject text)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			if ((int)effectIncrementType != 0)
			{
				if ((int)effectIncrementType == 1)
				{
					((ExplainedNumber)(ref stat)).AddFactor(number, text);
				}
			}
			else
			{
				((ExplainedNumber)(ref stat)).Add(number, text, (TextObject)null);
			}
		}

		private static bool Prefix(ref SandboxAgentStatCalculateModel __instance, ref Agent agent, ref AgentDrivenProperties agentDrivenProperties, WeaponComponentData equippedWeaponComponent)
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			BasicCharacterObject character = agent.Character;
			CharacterObject val = (CharacterObject)(object)((character is CharacterObject) ? character : null);
			float swingSpeedMultiplier = agentDrivenProperties.SwingSpeedMultiplier;
			float thrustOrRangedReadySpeedMultiplier = agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier;
			float reloadSpeed = agentDrivenProperties.ReloadSpeed;
			if (val != null && equippedWeaponComponent != null)
			{
				int num = ((AgentStatCalculateModel)__instance).GetEffectiveSkill(agent, equippedWeaponComponent.RelevantSkill);
				ExplainedNumber stat = default(ExplainedNumber);
				((ExplainedNumber)(ref stat))._002Ector(swingSpeedMultiplier, false, (TextObject)null);
				ExplainedNumber stat2 = default(ExplainedNumber);
				((ExplainedNumber)(ref stat2))._002Ector(thrustOrRangedReadySpeedMultiplier, false, (TextObject)null);
				ExplainedNumber val2 = default(ExplainedNumber);
				((ExplainedNumber)(ref val2))._002Ector(reloadSpeed, false, (TextObject)null);
				if (equippedWeaponComponent.RelevantSkill == DefaultSkills.OneHanded)
				{
					if (num > 150)
					{
						num = 150;
					}
					float skillEffectValue = DefaultSkillEffects.OneHandedSpeed.GetSkillEffectValue(num);
					AddToStat(ref stat, DefaultSkillEffects.OneHandedSpeed.IncrementType, skillEffectValue, ((ExplainedNumber)(ref stat)).IncludeDescriptions ? GameTexts.FindText("role", ((object)DefaultSkillEffects.OneHandedSpeed.Role/*cast due to constrained. prefix*/).ToString()) : null);
					AddToStat(ref stat2, DefaultSkillEffects.OneHandedSpeed.IncrementType, skillEffectValue, ((ExplainedNumber)(ref stat2)).IncludeDescriptions ? GameTexts.FindText("role", ((object)DefaultSkillEffects.OneHandedSpeed.Role/*cast due to constrained. prefix*/).ToString()) : null);
				}
				else if (equippedWeaponComponent.RelevantSkill == DefaultSkills.TwoHanded)
				{
					if (num > 150)
					{
						num = 150;
					}
					float skillEffectValue2 = DefaultSkillEffects.TwoHandedSpeed.GetSkillEffectValue(num);
					AddToStat(ref stat, DefaultSkillEffects.TwoHandedSpeed.IncrementType, skillEffectValue2, ((ExplainedNumber)(ref stat)).IncludeDescriptions ? GameTexts.FindText("role", ((object)DefaultSkillEffects.OneHandedSpeed.Role/*cast due to constrained. prefix*/).ToString()) : null);
					AddToStat(ref stat2, DefaultSkillEffects.TwoHandedSpeed.IncrementType, skillEffectValue2, ((ExplainedNumber)(ref stat2)).IncludeDescriptions ? GameTexts.FindText("role", ((object)DefaultSkillEffects.OneHandedSpeed.Role/*cast due to constrained. prefix*/).ToString()) : null);
				}
				else if (equippedWeaponComponent.RelevantSkill == DefaultSkills.Polearm)
				{
					if (num > 150)
					{
						num = 150;
					}
					float skillEffectValue3 = DefaultSkillEffects.PolearmSpeed.GetSkillEffectValue(num);
					AddToStat(ref stat, DefaultSkillEffects.PolearmSpeed.IncrementType, skillEffectValue3, ((ExplainedNumber)(ref stat)).IncludeDescriptions ? GameTexts.FindText("role", ((object)DefaultSkillEffects.OneHandedSpeed.Role/*cast due to constrained. prefix*/).ToString()) : null);
					AddToStat(ref stat2, DefaultSkillEffects.PolearmSpeed.IncrementType, skillEffectValue3, ((ExplainedNumber)(ref stat2)).IncludeDescriptions ? GameTexts.FindText("role", ((object)DefaultSkillEffects.OneHandedSpeed.Role/*cast due to constrained. prefix*/).ToString()) : null);
				}
				else if (equippedWeaponComponent.RelevantSkill == DefaultSkills.Crossbow)
				{
					SkillHelper.AddSkillBonusForCharacter(DefaultSkillEffects.CrossbowReloadSpeed, val, ref val2);
				}
				else if (equippedWeaponComponent.RelevantSkill == DefaultSkills.Throwing)
				{
					SkillHelper.AddSkillBonusForCharacter(DefaultSkillEffects.ThrowingSpeed, val, ref stat2);
				}
				agentDrivenProperties.SwingSpeedMultiplier = ((ExplainedNumber)(ref stat)).ResultNumber;
				agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = ((ExplainedNumber)(ref stat2)).ResultNumber;
				agentDrivenProperties.ReloadSpeed = ((ExplainedNumber)(ref val2)).ResultNumber;
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(ArrangementOrder))]
	[HarmonyPatch("GetShieldDirectionOfUnit")]
	internal class HoldTheDoor
	{
		private static void Postfix(ref UsageDirection __result, Formation formation, Agent unit, ArrangementOrderEnum orderEnum)
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Invalid comparison between Unknown and I4
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Invalid comparison between Unknown and I4
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Invalid comparison between Unknown and I4
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Invalid comparison between Unknown and I4
			if (unit.IsDetachedFromFormation)
			{
				__result = (UsageDirection)(-1);
				return;
			}
			if (Mission.Current != null && Mission.Current.IsSiegeBattle && unit.Team != null && unit.IsActive() && unit.Team.IsAttacker && !unit.IsRangedCached && unit.HasShieldCached && !IsActivelyAttacking(unit) && (int)__result == -1)
			{
				__result = (UsageDirection)4;
			}
			bool flag = true;
			if ((int)orderEnum != 0)
			{
				if ((int)orderEnum == 5)
				{
					if ((int)unit.Formation.FiringOrder.OrderEnum != 1)
					{
						bool flag2 = unit.Equipment.HasAnyWeaponWithFlags((WeaponFlags)1024);
						bool flag3 = unit.Equipment.HasAnyWeaponWithFlags((WeaponFlags)16);
						if (flag2 || flag3)
						{
							flag = false;
						}
					}
					if (flag)
					{
						if (((IFormationUnit)unit).FormationRankIndex == 0)
						{
							__result = (UsageDirection)5;
						}
						else if (formation.Arrangement.GetNeighborUnitOfLeftSide((IFormationUnit)(object)unit) == null)
						{
							__result = (UsageDirection)6;
						}
						else if (formation.Arrangement.GetNeighborUnitOfRightSide((IFormationUnit)(object)unit) == null)
						{
							__result = (UsageDirection)7;
						}
						else
						{
							__result = (UsageDirection)4;
						}
					}
					else
					{
						__result = (UsageDirection)(-1);
					}
					return;
				}
				if ((int)orderEnum != 7)
				{
					return;
				}
			}
			if ((int)unit.Formation.FiringOrder.OrderEnum != 1)
			{
				bool flag4 = unit.Equipment.HasAnyWeaponWithFlags((WeaponFlags)1024);
				bool flag5 = unit.Equipment.HasAnyWeaponWithFlags((WeaponFlags)16);
				if (flag4 || flag5)
				{
					flag = false;
				}
			}
			if (flag)
			{
				if (((IFormationUnit)unit).FormationRankIndex == 0)
				{
					__result = (UsageDirection)5;
				}
				else
				{
					__result = (UsageDirection)4;
				}
			}
			else
			{
				__result = (UsageDirection)(-1);
			}
		}
	}

	[HarmonyPatch(typeof(Agent))]
	[HarmonyPatch("UpdateLastAttackAndHitTimes")]
	internal class UpdateLastAttackAndHitTimesFix
	{
		private static readonly PropertyInfo _lastRangedHitTime = typeof(Agent).GetProperty("LastRangedHitTime");

		private static readonly PropertyInfo _lastRangedAttackTime = typeof(Agent).GetProperty("LastRangedAttackTime");

		private static readonly PropertyInfo _lastMeleeHitTime = typeof(Agent).GetProperty("LastMeleeHitTime");

		private static readonly PropertyInfo _lastMeleeAttackTime = typeof(Agent).GetProperty("LastMeleeAttackTime");

		private static bool Prefix(ref Agent __instance, Agent attackerAgent, bool isMissile)
		{
			float totalMissionTime = MBCommon.GetTotalMissionTime();
			if (isMissile)
			{
				_lastRangedHitTime.SetValue(__instance, totalMissionTime, BindingFlags.NonPublic | BindingFlags.SetProperty, null, null, null);
			}
			else
			{
				_lastMeleeHitTime.SetValue(__instance, totalMissionTime, BindingFlags.NonPublic | BindingFlags.SetProperty, null, null, null);
			}
			if (attackerAgent != __instance && attackerAgent != null)
			{
				if (isMissile)
				{
					_lastRangedAttackTime.SetValue(attackerAgent, totalMissionTime, BindingFlags.NonPublic | BindingFlags.SetProperty, null, null, null);
				}
				else
				{
					_lastMeleeAttackTime.SetValue(attackerAgent, totalMissionTime, BindingFlags.NonPublic | BindingFlags.SetProperty, null, null, null);
				}
			}
			if (!__instance.IsHuman && __instance.RiderAgent != null)
			{
				if (isMissile)
				{
					_lastRangedHitTime.SetValue(__instance.RiderAgent, totalMissionTime, BindingFlags.NonPublic | BindingFlags.SetProperty, null, null, null);
				}
				else
				{
					_lastMeleeHitTime.SetValue(__instance.RiderAgent, totalMissionTime, BindingFlags.NonPublic | BindingFlags.SetProperty, null, null, null);
				}
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(Agent))]
	[HarmonyPatch("IsInWater")]
	internal class IsInWaterFix
	{
		private static bool Prefix(ref Agent __instance, ref bool __result)
		{
			if (Mission.Current != null && Mission.Current.IsFieldBattle)
			{
				__result = false;
				return false;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(HumanAIComponent))]
	[HarmonyPatch("OnTick")]
	public static class OnTickPatch
	{
		public static Dictionary<Agent, float> itemPickupDistanceStorage = new Dictionary<Agent, float>();

		private static void Postfix(ref SpawnedItemEntity ____itemToPickUp, ref Agent ___Agent)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Invalid comparison between Unknown and I4
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			WorldPosition worldPosition;
			if (___Agent.IsActive() && Mission.Current != null && Utilities.IsBannerBearer(___Agent))
			{
				MBList<Agent> val = new MBList<Agent>();
				Mission current = Mission.Current;
				worldPosition = ___Agent.GetWorldPosition();
				val = current.GetNearbyEnemyAgents(((WorldPosition)(ref worldPosition)).AsVec2, 5f, ___Agent.Team, val);
				((List<Agent>)(object)val).RemoveAll((Predicate<Agent>)((Agent a) => a.IsRunningAway));
				if (((List<Agent>)(object)val).Count == 0)
				{
					___Agent.InvalidateTargetAgent();
				}
			}
			float totalMissionTime = MBCommon.GetTotalMissionTime();
			if (___Agent.IsActive() && ___Agent.HasMount)
			{
				MBList<Agent> val2 = new MBList<Agent>();
				Mission current2 = Mission.Current;
				worldPosition = ___Agent.GetWorldPosition();
				val2 = current2.GetNearbyAgents(((WorldPosition)(ref worldPosition)).AsVec2, 1.25f, val2);
				((List<Agent>)(object)val2).RemoveAll((Predicate<Agent>)((Agent a) => a.HasMount));
				if (((IEnumerable<Agent>)val2).Count() >= 3)
				{
					Agent obj = ___Agent;
					obj.EventControlFlags = (EventControlFlag)(obj.EventControlFlags & -458753);
					Agent obj2 = ___Agent;
					obj2.EventControlFlags = (EventControlFlag)(obj2.EventControlFlags | 0x10000);
					Agent obj3 = ___Agent;
					Vec3 lookDirection = ___Agent.LookDirection;
					obj3.MovementInputVector = ((Vec3)(ref lookDirection)).AsVec2 * 2f;
				}
			}
			if (AgentComponentExtensions.GetMorale(___Agent) > 0f && totalMissionTime - ___Agent.LastMeleeHitTime > 10f)
			{
				CommonAIComponent commonAIComponent = ___Agent.CommonAIComponent;
				if (commonAIComponent != null)
				{
					commonAIComponent.StopRetreating();
				}
			}
			if (____itemToPickUp == null || (___Agent.AIStateFlags & 0x10) <= 0)
			{
				return;
			}
			float num = MissionGameModels.Current.AgentStatCalculateModel.GetInteractionDistance(___Agent) * 3f;
			WorldFrame userFrameForAgent = ((UsableMissionObject)____itemToPickUp).GetUserFrameForAgent(___Agent);
			ref WorldPosition origin = ref userFrameForAgent.Origin;
			Vec3 position = ___Agent.Position;
			float num2 = ((WorldPosition)(ref origin)).DistanceSquaredWithLimit(ref position, num * num + 1E-05f);
			if (!itemPickupDistanceStorage.TryGetValue(___Agent, out var value))
			{
				itemPickupDistanceStorage[___Agent] = num2;
				return;
			}
			if (Math.Abs(num2 - value) < 1E-05f)
			{
				___Agent.StopUsingGameObject(false, (StopUsingGameObjectFlags)1);
				itemPickupDistanceStorage.Remove(___Agent);
			}
			itemPickupDistanceStorage[___Agent] = num2;
		}
	}

	[HarmonyPatch(typeof(Mission))]
	[HarmonyPatch("OnAgentShootMissile")]
	[UsedImplicitly]
	[MBCallback(null, false)]
	internal class OverrideOnAgentShootMissile
	{
		private static bool Prefix(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, ref Vec3 velocity, Mat3 orientation, bool hasRigidBody, bool isPrimaryWeaponShot, int forcedMissileIndex, Mission __instance)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Invalid comparison between Unknown and I4
			MissionWeapon val = shooterAgent.Equipment[weaponIndex];
			WeaponStatsData[] weaponStatsData = ((MissionWeapon)(ref val)).GetWeaponStatsData();
			if (!global::RBMConfig.RBMConfig.rbmCombatEnabled && (int)Mission.Current.MissionTeamAIType == 1 && !shooterAgent.IsMainAgent && (weaponStatsData[0].WeaponClass == 23 || weaponStatsData[0].WeaponClass == 21))
			{
				if (!shooterAgent.HasMount)
				{
					velocity.z -= 1.4f;
				}
				else
				{
					velocity.z -= 2f;
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Formation))]
	[HarmonyPatch("ApplyActionOnEachUnit", new Type[]
	{
		typeof(Action<Agent>),
		typeof(Agent)
	})]
	internal class ApplyActionOnEachUnitPatch
	{
		private static bool Prefix(ref Action<Agent> action, ref Agent ignoreAgent, ref Formation __instance)
		{
			try
			{
				__instance.ApplyActionOnEachUnitViaBackupList(action);
				return false;
			}
			catch (Exception)
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(CustomBattleApplyWeatherEffectsModel))]
	[HarmonyPatch("ApplyWeatherEffects")]
	public class OverrideApplyWeatherEffectsCustomBattle
	{
		private static bool Prefix()
		{
			return NeutralizeWeatherEffects();
		}
	}

	[HarmonyPatch(typeof(SandboxApplyWeatherEffectsModel))]
	[HarmonyPatch("ApplyWeatherEffects")]
	public class OverrideApplyWeatherEffectsSandbox
	{
		private static bool Prefix()
		{
			return NeutralizeWeatherEffects();
		}
	}

	[HarmonyPatch(typeof(Mission))]
	[HarmonyPatch("ChargeDamageCallback")]
	[UsedImplicitly]
	[MBCallback(null, false)]
	internal class ChargeDamageCallbackPatch
	{
		private static void Postfix(ref AttackCollisionData collisionData, Blow blow, Agent attacker, Agent victim, Mission __instance)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Invalid comparison between Unknown and I4
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			if (attacker.RiderAgent != null)
			{
				Agent riderAgent = attacker.RiderAgent;
				riderAgent.EventControlFlags = (EventControlFlag)(riderAgent.EventControlFlags & -458753);
				Agent riderAgent2 = attacker.RiderAgent;
				riderAgent2.EventControlFlags = (EventControlFlag)(riderAgent2.EventControlFlags | 0x10000);
			}
			if (attacker.RiderAgent != null && victim != null && victim.Character != null && Mission.Current != null && (Mission.Current.IsFieldBattle || Mission.Current.IsSallyOutBattle) && attacker.IsEnemyOf(victim))
			{
				bool flag = ((Enum)blow.BlowFlag).HasFlag((Enum)(object)(BlowFlags)32);
				bool flag2 = ((Enum)blow.BlowFlag).HasFlag((Enum)(object)(BlowFlags)16);
				int battleTier = victim.Character.GetBattleTier();
				Vec2 asVec = ((Vec3)(ref blow.Direction)).AsVec2;
				Vec2 val = ((Vec2)(ref asVec)).Normalized();
				Vec3 lookDirection = victim.LookDirection;
				asVec = ((Vec3)(ref lookDirection)).AsVec2;
				Vec2 val2 = ((Vec2)(ref asVec)).Normalized();
				float num = Vec2.DotProduct(val, val2);
				bool flag3 = num > 0f;
				if (flag)
				{
					if (flag3)
					{
						CommonAIComponent commonAIComponent = victim.CommonAIComponent;
						if (commonAIComponent != null)
						{
							commonAIComponent.Retreat(false);
						}
					}
					else if (MBRandom.RandomInt(2) == 0)
					{
						CommonAIComponent commonAIComponent2 = victim.CommonAIComponent;
						if (commonAIComponent2 != null)
						{
							commonAIComponent2.Retreat(false);
						}
					}
				}
				else if (flag2)
				{
					if (flag3)
					{
						if (MBRandom.RandomInt(2) == 0)
						{
							CommonAIComponent commonAIComponent3 = victim.CommonAIComponent;
							if (commonAIComponent3 != null)
							{
								commonAIComponent3.Retreat(false);
							}
						}
					}
					else
					{
						int num2 = Math.Max(2, 1 + battleTier);
						if (MBRandom.RandomInt(num2) == 0)
						{
							CommonAIComponent commonAIComponent4 = victim.CommonAIComponent;
							if (commonAIComponent4 != null)
							{
								commonAIComponent4.Retreat(false);
							}
						}
					}
				}
				if (!flag2 && !flag)
				{
					blow.BaseMagnitude = 0f;
					blow.MovementSpeedDamageModifier = collisionData.MovementSpeedDamageModifier;
					blow.InflictedDamage = 0;
					blow.SelfInflictedDamage = 0;
					blow.AbsorbedByArmor = 0f;
					blow.DamageCalculated = true;
					ref BlowFlags blowFlag = ref blow.BlowFlag;
					blowFlag = (BlowFlags)((uint)blowFlag | 0x10u);
					WeakGameEntity invalid = WeakGameEntity.Invalid;
					Blow val3 = blow;
					MissionWeapon val4 = default(MissionWeapon);
					victim.RegisterBlow(blow, ref collisionData);
					foreach (MissionBehavior missionBehavior in __instance.MissionBehaviors)
					{
						missionBehavior.OnRegisterBlow(attacker, victim, WeakGameEntity.Invalid, blow, ref collisionData, ref val4);
					}
				}
			}
			if (attacker.RiderAgent == null || attacker.IsEnemyOf(victim) || (int)victim.CurrentMortalityState == 1)
			{
				return;
			}
			blow.BaseMagnitude = 0f;
			blow.MovementSpeedDamageModifier = collisionData.MovementSpeedDamageModifier;
			blow.InflictedDamage = 0;
			blow.SelfInflictedDamage = 0;
			blow.AbsorbedByArmor = 0f;
			blow.DamageCalculated = true;
			ref BlowFlags blowFlag2 = ref blow.BlowFlag;
			blowFlag2 = (BlowFlags)((uint)blowFlag2 | 0x10u);
			WeakGameEntity invalid2 = WeakGameEntity.Invalid;
			Blow val5 = blow;
			MissionWeapon val6 = default(MissionWeapon);
			victim.RegisterBlow(blow, ref collisionData);
			foreach (MissionBehavior missionBehavior2 in __instance.MissionBehaviors)
			{
				missionBehavior2.OnRegisterBlow(attacker, victim, WeakGameEntity.Invalid, blow, ref collisionData, ref val6);
			}
		}
	}

	public static bool IsActivelyAttacking(Agent agent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		UsageDirection attackDirection = agent.AttackDirection;
		UsageDirection val = attackDirection;
		if (val - 1 <= 3 || (int)val == 9)
		{
			return true;
		}
		ActionCodeType currentActionType = agent.GetCurrentActionType(1);
		if ((int)currentActionType == 19 || (int)currentActionType == 16 || (int)currentActionType == 17)
		{
			return true;
		}
		return false;
	}

	private static bool NeutralizeWeatherEffects()
	{
		Scene scene = Mission.Current.Scene;
		if ((NativeObject)(object)scene != (NativeObject)null)
		{
			Mission.Current.SetBowMissileSpeedModifier(1f);
			Mission.Current.SetCrossbowMissileSpeedModifier(1f);
			Mission.Current.SetMissileRangeModifier(1f);
		}
		return false;
	}
}
