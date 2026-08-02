using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace RBMAI;

public class HitStopLogic : MissionLogic
{
	private const float KILL_DURATION = 0.75f;

	private const float KILL_SLOW = 0.25f;

	private const int KILL_PRIORITY = 2;

	private const float POSTURE_DURATION = 0.75f;

	private const float POSTURE_SLOW = 0.25f;

	private const int POSTURE_PRIORITY = 3;

	private const int TIME_REQUEST_ID = 741983;

	private DateTime _hitStopStart;

	private float _hitStopDuration = 0f;

	private bool _isInHitStop = false;

	private int _currentPriority = -1;

	public static HitStopLogic Instance { get; private set; }

	public override void AfterStart()
	{
		Instance = this;
	}

	public override void OnRemoveBehavior()
	{
		if (Instance == this)
		{
			Instance = null;
		}
		EndHitStop();
	}

	public override void OnMissionTick(float dt)
	{
		if (_isInHitStop && (DateTime.UtcNow - _hitStopStart).TotalSeconds >= (double)_hitStopDuration)
		{
			EndHitStop();
		}
	}

	public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		if (affectorAgent != null && affectedAgent != null && affectorAgent.IsPlayerControlled && !affectedAgent.IsPlayerControlled && !affectedAgent.IsMount && (int)agentState == 4)
		{
			TriggerHitStop(0.75f, 0.25f, 2);
		}
	}

	public static void TriggerParryHitStop()
	{
	}

	public static void TriggerPostureBreakHitStop()
	{
		Instance?.TriggerHitStop(0.75f, 0.25f, 3);
	}

	private void TriggerHitStop(float duration, float slowFactor, int priority)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (_isInHitStop)
		{
			if (priority <= _currentPriority)
			{
				return;
			}
			Mission current = Mission.Current;
			if (current != null)
			{
				current.RemoveTimeSpeedRequest(741983);
			}
		}
		_currentPriority = priority;
		_hitStopDuration = duration;
		_isInHitStop = true;
		_hitStopStart = DateTime.UtcNow;
		Mission current2 = Mission.Current;
		if (current2 != null)
		{
			current2.AddTimeSpeedRequest(new TimeSpeedRequest(slowFactor, 741983));
		}
	}

	private void EndHitStop()
	{
		if (_isInHitStop)
		{
			_isInHitStop = false;
			_currentPriority = -1;
			Mission current = Mission.Current;
			if (current != null)
			{
				current.RemoveTimeSpeedRequest(741983);
			}
		}
	}
}
