using System.Reflection;
using HarmonyLib;
using SandBox.Missions.MissionLogics;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

public static class RBMAiPatcher
{
	public static Harmony harmony;

	public static bool patched;

	public static void DoPatching()
	{
		Harmony harmony = new Harmony("com.rbmai");
		harmony.UnpatchAll(harmony.Id);
		harmony.PatchAll();
	}

	public static void FirstPatch(ref Harmony rbmaiHarmony)
	{
		harmony = rbmaiHarmony;
		harmony.UnpatchAll(harmony.Id);
		MethodInfo original = AccessTools.Method(typeof(MissionCombatantsLogic), "EarlyStart");
		MethodInfo method = AccessTools.Method(typeof(Tactics.EarlyStartPatch), "Postfix");
		harmony.Patch(original, null, new HarmonyMethod(method));
		MethodInfo original2 = AccessTools.Method(typeof(CampaignMissionComponent), "EarlyStart");
		MethodInfo method2 = AccessTools.Method(typeof(Tactics.CampaignMissionComponentPatch), "Postfix");
		harmony.Patch(original2, null, new HarmonyMethod(method2));
	}
}
