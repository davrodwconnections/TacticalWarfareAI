using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

public static class PostureDamage
{
	public enum MeleeHitType
	{
		None,
		AgentHit,
		WeaponBlock,
		WeaponParry,
		ShieldIncorrectBlock,
		ShieldBlock,
		ShieldParry,
		ChamberBlock
	}

	public const float POSTURE_RESET_MODIFIER = 0.75f;

	public const float SHIELD_POSTURE_RESET_MODIFIER = 1f;

	public const float BASE_ATTACK_COST = 20f;

	public const float BASE_DRAIN = 20f;

	public const float BASE_DEFENSE_COST = 20f;

	public const float BASE_REFLECT = 20f;

	public const float UNARMED_SWING_COST = 10f;

	public const float UNARMED_THRUST_COST = 10f;

	public const float UNARME_DOVERHEAD_COST = 10f;

	public const float UNARMED_SWING_DRAIN = 0f;

	public const float UNARMED_THRUST_DRAIN = 0f;

	public const float UNARMED_OVERHEAD_DRAIN = 0f;

	public const float UNARMED_BLOCK_COST = 20f;

	public const float UNARMED_PARRY_COST = 10f;

	public const float UNARMED_BLOCK_REFLECT = 0f;

	public const float UNARMED_PARRY_REFLECT = 0f;

	public const float ONEHANDEDSWORD_SWING_COST = -5f;

	public const float ONEHANDEDSWORD_THRUST_COST = -7f;

	public const float ONEHANDEDSWORD_OVERHEAD_COST = -3f;

	public const float ONEHANDEDSWORD_SWING_DRAIN = 10f;

	public const float ONEHANDEDSWORD_THRUST_DRAIN = 5f;

	public const float ONEHANDEDSWORD_OVERHEAD_DRAIN = 15f;

	public const float ONEHANDEDSWORD_BLOCK_COST = -20f;

	public const float ONEHANDEDSWORD_PARRY_COST = -30f;

	public const float ONEHANDEDSWORD_BLOCK_REFLECT = -15f;

	public const float ONEHANDEDSWORD_PARRY_REFLECT = 0f;

	public const float DAGGER_SWING_COST = -5f;

	public const float DAGGER_THRUST_COST = -7f;

	public const float DAGGER_OVERHEAD_COST = -3f;

	public const float DAGGER_SWING_DRAIN = 10f;

	public const float DAGGER_THRUST_DRAIN = 5f;

	public const float DAGGER_OVERHEAD_DRAIN = 15f;

	public const float DAGGER_BLOCK_COST = -15f;

	public const float DAGGER_PARRY_COST = -25f;

	public const float DAGGER_HIT_COST = 0f;

	public const float DAGGER_BLOCK_REFLECT = -20f;

	public const float DAGGER_PARRY_REFLECT = -5f;

	public const float TWOHANDEDSWORD_SWING_COST = -5f;

	public const float TWOHANDEDSWORD_THRUST_COST = -7f;

	public const float TWOHANDEDSWORD_OVERHEAD_COST = -3f;

	public const float TWOHANDEDSWORD_SWING_DRAIN = 27f;

	public const float TWOHANDEDSWORD_THRUST_DRAIN = 25f;

	public const float TWOHANDEDSWORD_OVERHEAD_DRAIN = 29f;

	public const float TWOHANDEDSWORD_BLOCK_COST = -25f;

	public const float TWOHANDEDSWORD_PARRY_COST = -35f;

	public const float TWOHANDEDSWORD_HIT_COST = 8f;

	public const float TWOHANDEDSWORD_BLOCK_REFLECT = -5f;

	public const float TWOHANDEDSWORD_PARRY_REFLECT = 10f;

	public const float ONEHANDEDAXE_SWING_COST = -2f;

	public const float ONEHANDEDAXE_THRUST_COST = -4f;

	public const float ONEHANDEDAXE_OVERHEAD_COST = 0f;

	public const float ONEHANDEDAXE_SWING_DRAIN = 13f;

	public const float ONEHANDEDAXE_THRUST_DRAIN = 7f;

	public const float ONEHANDEDAXE_OVERHEAD_DRAIN = 17f;

	public const float ONEHANDEDAXE_BLOCK_COST = -15f;

	public const float ONEHANDEDAXE_PARRY_COST = -25f;

	public const float ONEHANDEDAXE_HIT_COST = 5f;

	public const float ONEHANDEDAXE_BLOCK_REFLECT = -20f;

	public const float ONEHANDEDAXE_PARRY_REFLECT = 5f;

	public const float TWOHANDEDAXE_SWING_COST = -2f;

	public const float TWOHANDEDAXE_THRUST_COST = -4f;

