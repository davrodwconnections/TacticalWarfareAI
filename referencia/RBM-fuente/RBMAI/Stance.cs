using System;
using System.Collections.Generic;
using RBMConfig;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

public class Stance
{
	public const float PostureRegenRubberBandStrength = 0f;

	public const float StaminaRegenRubberBandStrength = 2.5f;

	public float posture;

	public float maxPosture = 100f;

	public float postureRegenPerTick = 0.01f;

	public float stamina;

	public float maxStamina = 1500f;

	public float staminaRegenPerTick = 0.01f;

	public Stance()
	{
		posture = maxPosture;
		stamina = maxStamina;
	}

	public static void InitializeStamina(Agent agent, ref Stance stance)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		float num = 1000f;
		int effectiveSkill = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, DefaultSkills.Athletics);
		float num2 = 500f;
		stance.maxStamina = num * (1f + 3f * ((float)effectiveSkill / num2));
		stance.stamina = num * (1f + 3f * ((float)effectiveSkill / num2));
		stance.staminaRegenPerTick = 0.03f * (1f + 2f * ((float)effectiveSkill / num2));
		float num3 = 0f;
		EquipmentElement val = agent.SpawnEquipment[(EquipmentIndex)5];
		if (!((EquipmentElement)(ref val)).IsEmpty)
		{
			val = agent.SpawnEquipment[(EquipmentIndex)5];
			num3 = ((EquipmentElement)(ref val)).GetModifiedBodyArmor();
		}
		if (num3 >= 30f)
		{
			stance.staminaRegenPerTick *= 0.5f;
		}
		if (agent.IsPlayerControlled)
		{
			stance.maxStamina *= global::RBMConfig.RBMConfig.playerPostureMultiplier;
			stance.staminaRegenPerTick *= global::RBMConfig.RBMConfig.playerPostureMultiplier;
		}
	}

	public static void InitializePosture(Agent agent, ref Stance stance)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		float num = stance.posture;
		float num2 = stance.maxPosture;
		float num3 = num / num2;
		int num4 = 0;
		EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
		if ((int)primaryWieldedItemIndex != -1)
		{
			num4 = agent.Equipment[primaryWieldedItemIndex].CurrentUsageIndex;
			MissionWeapon val = agent.Equipment[primaryWieldedItemIndex];
			ItemObject item = ((MissionWeapon)(ref val)).Item;
			int valueOrDefault = ((item == null) ? ((int?)null) : ((List<WeaponComponentData>)(object)item.Weapons)?.Count).GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				num4 = MBMath.ClampInt(num4, 0, valueOrDefault - 1);
			}
			val = agent.Equipment[primaryWieldedItemIndex];
			WeaponComponentData weaponComponentDataForUsage = ((MissionWeapon)(ref val)).GetWeaponComponentDataForUsage(num4);
			SkillObject relevantSkillFromWeaponClass = WeaponComponentData.GetRelevantSkillFromWeaponClass(weaponComponentDataForUsage.WeaponClass);
			int num5 = 0;
			if (relevantSkillFromWeaponClass != null)
			{
				num5 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, relevantSkillFromWeaponClass);
			}
			float num6 = 30f;
			float num7 = 20f;
			float num8 = 80f;
			float num9 = 500f;
			float num10 = 500f;
			float num11 = 0.016f;
			float num12 = 0.064f;
			float num13 = 1f;
			stance.maxPosture = num6;
			if (agent.HasMount)
			{
				int effectiveSkill = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, DefaultSkills.Riding);
				stance.maxPosture += num7 * (num13 + (float)effectiveSkill / num9) + num8 * (num13 + (float)num5 / num10);
				stance.postureRegenPerTick = num11 * (num13 + (float)effectiveSkill / num9) + num12 * (num13 + (float)num5 / num10);
			}
			else
			{
				int effectiveSkill2 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, DefaultSkills.Athletics);
				stance.maxPosture += num7 * (num13 + (float)effectiveSkill2 / num9) + num8 * (num13 + (float)num5 / num10);
				stance.postureRegenPerTick = num11 * (num13 + (float)effectiveSkill2 / num9) + num12 * (num13 + (float)num5 / num10);
			}
			if (agent.IsPlayerControlled)
			{
				stance.maxPosture *= global::RBMConfig.RBMConfig.playerPostureMultiplier;
				stance.postureRegenPerTick *= global::RBMConfig.RBMConfig.playerPostureMultiplier;
			}
			float num14 = Math.Max(0f, agent.SpawnEquipment.GetTotalWeightOfArmor(true) - 5f);
			stance.maxPosture += num14;
			stance.posture = stance.maxPosture * num3;
		}
	}

	public void reduceStamina(float value)
	{
		stamina = Math.Max(0f, stamina - value);
	}

	public void addStamina(float value)
	{
		stamina = Math.Min(maxStamina, stamina + value);
	}

	public void reducePosture(float value)
	{
		posture = Math.Max(0f, posture - value);
	}

	public void addPosture(float value)
	{
		posture = Math.Min(maxPosture, posture + value);
	}

	public float calcualteRubberBandFactor(float current, float max, float rubberBandStrength)
	{
		float num = 1f - current / max;
		return (float)Math.Pow(1f + num, rubberBandStrength);
	}

	public void tickStaminaRegen(int tickCount = 30, float multiplier = 1f)
	{
		float num = calcualteRubberBandFactor(stamina, maxStamina, 2.5f);
		float num2 = staminaRegenPerTick;
		num2 *= (float)tickCount;
		num2 *= multiplier;
		num2 *= num;
		addStamina(num2);
	}

	public void tickPostureRegen(int tickCount = 30, float multiplier = 1f)
	{
		float num = calcualteRubberBandFactor(posture, maxPosture, 0f);
		float num2 = postureRegenPerTick;
		num2 *= (float)tickCount;
		num2 *= multiplier;
		num2 *= num;
		addPosture(num2);
	}

	public Stance(float maxPosture, float regenPerTick, float maxStamina, float staminaRegenPerTick)
	{
		this.maxPosture = maxPosture;
		postureRegenPerTick = regenPerTick;
		posture = this.maxPosture;
		this.maxStamina = maxStamina;
		this.staminaRegenPerTick = staminaRegenPerTick;
		stamina = this.maxStamina;
	}
}
