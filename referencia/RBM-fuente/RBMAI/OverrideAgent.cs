using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(Agent))]
internal class OverrideAgent
{
	[HarmonyPrefix]
	[HarmonyPatch("SetFiringOrder")]
	private unsafe static bool PrefixSetFiringOrder(ref Agent __instance, ref int order)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Invalid comparison between Unknown and I4
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Invalid comparison between Unknown and I4
		if (__instance != null && __instance.IsActive() && __instance.Formation != null && !__instance.Formation.IsSpawning && __instance.Formation.AI.ActiveBehavior != null && __instance.Formation.QuerySystem != null && __instance.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null)
		{
			MovementOrder readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)__instance.Formation.GetReadonlyMovementOrderReference());
			if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType == 5)
			{
				Formation val = Utilities.FindSignificantEnemy(__instance.Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
				if (__instance.Formation.QuerySystem.IsInfantryFormation && !Utilities.FormationFightingInMelee(__instance.Formation, 0.5f))
				{
					Formation val2 = Utilities.FindSignificantEnemy(__instance.Formation, includeInfantry: false, includeRanged: false, includeCavalry: true, includeMountedSkirmishers: false, includeHorseArchers: false);
					if (val2 != null && !val2.QuerySystem.IsCavalryFormation)
					{
						val2 = null;
					}
					float num = 0f;
					float num2 = 1f;
					if (val2 != null && val != null)
					{
						WorldPosition cachedMedianPosition = val2.QuerySystem.Formation.CachedMedianPosition;
						Vec2 asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						cachedMedianPosition = __instance.Formation.QuerySystem.Formation.CachedMedianPosition;
						Vec2 val3 = asVec - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						num = ((Vec2)(ref val3)).Normalize();
						cachedMedianPosition = val.QuerySystem.Formation.CachedMedianPosition;
						Vec2 asVec2 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						cachedMedianPosition = __instance.Formation.QuerySystem.Formation.CachedMedianPosition;
						Vec2 val4 = asVec2 - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						num2 = ((Vec2)(ref val4)).Normalize();
					}
					if (val2 != null && num <= num2 && val2.CountOfUnits > __instance.Formation.CountOfUnits / 10 && num2 > 35f && val2.TargetFormation == __instance.Formation)
					{
						readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)val2.GetReadonlyMovementOrderReference());
						if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 5)
						{
							readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)val2.GetReadonlyMovementOrderReference());
							if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 4)
							{
								goto IL_0254;
							}
						}
						if (Utilities.CheckIfCanBrace(__instance))
						{
							order = 1;
						}
						else
						{
							order = 0;
						}
					}
				}
				goto IL_0254;
			}
		}
		return true;
		IL_0254:
		return true;
	}
}
