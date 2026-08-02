using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

[HarmonyPatch(typeof(BehaviorHorseArcherSkirmish))]
internal class OverrideBehaviorHorseArcherSkirmish
{
	[HarmonyPrefix]
	[HarmonyPatch("GetAiWeight")]
	private static bool PrefixGetAiWeight(ref float __result)
	{
		__result = 0f;
		return false;
	}
}
