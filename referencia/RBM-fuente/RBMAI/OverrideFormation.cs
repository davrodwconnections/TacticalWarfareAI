using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(HumanAIComponent))]
internal class OverrideFormation
{
	[HarmonyPostfix]
	[HarmonyPatch("ParallelUpdateFormationMovement")]
	private static void PostfixParallelUpdateFormationMovement(ref HumanAIComponent __instance, ref Agent ___Agent)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Invalid comparison between Unknown and I4
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Invalid comparison between Unknown and I4
		if (___Agent.IsActive() && ___Agent.Formation != null)
		{
			MovementOrderEnum orderEnum = ((MovementOrder)___Agent.Formation.GetReadonlyMovementOrderReference()).OrderEnum;
			if ((int)___Agent.Controller == 1 && (int)orderEnum == 7 && ___Agent.Formation.ArrangementOrder != ArrangementOrder.ArrangementOrderColumn)
			{
				PropertyInfo property = typeof(HumanAIComponent).GetProperty("ShouldCatchUpWithFormation");
				property.DeclaringType.GetProperty("ShouldCatchUpWithFormation");
				property.SetValue(__instance, true, BindingFlags.NonPublic | BindingFlags.SetProperty, null, null, null);
				Vec2 currentGlobalPositionOfUnit = ___Agent.Formation.GetCurrentGlobalPositionOfUnit(___Agent, false);
				FormationIntegrityDataGroup cachedFormationIntegrityData = ___Agent.Formation.CachedFormationIntegrityData;
				___Agent.SetFormationIntegrityData(currentGlobalPositionOfUnit, ___Agent.Formation.CurrentDirection, cachedFormationIntegrityData.AverageVelocityExcludeFarAgents, cachedFormationIntegrityData.AverageMaxUnlimitedSpeedExcludeFarAgents, cachedFormationIntegrityData.DeviationOfPositionsExcludeFarAgents, true);
			}
			if ((int)orderEnum == 2 || (int)orderEnum == 3)
			{
				___Agent.SetFormationFrameDisabled();
			}
		}
	}
}
