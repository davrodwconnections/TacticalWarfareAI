using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(HumanAIComponent))]
internal class OverrideFormationMovementComponent
{
	internal enum MovementOrderEnum
	{
		Invalid,
		Attach,
		AttackEntity,
		Charge,
		ChargeToTarget,
		Follow,
		FollowEntity,
		Guard,
		Move,
		Retreat,
		Stop,
		Advance,
		FallBack
	}

	internal enum MovementStateEnum
	{
		Charge,
		Hold,
		Retreat,
		StandGround
	}

	private static readonly MethodInfo IsUnitDetachedForDebug = typeof(Formation).GetMethod("IsUnitDetachedForDebug", BindingFlags.Instance | BindingFlags.NonPublic);

	[HarmonyPrefix]
	[HarmonyPatch("GetFormationFrame")]
	private unsafe static bool PrefixGetFormationFrame(ref bool __result, ref Agent ___Agent, ref HumanAIComponent __instance, ref WorldPosition formationPosition, ref Vec2 formationDirection, ref float speedLimit, ref bool limitIsMultiplier)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (___Agent != null)
		{
			Formation formation = ___Agent.Formation;
			if (!___Agent.IsMount && formation != null && (formation.QuerySystem.IsCavalryFormation || formation.QuerySystem.IsInfantryFormation || formation.QuerySystem.IsRangedFormation) && !(bool)IsUnitDetachedForDebug.Invoke(formation, new object[1] { ___Agent }))
			{
				MovementOrder readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)formation.GetReadonlyMovementOrderReference());
				if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType == 5)
				{
					if (___Agent != null && formation != null)
					{
						formationPosition = formation.GetOrderPositionOfUnit(___Agent);
						if (___Agent.GetTargetAgent() != null)
						{
							Vec3 position = ___Agent.GetTargetAgent().Position;
							Vec2 asVec = ((Vec3)(ref position)).AsVec2;
							position = ___Agent.Position;
							formationDirection = asVec - ((Vec3)(ref position)).AsVec2;
						}
						else
						{
							formationDirection = formation.GetDirectionOfUnit(___Agent);
						}
						limitIsMultiplier = true;
						speedLimit = ((__instance != null && HumanAIComponent.FormationSpeedAdjustmentEnabled) ? __instance.GetDesiredSpeedInFormation(false) : (-1f));
						__result = true;
						return false;
					}
					return true;
				}
			}
		}
		return true;
	}
}