	public const float TWOHANDEDAXE_OVERHEAD_COST = 0f;

	public const float TWOHANDEDAXE_SWING_DRAIN = 32f;

	public const float TWOHANDEDAXE_THRUST_DRAIN = 18f;

	public const float TWOHANDEDAXE_OVERHEAD_DRAIN = 32f;

	public const float TWOHANDEDAXE_BLOCK_COST = -20f;

	public const float TWOHANDEDAXE_PARRY_COST = -30f;

	public const float TWOHANDEDAXE_HIT_COST = 15f;

	public const float TWOHANDEDAXE_BLOCK_REFLECT = -15f;

	public const float TWOHANDEDAXE_PARRY_REFLECT = 20f;

	public const float MACE_SWING_COST = 0f;

	public const float MACE_THRUST_COST = -2f;

	public const float MACE_OVERHEAD_COST = 2f;

	public const float MACE_SWING_DRAIN = 15f;

	public const float MACE_THRUST_DRAIN = 10f;

	public const float MACE_OVERHEAD_DRAIN = 20f;

	public const float MACE_BLOCK_COST = -13f;

	public const float MACE_PARRY_COST = -23f;

	public const float MACE_HIT_COST = 10f;

	public const float MACE_BLOCK_REFLECT = -20f;

	public const float MACE_PARRY_REFLECT = -10f;

	public const float TWOHANDEDMACE_SWING_COST = 0f;

	public const float TWOHANDEDMACE_THRUST_COST = -2f;

	public const float TWOHANDEDMACE_OVERHEAD_COST = 2f;

	public const float TWOHANDEDMACE_SWING_DRAIN = 36f;

	public const float TWOHANDEDMACE_THRUST_DRAIN = 22f;

	public const float TWOHANDEDMACE_OVERHEAD_DRAIN = 36f;

	public const float TWOHANDEDMACE_BLOCK_COST = -17f;

	public const float TWOHANDEDMACE_PARRY_COST = -28f;

	public const float TWOHANDEDMACE_HIT_COST = 22f;

	public const float TWOHANDEDMACE_BLOCK_REFLECT = -15f;

	public const float TWOHANDEDMACE_PARRY_REFLECT = -10f;

	public const float ONEHANDEDPOLEARM_SWING_COST = -2f;

	public const float ONEHANDEDPOLEARM_THRUST_COST = -5f;

	public const float ONEHANDEDPOLEARM_OVERHEAD_COST = 1f;

	public const float ONEHANDEDPOLEARM_SWING_DRAIN = 0f;

	public const float ONEHANDEDPOLEARM_THRUST_DRAIN = 10f;

	public const float ONEHANDEDPOLEARM_OVERHEAD_DRAIN = 15f;

	public const float ONEHANDEDPOLEARM_BLOCK_COST = -10f;

	public const float ONEHANDEDPOLEARM_PARRY_COST = -25f;

	public const float ONEHANDEDPOLEARM_HIT_COST = 0f;

	public const float ONEHANDEDPOLEARM_BLOCK_REFLECT = -20f;

	public const float ONEHANDEDPOLEARM_PARRY_REFLECT = -15f;

	public const float TWOHANDEDPOLEARM_SWING_COST = -3f;

	public const float TWOHANDEDPOLEARM_THRUST_COST = -5f;

	public const float TWOHANDEDPOLEARM_OVERHEAD_COST = -1f;

	public const float TWOHANDEDPOLEARM_SWING_DRAIN = 29f;

	public const float TWOHANDEDPOLEARM_THRUST_DRAIN = 22f;

	public const float TWOHANDEDPOLEARM_OVERHEAD_DRAIN = 29f;

	public const float TWOHANDEDPOLEARM_BLOCK_COST = -20f;

	public const float TWOHANDEDPOLEARM_PARRY_COST = -30f;

	public const float TWOHANDEDPOLEARM_HIT_COST = 8f;

	public const float TWOHANDEDPOLEARM_BLOCK_REFLECT = -15f;

	public const float TWOHANDEDPOLEARM_PARRY_REFLECT = 0f;

	public const float SMALLSHIELD_INCORRECT_BLOCK_COST = -25f;

	public const float SMALLSHIELD_BLOCK_COST = -30f;

	public const float SMALLSHIELD_PARRY_COST = -40f;

	public const float SMALLSHIELD_HIT_COST = -5f;

	public const float SMALLSHIELD_INCORRECT_BLOCK_REFLECT = -20f;

	public const float SMALLSHIELD_BLOCK_REFLECT = -20f;

	public const float SMALLSHIELD_PARRY_REFLECT = -5f;

	public const float LARGESHIELD_INCORRECT_BLOCK_COST = -30f;

