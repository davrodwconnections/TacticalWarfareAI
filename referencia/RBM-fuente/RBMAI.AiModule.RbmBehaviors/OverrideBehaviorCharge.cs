using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI.AiModule.RbmBehaviors;

[HarmonyPatch(typeof(BehaviorCharge))]
internal class OverrideBehaviorCharge
{
	public static Dictionary<Formation, WorldPosition> cavHoldPositions = new Dictionary<Formation, WorldPosition>();

	public static Dictionary<Formation, WorldPosition> skirmisherRetreatPositions = new Dictionary<Formation, WorldPosition>();

	public static ArrangementOrder ArrangementOrderLine { get; private set; }

	[HarmonyPrefix]
	[HarmonyPatch("CalculateCurrentOrder")]
	private static bool PrefixCalculateCurrentOrder(ref BehaviorCharge __instance, ref MovementOrder ____currentOrder, ref FacingOrder ___CurrentFacingOrder)
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Invalid comparison between Unknown and I4
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Invalid comparison between Unknown and I4
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Invalid comparison between Unknown and I4
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		if (((BehaviorComponent)__instance).Formation != null && ((BehaviorComponent)__instance).Formation.Team != null && !((BehaviorComponent)__instance).Formation.Team.IsPlayerTeam && !((BehaviorComponent)__instance).Formation.Team.IsPlayerAlly && Campaign.Current != null && MobileParty.MainParty != null && MobileParty.MainParty.MapEvent != null && MapEvent.PlayerMapEvent != null && MapEvent.PlayerMapEvent.DefenderSide.LeaderParty.MobileParty != null && MapEvent.PlayerMapEvent.AttackerSide.LeaderParty.MobileParty != null)
		{
			MobileParty mobileParty = MapEvent.PlayerMapEvent.DefenderSide.LeaderParty.MobileParty;
			MobileParty mobileParty2 = MapEvent.PlayerMapEvent.AttackerSide.LeaderParty.MobileParty;
			if (mobileParty.IsBandit || mobileParty2.IsBandit)
			{
				return true;
			}
		}
		if (((BehaviorComponent)__instance).Formation != null && ((BehaviorComponent)__instance).Formation.QuerySystem.IsInfantryFormation && ((BehaviorComponent)__instance).Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null)
		{
			Formation val = Utilities.FindSignificantEnemy(((BehaviorComponent)__instance).Formation, includeInfantry: true, includeRanged: true, includeCavalry: false, includeMountedSkirmishers: false, includeHorseArchers: false);
			if ((int)Mission.Current.MissionTeamAIType == 1 && ((BehaviorComponent)__instance).Formation.QuerySystem.IsInfantryFormation && !Utilities.FormationFightingInMelee(((BehaviorComponent)__instance).Formation, 0.5f))
			{
				Formation val2 = Utilities.FindSignificantEnemy(((BehaviorComponent)__instance).Formation, includeInfantry: false, includeRanged: false, includeCavalry: true, includeMountedSkirmishers: false, includeHorseArchers: false);
				if (val2 != null && !val2.QuerySystem.IsCavalryFormation)
				{
					val2 = null;
				}
				float num = 0f;
				float num2 = 1f;
				WorldPosition cachedMedianPosition;
				if (val != null)
				{
					cachedMedianPosition = val.CachedMedianPosition;
					Vec2 asVec = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					cachedMedianPosition = ((BehaviorComponent)__instance).Formation.CachedMedianPosition;
					Vec2 val3 = asVec - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					num2 = ((Vec2)(ref val3)).Normalize();
				}
				if (val2 != null)
				{
					cachedMedianPosition = val2.CachedMedianPosition;
					Vec2 asVec2 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					cachedMedianPosition = ((BehaviorComponent)__instance).Formation.CachedMedianPosition;
					Vec2 val4 = asVec2 - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
					num = ((Vec2)(ref val4)).Normalize();
				}
				bool flag = Utilities.CheckIfOnlyCavRemaining(((BehaviorComponent)__instance).Formation);
				if (val2 != null && num <= num2 && val2.CountOfUnits > ((BehaviorComponent)__instance).Formation.CountOfUnits / 10 && (num2 > 35f || val == val2 || flag))
				{
					Vec2 val6;
					if (flag)
					{
						cachedMedianPosition = val2.CachedMedianPosition;
						Vec2 asVec3 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						cachedMedianPosition = ((BehaviorComponent)__instance).Formation.CachedMedianPosition;
						Vec2 val5 = asVec3 - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
						WorldPosition cachedMedianPosition2 = ((BehaviorComponent)__instance).Formation.CachedMedianPosition;
						WorldPosition value = WorldPosition.Invalid;
						cavHoldPositions.TryGetValue(((BehaviorComponent)__instance).Formation, out value);
						if (!((WorldPosition)(ref value)).IsValid)
						{
							cavHoldPositions[((BehaviorComponent)__instance).Formation] = cachedMedianPosition2;
							____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition2);
						}
						else
						{
							Vec2 asVec4 = ((WorldPosition)(ref value)).AsVec2;
							cachedMedianPosition = ((BehaviorComponent)__instance).Formation.CachedMedianPosition;
							val6 = asVec4 - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
							float num3 = ((Vec2)(ref val6)).Normalize();
							if (num3 > ((BehaviorComponent)__instance).Formation.Depth / 2f + 10f)
							{
								cavHoldPositions[((BehaviorComponent)__instance).Formation] = cachedMedianPosition2;
								____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition2);
							}
							else
							{
								____currentOrder = MovementOrder.MovementOrderMove(value);
							}
						}
						if (num > 10f)
						{
							___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(((Vec2)(ref val5)).Normalized());
						}
						((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderShieldWall);
						return false;
					}
					FormationAI aI = ((BehaviorComponent)__instance).Formation.AI;
					if (aI == null || (int)aI.Side != 0)
					{
						FormationAI aI2 = ((BehaviorComponent)__instance).Formation.AI;
						if ((aI2 == null || (int)aI2.Side != 2) && val2.TargetFormation == ((BehaviorComponent)__instance).Formation)
						{
							cachedMedianPosition = val2.CachedMedianPosition;
							Vec2 asVec5 = ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
							cachedMedianPosition = ((BehaviorComponent)__instance).Formation.CachedMedianPosition;
							Vec2 val7 = asVec5 - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
							WorldPosition cachedMedianPosition3 = ((BehaviorComponent)__instance).Formation.CachedMedianPosition;
							WorldPosition value2 = WorldPosition.Invalid;
							cavHoldPositions.TryGetValue(((BehaviorComponent)__instance).Formation, out value2);
							if (!((WorldPosition)(ref value2)).IsValid)
							{
								cavHoldPositions[((BehaviorComponent)__instance).Formation] = cachedMedianPosition3;
								____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition3);
							}
							else
							{
								Vec2 asVec6 = ((WorldPosition)(ref value2)).AsVec2;
								cachedMedianPosition = ((BehaviorComponent)__instance).Formation.CachedMedianPosition;
								val6 = asVec6 - ((WorldPosition)(ref cachedMedianPosition)).AsVec2;
								float num4 = ((Vec2)(ref val6)).Normalize();
								if (num4 > ((BehaviorComponent)__instance).Formation.Depth / 2f + 10f)
								{
									cavHoldPositions[((BehaviorComponent)__instance).Formation] = cachedMedianPosition3;
									____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition3);
								}
								else
								{
									____currentOrder = MovementOrder.MovementOrderMove(value2);
								}
							}
							if (num > 10f)
							{
								___CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(((Vec2)(ref val7)).Normalized());
							}
							((BehaviorComponent)__instance).Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderShieldWall);
							return false;
						}
					}
					cavHoldPositions.Remove(((BehaviorComponent)__instance).Formation);
				}
				else if (val != null && !val.QuerySystem.IsRangedFormation && num2 < 50f && Utilities.FormationActiveSkirmishersRatio(((BehaviorComponent)__instance).Formation, 0.38f))
				{
					WorldPosition cachedMedianPosition4 = ((BehaviorComponent)__instance).Formation.CachedMedianPosition;
					((WorldPosition)(ref cachedMedianPosition4)).SetVec2(((WorldPosition)(ref cachedMedianPosition4)).AsVec2 - ((BehaviorComponent)__instance).Formation.Direction * 7f);
					WorldPosition value3 = WorldPosition.Invalid;
					skirmisherRetreatPositions.TryGetValue(((BehaviorComponent)__instance).Formation, out value3);
					if (!((WorldPosition)(ref value3)).IsValid)
					{
						skirmisherRetreatPositions[((BehaviorComponent)__instance).Formation] = cachedMedianPosition4;
						____currentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition4);
					}
					else
					{
						____currentOrder = MovementOrder.MovementOrderMove(value3);
					}
					return false;
				}
				cavHoldPositions.Remove(((BehaviorComponent)__instance).Formation);
				skirmisherRetreatPositions.Remove(((BehaviorComponent)__instance).Formation);
			}
			if (val != null && ((BehaviorComponent)__instance).Formation.QuerySystem.IsInfantryFormation && ((BehaviorComponent)__instance).Formation.CountOfUnitsWithoutDetachedOnes >= 30)
			{
				((BehaviorComponent)__instance).Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
				____currentOrder = MovementOrder.MovementOrderChargeToTarget(val);
				Utilities.DecideArrangementOrderForFormation(((BehaviorComponent)__instance).Formation);
				((BehaviorComponent)__instance).Formation.SetMovementOrder(____currentOrder);
				return false;
			}
		}
		return true;
	}

	[HarmonyPostfix]
	[HarmonyPatch("GetAiWeight")]
	private static void PostfixGetAiWeight(ref BehaviorCharge __instance, ref float __result)
	{
		if (((BehaviorComponent)__instance).Formation != null && ((BehaviorComponent)__instance).Formation.QuerySystem.IsRangedCavalryFormation)
		{
			__result *= 0.2f;
		}
	}
}
