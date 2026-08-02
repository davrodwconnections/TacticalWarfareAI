using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(HumanAIComponent))]
internal class OverrideHumanAIComponent
{
	[HarmonyPostfix]
	[HarmonyPatch("SetBehaviorValueSet")]
	private unsafe static void SetBehaviorValueSet(HumanAIComponent __instance, BehaviorValueSet behaviorValueSet, Agent ___Agent)
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Invalid comparison between Unknown and I4
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Invalid comparison between Unknown and I4
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Invalid comparison between Unknown and I4
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Invalid comparison between Unknown and I4
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Invalid comparison between Unknown and I4
		if ((Mission.Current.IsSiegeBattle || Mission.Current.IsSallyOutBattle) && ___Agent != null && ___Agent.Equipment != null && ___Agent.IsRangedCached)
		{
			__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 8f, 5f, 5f, 15f, 0.01f);
			__instance.OverrideBehaviorParams((AISimpleBehaviorKind)2, 0.02f, 5f, 0.04f, 15f, 0.03f);
			return;
		}
		if (Mission.Current.SceneName.Contains("arena") && ___Agent != null && ___Agent.SpawnEquipment != null && ___Agent.IsRangedCached)
		{
			__instance.OverrideBehaviorParams((AISimpleBehaviorKind)0, 4f, 2f, 4f, 10f, 6f);
			__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 5.5f, 3f, 4f, 10f, 0.01f);
			__instance.OverrideBehaviorParams((AISimpleBehaviorKind)2, 0f, 3f, 2f, 10f, 20f);
		}
		if (___Agent == null || ___Agent.Formation == null)
		{
			return;
		}
		if ((int)behaviorValueSet == 4)
		{
			if (___Agent.Formation.QuerySystem.IsRangedCavalryFormation)
			{
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)0, 0.01f, 7f, 4f, 20f, 6f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 50f, 2f, 30f, 4f, 0.55f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)3, 30f, 5f, 20f, 9f, 0.55f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)4, 1f, 10f, 30f, 100f, 30f);
				if (___Agent.HasMount && Utilities.GetHarnessTier(___Agent) > 3)
				{
					__instance.OverrideBehaviorParams((AISimpleBehaviorKind)3, 5f, 5f, 40f, 20f, 5f);
				}
				return;
			}
			if (___Agent.Formation.QuerySystem.IsCavalryFormation)
			{
				if (___Agent.HasMount)
				{
					if (Utilities.GetHarnessTier(___Agent) > 3)
					{
						__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 8f, 7f, 4f, 20f, 1f);
						__instance.OverrideBehaviorParams((AISimpleBehaviorKind)3, 5f, 25f, 5f, 30f, 5f);
					}
					else
					{
						__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 1f, 2f, 1f, 20f, 1f);
						__instance.OverrideBehaviorParams((AISimpleBehaviorKind)3, 5f, 25f, 5f, 30f, 5f);
					}
				}
				else
				{
					__instance.OverrideBehaviorParams((AISimpleBehaviorKind)3, 5f, 25f, 5f, 30f, 5f);
				}
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)0, 1f, 7f, 4f, 20f, 6f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)2, 2f, 7f, 4f, 20f, 5f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)4, 0f, 10f, 3f, 20f, 6f);
				return;
			}
			MovementOrder readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)___Agent.Formation.GetReadonlyMovementOrderReference());
			if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 5)
			{
				readonlyMovementOrderReference = System.Runtime.CompilerServices.Unsafe.Read<MovementOrder>((void*)___Agent.Formation.GetReadonlyMovementOrderReference());
				if ((int)((MovementOrder)(ref readonlyMovementOrderReference)).OrderType != 4)
				{
					goto IL_04b3;
				}
			}
			if (___Agent.Formation.QuerySystem.IsInfantryFormation)
			{
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)0, 4f, 2f, 4f, 10f, 6f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 5.5f, 2f, 1f, 10f, 0.01f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)2, 0f, 7f, 0.8f, 20f, 20f);
			}
			if (___Agent.Formation.QuerySystem.IsRangedFormation)
			{
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)0, 4f, 2f, 4f, 10f, 6f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 5.5f, 5f, 4f, 10f, 0.01f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)2, 0f, 3f, 2f, 10f, 20f);
			}
			return;
		}
		goto IL_04b3;
		IL_04b3:
		if ((int)behaviorValueSet == 2)
		{
			if (___Agent.Formation.QuerySystem.IsRangedCavalryFormation)
			{
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 35f, 4f, 20f, 6f, 0.55f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)2, 0.5f, 10f, 1f, 30f, 30f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)3, 8f, 10f, 0.55f, 30f, 0.55f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)4, 10f, 15f, 0.065f, 30f, 0.065f);
				return;
			}
			if (___Agent.Formation.QuerySystem.IsCavalryFormation)
			{
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)0, 3f, 7f, 4f, 20f, 6f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 0f, 2f, 0f, 20f, 0f);
				return;
			}
		}
		if ((int)behaviorValueSet != 3)
		{
			return;
		}
		if (___Agent.Formation.QuerySystem.IsRangedCavalryFormation)
		{
			if (___Agent.Formation.IsAIControlled)
			{
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)0, 3f, 15f, 5f, 20f, 5f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 50f, 4f, 20f, 6f, 0.55f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)3, 40f, 5f, 20f, 30f, 0.55f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)4, 1f, 10f, 30f, 120f, 0.5f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)2, 0.5f, 10f, 1f, 30f, 30f);
				if (___Agent.HasMount && Utilities.GetHarnessTier(___Agent) > 3)
				{
					__instance.OverrideBehaviorParams((AISimpleBehaviorKind)3, 5f, 20f, 30f, 20f, 0.5f);
				}
			}
			else
			{
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)0, 3f, 15f, 5f, 20f, 5f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 0f, 2f, 0f, 20f, 0f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)3, 0.01f, 2f, 0.01f, 30f, 0.01f);
				__instance.OverrideBehaviorParams((AISimpleBehaviorKind)4, 1f, 15f, 0.065f, 30f, 0.065f);
			}
		}
		else if (___Agent.Formation.QuerySystem.IsRangedFormation)
		{
			__instance.OverrideBehaviorParams((AISimpleBehaviorKind)0, 4f, 2f, 4f, 10f, 6f);
			__instance.OverrideBehaviorParams((AISimpleBehaviorKind)1, 5.5f, 5f, 4f, 10f, 0.01f);
			__instance.OverrideBehaviorParams((AISimpleBehaviorKind)2, 0f, 3f, 5f, 200f, 1f);
		}
	}
}
