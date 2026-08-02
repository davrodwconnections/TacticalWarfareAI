using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace RBMAI;

public class BattleStatsLogic : MissionLogic
{
	public BattleStatsVM _dataSource;

	private GauntletLayer _gauntletLayer;

	public bool IsEnabled => true;

	public override void AfterStart()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		ScreenBase topScreen = ScreenManager.TopScreen;
		MissionScreen val = (MissionScreen)(object)((topScreen is MissionScreen) ? topScreen : null);
		_dataSource = new BattleStatsVM();
		_gauntletLayer = new GauntletLayer("GauntletLayer", -1, false);
		((ScreenBase)val).AddLayer((ScreenLayer)(object)_gauntletLayer);
		_gauntletLayer.LoadMovie("BattleStats", (ViewModel)(object)_dataSource);
	}

	public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon attackerWeapon, in Blow blow, in AttackCollisionData attackCollisionData)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Invalid comparison between Unknown and I4
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Invalid comparison between Unknown and I4
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Expected O, but got Unknown
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Expected O, but got Unknown
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Expected O, but got Unknown
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Expected O, but got Unknown
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Expected O, but got Unknown
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Expected O, but got Unknown
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Expected O, but got Unknown
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Invalid comparison between Unknown and I4
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Invalid comparison between Unknown and I4
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Invalid comparison between Unknown and I4
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Invalid comparison between Unknown and I4
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Invalid comparison between Unknown and I4
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Invalid comparison between Unknown and I4
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Invalid comparison between Unknown and I4
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Invalid comparison between Unknown and I4
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Invalid comparison between Unknown and I4
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		float num6 = 0f;
		float num7 = 0f;
		float num8 = 0f;
		foreach (KeyValuePair<Agent, Tactics.AgentDamageDone> item in Tactics.agentDamage)
		{
			if (item.Value.isAttacker)
			{
				if ((int)item.Value.initialClass == 1)
				{
					num += item.Value.damageDone;
				}
				if ((int)item.Value.initialClass == 3)
				{
					num2 += item.Value.damageDone;
				}
				if ((int)item.Value.initialClass == 2)
				{
					num3 += item.Value.damageDone;
				}
				if ((int)item.Value.initialClass == 0)
				{
					num4 += item.Value.damageDone;
				}
			}
			if (!item.Value.isAttacker)
			{
				if ((int)item.Value.initialClass == 1)
				{
					num5 += item.Value.damageDone;
				}
				if ((int)item.Value.initialClass == 3)
				{
					num6 += item.Value.damageDone;
				}
				if ((int)item.Value.initialClass == 2)
				{
					num7 += item.Value.damageDone;
				}
				if ((int)item.Value.initialClass == 0)
				{
					num8 += item.Value.damageDone;
				}
			}
		}
		if (affectedAgent != null && affectorAgent != null && affectedAgent.IsActive() && affectedAgent.IsHuman)
		{
			AttackCollisionData val = attackCollisionData;
			if (!((AttackCollisionData)(ref val)).AttackBlockedWithShield)
			{
				Agent val2 = affectorAgent;
				if (!val2.IsHuman && val2.RiderAgent != null)
				{
					val2 = val2.RiderAgent;
				}
				if (val2 != null && val2.IsHuman && val2.Team != null)
				{
					float num9 = blow.InflictedDamage;
					bool isAttacker = val2.Team.IsAttacker;
					FormationClass val3 = ((val2.IsRangedCached && !val2.HasMount) ? ((FormationClass)1) : ((val2.IsRangedCached && val2.HasMount) ? ((FormationClass)3) : ((!val2.HasMount) ? ((FormationClass)0) : ((FormationClass)2))));
					if (isAttacker)
					{
						if ((int)val3 == 1)
						{
							num += num9;
						}
						else if ((int)val3 == 3)
						{
							num2 += num9;
						}
						else if ((int)val3 == 2)
						{
							num3 += num9;
						}
						else if ((int)val3 == 0)
						{
							num4 += num9;
						}
					}
					else if ((int)val3 == 1)
					{
						num5 += num9;
					}
					else if ((int)val3 == 3)
					{
						num6 += num9;
					}
					else if ((int)val3 == 2)
					{
						num7 += num9;
					}
					else if ((int)val3 == 0)
					{
						num8 += num9;
					}
				}
			}
		}
		_dataSource.Atkarc = ((object)new TextObject("{=RBM_AI_001}ATK ARC:", (Dictionary<string, object>)null)).ToString() + num;
		_dataSource.Atkha = ((object)new TextObject("{=RBM_AI_002}ATK HA :", (Dictionary<string, object>)null)).ToString() + num2;
		_dataSource.Atkcav = ((object)new TextObject("{=RBM_AI_003}ATK CAV:", (Dictionary<string, object>)null)).ToString() + num3;
		_dataSource.Atkinf = ((object)new TextObject("{=RBM_AI_004}ATK INF:", (Dictionary<string, object>)null)).ToString() + num4;
		_dataSource.Defarc = ((object)new TextObject("{=RBM_AI_005}DEF ARC:", (Dictionary<string, object>)null)).ToString() + num5;
		_dataSource.Defha = ((object)new TextObject("{=RBM_AI_006}DEF HA :", (Dictionary<string, object>)null)).ToString() + num6;
		_dataSource.Defcav = ((object)new TextObject("{=RBM_AI_007}DEF CAV:", (Dictionary<string, object>)null)).ToString() + num7;
		_dataSource.Definf = ((object)new TextObject("{=RBM_AI_008}DEF INF:", (Dictionary<string, object>)null)).ToString() + num8;
	}
}
