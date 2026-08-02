using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(LineFormation))]
internal class OverrideLineFormation
{
	[HarmonyPrefix]
	[HarmonyPatch("SwitchUnitLocations")]
	private static bool PrefixSwitchUnitLocations(ref LineFormation __instance, IFormationUnit firstUnit, IFormationUnit secondUnit)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (firstUnit != null && ((Agent)firstUnit).Formation != null && ((Agent)firstUnit).IsActive() && secondUnit != null && ((Agent)secondUnit).Formation != null && ((Agent)secondUnit).IsActive())
		{
			return true;
		}
		return false;
	}

	[HarmonyPrefix]
	[HarmonyPatch("RemoveUnit", new Type[]
	{
		typeof(IFormationUnit),
		typeof(bool),
		typeof(bool)
	})]
	private static bool PrefixRemoveUnit(IFormationUnit unit, bool fillInTheGap, bool isRemovingFromAnUnavailablePosition = false)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		int formationFileIndex = unit.FormationFileIndex;
		int formationRankIndex = unit.FormationRankIndex;
		if (unit != null && ((Agent)unit).Formation != null && formationFileIndex != -1 && formationRankIndex != -1)
		{
			return true;
		}
		return false;
	}
}
