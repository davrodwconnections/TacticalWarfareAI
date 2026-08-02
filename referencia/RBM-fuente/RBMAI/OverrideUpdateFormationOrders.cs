using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(Agent))]
internal class OverrideUpdateFormationOrders
{
	[HarmonyPrefix]
	[HarmonyPatch("UpdateFormationOrders")]
	private unsafe static bool PrefixUpdateFormationOrders(ref Agent __instance)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.Formation != null && __instance.IsAIControlled)
		{
			MovementOrder readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)__instance.Formation.GetReadonlyMovementOrderReference());
			if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType == 5)
			{
				if ((int)__instance.Formation.ArrangementOrder.OrderEnum == 7 || (int)__instance.Formation.ArrangementOrder.OrderEnum == 0 || (int)__instance.Formation.ArrangementOrder.OrderEnum == 5)
				{
					__instance.EnforceShieldUsage(ArrangementOrder.GetShieldDirectionOfUnit(__instance.Formation, __instance, __instance.Formation.ArrangementOrder.OrderEnum));
				}
				else
				{
					MissionWeapon wieldedOffhandWeapon = __instance.WieldedOffhandWeapon;
					if (!((MissionWeapon)(ref wieldedOffhandWeapon)).IsEmpty)
					{
						bool flag = __instance.Equipment.HasAnyWeaponWithFlags((WeaponFlags)16);
						bool isRangedCached = __instance.IsRangedCached;
						float num;
						if (__instance.GetTargetAgent() == null)
						{
							num = 100f;
						}
						else
						{
							Vec3 position = __instance.Position;
							num = ((Vec3)(ref position)).Distance(__instance.GetTargetAgent().Position);
						}
						float num2 = num;
						if (!flag && !isRangedCached && __instance.GetTargetAgent() != null && num2 < 7f)
						{
							__instance.EnforceShieldUsage((UsageDirection)5);
						}
						else
						{
							__instance.EnforceShieldUsage((UsageDirection)(-1));
						}
					}
				}
				return false;
			}
		}
		return true;
	}
}
