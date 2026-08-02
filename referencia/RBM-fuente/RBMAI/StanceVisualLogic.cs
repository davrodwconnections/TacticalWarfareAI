using System.Collections.Generic;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace RBMAI;

public class StanceVisualLogic : MissionLogic
{
	public int timer = 0;

	public StanceVisualVM _dataSource;

	private GauntletLayer _gauntletLayer;

	public Agent affectedAgent = null;

	public int DisplayTime => 600;

	public bool IsEnabled => true;

	public Agent PlayerTarger { get; set; }

	public override void OnMissionTick(float dt)
	{
		if (timer == 0)
		{
			_dataSource.ShowEnemyStatus = false;
		}
		else
		{
			timer--;
		}
	}

	public override void AfterStart()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		ScreenBase topScreen = ScreenManager.TopScreen;
		MissionScreen val = (MissionScreen)(object)((topScreen is MissionScreen) ? topScreen : null);
		_dataSource = new StanceVisualVM();
		_gauntletLayer = new GauntletLayer("GauntletLayer", -1, false);
		((ScreenBase)val).AddLayer((ScreenLayer)(object)_gauntletLayer);
		_gauntletLayer.LoadMovie("CombatUI", (ViewModel)(object)_dataSource);
		_dataSource.ShowPlayerPostureStatus = true;
		AgentStances.postureVisual = this;
	}

	public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon attackerWeapon, in Blow blow, in AttackCollisionData attackCollisionData)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		if (!IsEnabled || affectorAgent == null || affectedAgent == null || Agent.Main == null)
		{
			return;
		}
		if (affectorAgent.IsPlayerControlled || affectorAgent == Agent.Main.MountAgent)
		{
			if (affectedAgent.Health == 0f)
			{
				timer = 200;
			}
			else
			{
				timer = DisplayTime;
			}
			PlayerTarger = affectedAgent;
			this.affectedAgent = affectedAgent;
			_dataSource.ShowEnemyStatus = true;
			_dataSource.EnemyHealth = (int)affectedAgent.Health;
			_dataSource.EnemyHealthMax = (int)affectedAgent.HealthLimit;
			Stance value = null;
			if (AgentStances.values.TryGetValue(affectedAgent, out value))
			{
				_dataSource.EnemyPosture = (int)value.posture;
				_dataSource.EnemyPostureMax = (int)value.maxPosture;
				_dataSource.EnemyStamina = (int)value.stamina;
				_dataSource.EnemyStaminaMax = (int)value.maxStamina;
			}
			if (affectedAgent.IsMount)
			{
				StanceVisualVM dataSource = _dataSource;
				Agent riderAgent = affectedAgent.RiderAgent;
				dataSource.EnemyName = ((riderAgent != null) ? riderAgent.Name : null) + " (" + ((object)new TextObject("{=mountnoun}Mount", (Dictionary<string, object>)null)).ToString() + ")";
			}
			else
			{
				_dataSource.EnemyName = affectedAgent.Name;
			}
		}
		if (affectedAgent == PlayerTarger)
		{
			_dataSource.EnemyHealth = (int)affectedAgent.Health;
			_dataSource.EnemyHealthMax = (int)affectedAgent.HealthLimit;
		}
	}
}