	public const float LARGESHIELD_BLOCK_COST = -35f;

	public const float LARGESHIELD_PARRY_COST = -45f;

	public const float LARGESHIELD_HIT_COST = -5f;

	public const float LARGESHIELD_INCORRECT_BLOCK_REFLECT = -20f;

	public const float LARGESHIELD_BLOCK_REFLECT = -20f;

	public const float LARGESHIELD_PARRY_REFLECT = -15f;

	public const float SHIELD_ON_BACK_HIT_COST = -10f;

	public const float SHIELD_ON_BACK_HIT_REFLECT = -20f;

	public const float AGENT_HIT_COST = -20f;

	public const float AGENT_HIT_REFLECT = -10f;

	public unsafe static string getWeaponClassString(WeaponClass wc)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		WeaponClass val = wc;
		WeaponClass val2 = val;
		if ((int)val2 <= 7)
		{
			if ((int)val2 != 1)
			{
				if ((int)val2 != 7)
				{
					goto IL_0094;
				}
				return ((object)(WeaponClass)6/*cast due to constrained. prefix*/).ToString().ToUpper();
			}
		}
		else
		{
			if ((int)val2 == 11)
			{
				goto IL_0063;
			}
			switch (val2 - 21)
			{
			case 1:
				break;
			case 2:
				goto IL_0063;
			case 0:
				return ((object)(WeaponClass)4/*cast due to constrained. prefix*/).ToString().ToUpper();
			default:
				goto IL_0094;
			}
		}
		return ((object)(WeaponClass)2/*cast due to constrained. prefix*/).ToString().ToUpper();
		IL_0063:
		return ((object)(WeaponClass)9/*cast due to constrained. prefix*/).ToString().ToUpper();
		IL_0094:
		return ((object)(*(WeaponClass*)(&wc))/*cast due to constrained. prefix*/).ToString().ToUpper();
	}

	public unsafe static float getDefenseCost(WeaponClass wc, MeleeHitType hitType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Invalid comparison between Unknown and I4
		float num = 20f;
		string text = (((int)wc == 0) ? "UNARMED" : ((object)(*(WeaponClass*)(&wc))/*cast due to constrained. prefix*/).ToString().ToUpper());
		try
		{
			switch (hitType)
			{
			case MeleeHitType.WeaponBlock:
			case MeleeHitType.ShieldBlock:
				num += (float)typeof(PostureDamage).GetField(text + "_BLOCK_COST").GetValue(null);
				break;
			case MeleeHitType.WeaponParry:
			case MeleeHitType.ShieldParry:
				num += (float)typeof(PostureDamage).GetField(text + "_PARRY_COST").GetValue(null);
				break;
			case MeleeHitType.AgentHit:
				num += -20f;
				break;
			case MeleeHitType.ShieldIncorrectBlock:
				num = (((int)wc != 28 && (int)wc != 29) ? (num + -10f) : (num + (float)typeof(PostureDamage).GetField(text + "_INCORRECT_BLOCK_COST").GetValue(null)));
				break;
			case MeleeHitType.ChamberBlock:
				num += (float)typeof(PostureDamage).GetField(text + "_PARRY_COST").GetValue(null) * 0.5f;
				break;
			default:
				num += 0f;
				break;
			}
		}
		catch
		{
			return num;
		}
		return num;
	}

	public unsafe static float getAttackDrain(WeaponClass wc, UsageDirection attackDirection, StrikeType strikeType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		float num = 20f;
		string text = (((int)wc == 0) ? "UNARMED" : ((object)(*(WeaponClass*)(&wc))/*cast due to constrained. prefix*/).ToString().ToUpper());
		try
		{
			num = (((int)strikeType != 0) ? (num + (float)typeof(PostureDamage).GetField(text + "_THRUST_DRAIN").GetValue(null)) : (((int)attackDirection != 0) ? (num + (float)typeof(PostureDamage).GetField(text + "_SWING_DRAIN").GetValue(null)) : (num + (float)typeof(PostureDamage).GetField(text + "_OVERHEAD_DRAIN").GetValue(null))));
		}
		catch
		{
			return num;
		}
		return num;
	}

	public unsafe static float getAttackCost(WeaponClass wc, UsageDirection attackDirection, StrikeType strikeType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		float num = 20f;
		string text = (((int)wc == 0) ? "UNARMED" : ((object)(*(WeaponClass*)(&wc))/*cast due to constrained. prefix*/).ToString().ToUpper());
		try
		{
			num = (((int)strikeType != 0) ? (num + (float)typeof(PostureDamage).GetField(text + "_THRUST_COST").GetValue(null)) : (((int)attackDirection != 0) ? (num + (float)typeof(PostureDamage).GetField(text + "_SWING_COST").GetValue(null)) : (num + (float)typeof(PostureDamage).GetField(text + "_OVERHEAD_COST").GetValue(null))));
		}
		catch
		{
			return num;
		}
		return num;
	}

	public unsafe static float getDefenseReflect(WeaponClass wc, MeleeHitType hitType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Invalid comparison between Unknown and I4
		float num = 20f;
		string text = (((int)wc == 0) ? "UNARMED" : ((object)(*(WeaponClass*)(&wc))/*cast due to constrained. prefix*/).ToString().ToUpper());
		try
		{
			switch (hitType)
			{
			case MeleeHitType.WeaponBlock:
			case MeleeHitType.ShieldBlock:
				num += (float)typeof(PostureDamage).GetField(text + "_BLOCK_REFLECT").GetValue(null);
				break;
			case MeleeHitType.WeaponParry:
			case MeleeHitType.ShieldParry:
				num += (float)typeof(PostureDamage).GetField(text + "_PARRY_REFLECT").GetValue(null);
				break;
			case MeleeHitType.ShieldIncorrectBlock:
				num = (((int)wc != 28 && (int)wc != 29) ? (num + -20f) : (num + (float)typeof(PostureDamage).GetField(text + "_INCORRECT_BLOCK_REFLECT").GetValue(null)));
				break;
			case MeleeHitType.ChamberBlock:
				num += (float)typeof(PostureDamage).GetField(text + "_PARRY_REFLECT").GetValue(null) * 2f;
				break;
			case MeleeHitType.AgentHit:
				num += -10f;
				break;
			default:
				num += 0f;
				break;
			}
		}
		catch
		{
			return num;
		}
		return num;
	}

	public static WeaponClass getDefenderWeaponClass(Agent agent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		WeaponClass result = (WeaponClass)0;
		MissionWeapon val = agent.WieldedOffhandWeapon;
		if (!((MissionWeapon)(ref val)).IsEmpty)
		{
			val = agent.WieldedOffhandWeapon;
			if (((MissionWeapon)(ref val)).IsShield())
			{
				val = agent.WieldedOffhandWeapon;
				if (((MissionWeapon)(ref val)).CurrentUsageItem != null)
				{
					val = agent.WieldedOffhandWeapon;
					result = ((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass;
				}
			}
			else
			{
				val = agent.WieldedWeapon;
				if (!((MissionWeapon)(ref val)).IsEmpty)
				{
					val = agent.WieldedWeapon;
					if (((MissionWeapon)(ref val)).CurrentUsageItem != null)
					{
						val = agent.WieldedWeapon;
						result = ((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass;
					}
				}
			}
		}
		else
		{
			val = agent.WieldedWeapon;
			if (!((MissionWeapon)(ref val)).IsEmpty)
			{
				val = agent.WieldedWeapon;
				if (((MissionWeapon)(ref val)).CurrentUsageItem != null)
				{
					val = agent.WieldedWeapon;
					result = ((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass;
				}
			}
		}
		return result;
	}

	public static WeaponClass getAttackerWeaponClass(Agent agent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		WeaponClass result = (WeaponClass)0;
		MissionWeapon wieldedWeapon = agent.WieldedWeapon;
		if (!((MissionWeapon)(ref wieldedWeapon)).IsEmpty)
		{
			wieldedWeapon = agent.WieldedWeapon;
			if (((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem != null)
			{
				wieldedWeapon = agent.WieldedWeapon;
				result = ((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem.WeaponClass;
			}
		}
		return result;
	}

	public static float getDefenderPostureDamage(Agent defender, Agent attacker, UsageDirection attackDirection, StrikeType strikeType, MeleeHitType hitType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		WeaponClass defenderWeaponClass = getDefenderWeaponClass(defender);
		WeaponClass attackerWeaponClass = getAttackerWeaponClass(attacker);
		float defenseCost = getDefenseCost(defenderWeaponClass, hitType);
		float attackDrain = getAttackDrain(attackerWeaponClass, attackDirection, strikeType);
		return defenseCost + attackDrain;
	}

	public static float getAttackerPostureDamage(Agent defender, Agent attacker, UsageDirection attackDirection, StrikeType strikeType, MeleeHitType hitType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		WeaponClass defenderWeaponClass = getDefenderWeaponClass(defender);
		WeaponClass attackerWeaponClass = getAttackerWeaponClass(attacker);
		float attackCost = getAttackCost(attackerWeaponClass, attackDirection, strikeType);
		float defenseReflect = getDefenseReflect(defenderWeaponClass, hitType);
		return attackCost + defenseReflect;
	}
}
