using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions;

namespace ChaosBattle;

public class ChaosMissionBehavior : MissionBehavior
{
	private float _tickTimer = 0f;

	private const float tickInterval = 0.23f;

	private bool chaosInitialized = false;

	private int agentIndex = 0;

	private const int updateStep = 8;

	private const float minDuelDist = 7f;

	private const float maxDuelDist = 9.5f;

	private const int maxAttackersPerTarget = 5;

	private const float zigzagRange = 2f;

	private const float clashRadius = 5f;

	private const float clashTime = 10f;

	private const float chargeBoostTime = 12f;

	private const float chargeSearchRadius = 15f;

	private float battleTimer = 0f;

	private const float berserkHealthThreshold = 0.35f;

	private const float stuckCheckTime = 5f;

	private bool enemyForcedAttacker = false;

	private float _enemyChargeTimer = 0f;

	private Dictionary<Agent, float> stuckTimer = new Dictionary<Agent, float>();

	private Dictionary<Agent, float> scriptedTimer = new Dictionary<Agent, float>();

	private const float scriptedReleaseTime = 0.4f;

	private static readonly Random rng = new Random();

	private MovementOrderEnum lastGlobalOrder = (MovementOrderEnum)0;

	public override MissionBehaviorType BehaviorType => (MissionBehaviorType)1;

	public override void OnMissionTick(float dt)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (Mission.Current == null || IsTournament() || IsTownScene())
		{
			return;
		}
		_tickTimer += dt;
		battleTimer += dt;
		MovementOrderEnum globalMovementOrder = GetGlobalMovementOrder();
		if (globalMovementOrder != lastGlobalOrder && (int)lastGlobalOrder == 2)
		{
			ReleaseAllScriptedMovement();
		}
		lastGlobalOrder = globalMovementOrder;
		if (!(_tickTimer < 0.23f))
		{
			_tickTimer = 0f;
			if (!chaosInitialized)
			{
				InitializeChaos();
				chaosInitialized = true;
			}
			UpdateChaos();
			UpdateScriptedTimers(dt);
			if (!enemyForcedAttacker)
			{
				ForceEnemyAttackerStyle();
				enemyForcedAttacker = true;
			}
			_enemyChargeTimer += dt;
			if (_enemyChargeTimer >= 8f)
			{
				ForceEnemyAttackerStyle();
				_enemyChargeTimer = 0f;
			}
		}
	}

	private MovementOrderEnum GetGlobalMovementOrder()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Team playerTeam = Mission.Current.PlayerTeam;
		if (playerTeam != null && playerTeam.Leader != null && playerTeam.Leader.Formation != null)
		{
			return ((MovementOrder)playerTeam.Leader.Formation.GetReadonlyMovementOrderReference()).OrderEnum;
		}
		return (MovementOrderEnum)0;
	}

	private void ReleaseAllScriptedMovement()
	{
		foreach (Agent item in scriptedTimer.Keys.ToList())
		{
			if (item.IsActive())
			{
				item.DisableScriptedMovement();
			}
		}
		scriptedTimer.Clear();
	}

	private void UpdateScriptedTimers(float dt)
	{
		List<Agent> list = new List<Agent>();
		foreach (Agent item in scriptedTimer.Keys.ToList())
		{
			scriptedTimer[item] -= dt;
			if (scriptedTimer[item] <= 0f && item.IsActive())
			{
				item.DisableScriptedMovement();
				list.Add(item);
			}
		}
		foreach (Agent item2 in list)
		{
			scriptedTimer.Remove(item2);
		}
	}

	private void InitializeChaos()
	{
		foreach (Agent item in (List<Agent>)(object)Mission.Current.Agents)
		{
			if (item.IsHuman && item.IsActive() && !item.IsPlayerControlled)
			{
				Agent val = FindClosestEnemy(item, 12f);
				if (val != null)
				{
					item.SetTargetAgent(val);
				}
				stuckTimer[item] = 0f;
			}
		}
	}

	private void UpdateChaos()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		AgentReadOnlyList agents = Mission.Current.Agents;
		if (((List<Agent>)(object)agents).Count == 0)
		{
			return;
		}
		for (int i = agentIndex; i < ((List<Agent>)(object)agents).Count; i += 8)
		{
			Agent val = ((List<Agent>)(object)agents)[i];
			if (!val.IsHuman || !val.IsActive() || val.IsPlayerControlled)
			{
				continue;
			}
			Agent targetAgent = val.GetTargetAgent();
			if (IsValidTarget(val, targetAgent))
			{
				Vec3 position = val.Position;
				if (!(((Vec3)(ref position)).Distance(targetAgent.Position) > 9f))
				{
					goto IL_00ca;
				}
			}
			List<Agent> list = FindEnemies(val, 8f);
			if (list.Count > 0)
			{
				val.SetTargetAgent(list[MBRandom.RandomInt(list.Count)]);
			}
			goto IL_00ca;
			IL_00ca:
			if (IsCavalry(val))
			{
				HandleCavalryBehavior(val);
				continue;
			}
			if (!ShouldApplyChaos(val))
			{
				RecoverIdleAgent(val);
				continue;
			}
			ApplyChargeBoost(val);
			ApplyClashGhosting(val);
			ApplyZigzag(val);
			HandleAllyCollision(val);
			if (IsEngaged(val))
			{
				MaintainDuelSpacing(val);
				ApplyExpansionPush(val);
				ApplyBerserk(val);
				HandleStuck(val);
			}
		}
		agentIndex = (agentIndex + 1) % 8;
	}

	private bool IsEngaged(Agent agent)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (agent.Formation != null)
		{
			return false;
		}
		Agent targetAgent = agent.GetTargetAgent();
		if (!IsValidTarget(agent, targetAgent))
		{
			return false;
		}
		bool flag = agent.IsDoingPassiveAttack || agent.IsMainAgent;
		Vec3 position = agent.Position;
		return ((Vec3)(ref position)).Distance(targetAgent.Position) < 5f && flag;
	}

	private bool ShouldApplyChaos(Agent agent)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		if (agent.Formation == null)
		{
			return FindEnemies(agent, 13f).Count > 0;
		}
		MovementOrderEnum orderEnum = ((MovementOrder)agent.Formation.GetReadonlyMovementOrderReference()).OrderEnum;
		ArrangementOrderEnum orderEnum2 = agent.Formation.ArrangementOrder.OrderEnum;
		if ((int)orderEnum == 2 || (int)orderEnum == 10)
		{
			return true;
		}
		if (agent.Team != Mission.Current.PlayerTeam)
		{
			if ((int)orderEnum2 == 5 || (int)orderEnum2 == 7 || (int)orderEnum2 == 0 || (int)orderEnum == 9)
			{
				return false;
			}
			return FindEnemies(agent, 8f).Count > 0;
		}
		return false;
	}

	private void MaintainDuelSpacing(Agent agent)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		Agent targetAgent = agent.GetTargetAgent();
		if (!IsValidTarget(agent, targetAgent))
		{
			return;
		}
		int num = CountAttackers(targetAgent);
		if (num >= 5)
		{
			List<Agent> list = FindEnemies(agent, 5f);
			if (list.Count != 0)
			{
				Agent val = list[MBRandom.RandomInt(list.Count)];
				agent.SetTargetAgent(val);
				float num2 = 7f + MBRandom.RandomFloat * 2.5f;
				float num3 = num2 * ((MBRandom.RandomFloat > 0.5f) ? 1f : (-1f));
				float num4 = num2 * ((MBRandom.RandomFloat > 0.5f) ? 1f : (-1f));
				Vec3 val2 = val.Position + new Vec3(num3, 0f, num4, -1f);
				WorldPosition val3 = default(WorldPosition);
				((WorldPosition)(ref val3))._002Ector(Mission.Current.Scene, val2);
				agent.SetScriptedPosition(ref val3, false, (AIScriptedFrameFlags)0);
				scriptedTimer[agent] = 0.4f;
			}
		}
	}

	private void ApplyZigzag(Agent agent)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Agent targetAgent = agent.GetTargetAgent();
		if (IsValidTarget(agent, targetAgent))
		{
			float num = MBRandom.RandomFloat * 2f * 2f - 2f;
			float num2 = MBRandom.RandomFloat * 2f * 2f - 2f;
			Vec3 val = default(Vec3);
			((Vec3)(ref val))._002Ector(num, 0f, num2, -1f);
			Vec3 val2 = targetAgent.Position + val;
			WorldPosition val3 = default(WorldPosition);
			((WorldPosition)(ref val3))._002Ector(Mission.Current.Scene, val2);
			agent.SetScriptedPosition(ref val3, false, (AIScriptedFrameFlags)0);
			agent.SetTargetAgent(targetAgent);
			scriptedTimer[agent] = 0.4f;
		}
	}

	private void HandleAllyCollision(Agent agent)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		List<Agent> list = FindAllies(agent, 3f);
		List<Agent> list2 = FindEnemies(agent, 4.5f);
		if (list.Count <= 0 || list2.Count <= 1)
		{
			return;
		}
		Vec3 val = Vec3.Zero;
		foreach (Agent item in list)
		{
			Vec3 val2 = agent.Position - item.Position;
			float length = ((Vec3)(ref val2)).Length;
			if (length > 0.001f)
			{
				val += val2 / length;
			}
		}
		float length2 = ((Vec3)(ref val)).Length;
		if (length2 > 0.001f)
		{
			val /= length2;
		}
		val *= 10f;
		Vec3 val3 = agent.Position + val;
		WorldPosition val4 = default(WorldPosition);
		((WorldPosition)(ref val4))._002Ector(Mission.Current.Scene, val3);
		agent.SetScriptedPosition(ref val4, false, (AIScriptedFrameFlags)0);
		scriptedTimer[agent] = 0.4f;
		Agent targetAgent = agent.GetTargetAgent();
		if (IsValidTarget(agent, targetAgent))
		{
			agent.SetTargetAgent(targetAgent);
		}
	}

	private void ApplyClashGhosting(Agent agent)
	{
		if (battleTimer > 10f)
		{
			return;
		}
		List<Agent> list = FindAllies(agent, 5f);
		List<Agent> list2 = FindEnemies(agent, 5f);
		if (list.Count > 3 && list2.Count > 3)
		{
			Agent targetAgent = agent.GetTargetAgent();
			if (IsValidTarget(agent, targetAgent))
			{
				agent.SetTargetAgent(targetAgent);
			}
		}
	}

	private void ApplyExpansionPush(Agent agent)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		if (!ShouldApplyChaos(agent) || !IsEngaged(agent))
		{
			return;
		}
		List<Agent> list = FindAllies(agent, 7f);
		list.AddRange(FindEnemies(agent, 7f));
		if (list.Count <= 6)
		{
			return;
		}
		Vec3 val = Vec3.Zero;
		foreach (Agent item in list)
		{
			val += item.Position;
		}
		val /= (float)list.Count;
		Vec3 val2 = agent.Position - val;
		float length = ((Vec3)(ref val2)).Length;
		if (length > 0.001f)
		{
			val2 /= length;
		}
		val2 *= 6.5f;
		Vec3 val3 = agent.Position + val2;
		agent.SetTargetPosition(new Vec2(val3.x, val3.y));
	}

	private void HandleStuck(Agent agent)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (agent == null || !agent.IsActive())
		{
			if (stuckTimer.ContainsKey(agent))
			{
				stuckTimer.Remove(agent);
			}
			return;
		}
		if (!stuckTimer.TryGetValue(agent, out var value))
		{
			stuckTimer[agent] = 0f;
			value = 0f;
		}
		Agent targetAgent = agent.GetTargetAgent();
		if (!IsValidTarget(agent, targetAgent))
		{
			stuckTimer[agent] = 0f;
			return;
		}
		Vec3 position = agent.Position;
		float num = ((Vec3)(ref position)).Distance(targetAgent.Position);
		if (num < 0.8f)
		{
			value += 0.23f;
			stuckTimer[agent] = value;
			if (value > 5f)
			{
				List<Agent> list = FindEnemies(agent, 6f);
				if (list.Count > 0)
				{
					agent.SetTargetAgent(list[MBRandom.RandomInt(list.Count)]);
				}
				stuckTimer[agent] = 0f;
			}
		}
		else
		{
			stuckTimer[agent] = 0f;
		}
	}

	private void ApplyChargeBoost(Agent agent)
	{
		if (!(battleTimer > 12f) && agent.IsActive())
		{
			Agent val = FindFarthestEnemy(agent, 15f);
			if (IsValidTarget(agent, val))
			{
				agent.SetTargetAgent(val);
			}
		}
	}

	private Agent FindFarthestEnemy(Agent agent, float radius)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Agent result = null;
		float num = 0f;
		foreach (Agent item in (List<Agent>)(object)Mission.Current.Agents)
		{
			if (item.IsHuman && item.IsActive() && AreEnemies(agent, item))
			{
				Vec3 position = agent.Position;
				float num2 = ((Vec3)(ref position)).DistanceSquared(item.Position);
				if (num2 > num && num2 <= radius * radius)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private void ApplyBerserk(Agent agent)
	{
		if (agent.Health <= 0f)
		{
			return;
		}
		float num = agent.Health / agent.HealthLimit;
		if (!(num > 0.35f))
		{
			List<Agent> list = FindEnemies(agent, 8f);
			if (list.Count >= 2)
			{
				agent.SetTargetAgent(list[RandomInt(list.Count)]);
			}
		}
	}

	private void ForceEnemyAttackerStyle()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		if (Mission.Current == null || Mission.Current.IsSiegeBattle)
		{
			return;
		}
		Team playerTeam = Mission.Current.PlayerTeam;
		if (playerTeam == null)
		{
			return;
		}
		foreach (Team item in (List<Team>)(object)Mission.Current.Teams)
		{
			if (item == playerTeam || !item.IsEnemyOf(playerTeam))
			{
				continue;
			}
			foreach (Formation item2 in (List<Formation>)(object)item.FormationsIncludingEmpty)
			{
				if (item2 == null || item2.CountOfUnits == 0 || (int)item2.FormationIndex > 0)
				{
					continue;
				}
				Vec3 formationAveragePosition = GetFormationAveragePosition(item2);
				float num = ((Vec3)(ref formationAveragePosition)).Distance(GetTeamAveragePosition(playerTeam));
				if (num > 90f && MBRandom.RandomFloat < 0.5f)
				{
					item2.SetMovementOrder(MovementOrder.MovementOrderCharge);
					continue;
				}
				bool flag = false;
				foreach (Formation item3 in (List<Formation>)(object)playerTeam.FormationsIncludingEmpty)
				{
					if (item3 != null && item3.CountOfUnits != 0)
					{
						float num2 = (float)item2.CountOfUnits / (float)MathF.Max(1, item3.CountOfUnits);
						if (num2 >= 1.1f)
						{
							item2.SetMovementOrder(MovementOrder.MovementOrderChargeToTarget(item3));
							flag = true;
							break;
						}
					}
				}
				if (!flag && MBRandom.RandomFloat < 0.5f)
				{
					item2.SetMovementOrder(MovementOrder.MovementOrderCharge);
				}
			}
		}
	}

	private Vec3 GetFormationAveragePosition(Formation formation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Vec3 val = Vec3.Zero;
		int num = 0;
		foreach (Agent item in (List<Agent>)(object)Mission.Current.Agents)
		{
			if (item.IsHuman && item.IsActive() && item.Formation == formation)
			{
				val += item.Position;
				num++;
			}
		}
		return (num > 0) ? (val / (float)num) : Vec3.Zero;
	}

	private Vec3 GetTeamAveragePosition(Team team)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Vec3 val = Vec3.Zero;
		int num = 0;
		foreach (Agent item in (List<Agent>)(object)Mission.Current.Agents)
		{
			if (item.IsHuman && item.IsActive() && item.Team == team)
			{
				val += item.Position;
				num++;
			}
		}
		return (num > 0) ? (val / (float)num) : Vec3.Zero;
	}

	private bool IsValidTarget(Agent agent, Agent target)
	{
		if (target == null)
		{
			return false;
		}
		if (!target.IsActive())
		{
			return false;
		}
		if (!AreEnemies(agent, target))
		{
			return false;
		}
		return true;
	}

	private bool AreEnemies(Agent a, Agent b)
	{
		if (a == null || b == null)
		{
			return false;
		}
		if (!a.IsActive() || !b.IsActive())
		{
			return false;
		}
		Team team = a.Team;
		Team team2 = b.Team;
		if (team == null || team2 == null)
		{
			return false;
		}
		if (team == team2)
		{
			return false;
		}
		try
		{
			return !team.IsFriendOf(team2);
		}
		catch
		{
			return true;
		}
	}

	private bool IsCavalry(Agent agent)
	{
		return agent != null && agent.IsActive() && agent.HasMount && agent.MountAgent != null && agent.MountAgent.IsActive();
	}

	private bool IsTournament()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		if (Mission.Current == null)
		{
			return false;
		}
		string text = Mission.Current.SceneName?.ToLower() ?? "";
		if (text.Contains("arena") || text.Contains("tournament"))
		{
			return true;
		}
		MissionMode mode = Mission.Current.Mode;
		if ((int)mode == 7 || (int)mode == 3 || (int)mode == 4 || (int)mode == 1)
		{
			return true;
		}
		return false;
	}

	private bool IsTownScene()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)Mission.Current.Mode == 2)
		{
			return false;
		}
		string text = Mission.Current.SceneName?.ToLower() ?? "";
		return text.Contains("town") || text.Contains("village") || text.Contains("castle") || text.Contains("tavern");
	}

	private void HandleCavalryBehavior(Agent agent)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (agent == null || !agent.IsActive() || !agent.HasMount || agent.MountAgent == null || !agent.MountAgent.IsActive())
		{
			return;
		}
		Agent val = agent.GetTargetAgent();
		if (!IsValidTarget(agent, val))
		{
			val = FindClosestEnemy(agent, 40f);
			if (val == null)
			{
				return;
			}
			agent.SetTargetAgent(val);
		}
		if (!IsValidTarget(agent, val))
		{
			return;
		}
		Vec3 val2 = agent.Position;
		float num = ((Vec3)(ref val2)).Distance(val.Position);
		_ = agent.Velocity;
		val2 = agent.Velocity;
		float length = ((Vec3)(ref val2)).Length;
		float num2 = val.Position.z - agent.Position.z;
		if (num2 > 3f)
		{
			return;
		}
		if (num < 5f && length < 2.5f)
		{
			Vec3 val3 = agent.Position - val.Position;
			float length2 = ((Vec3)(ref val3)).Length;
			if (length2 > 0.001f)
			{
				val3 /= length2;
			}
			float num3 = 30f;
			Vec3 val4 = agent.Position + val3 * num3;
			WorldPosition val5 = default(WorldPosition);
			((WorldPosition)(ref val5))._002Ector(Mission.Current.Scene, val4);
			agent.SetScriptedPosition(ref val5, false, (AIScriptedFrameFlags)0);
			if (!scriptedTimer.ContainsKey(agent))
			{
				scriptedTimer.Add(agent, 0.4f);
			}
			else
			{
				scriptedTimer[agent] = 0.4f;
			}
		}
		else if (num > 16f)
		{
			agent.SetTargetAgent(val);
		}
	}

	private int CountAttackers(Agent target)
	{
		int num = 0;
		foreach (Agent item in (List<Agent>)(object)Mission.Current.Agents)
		{
			if (item.IsHuman && item.IsActive() && !item.IsPlayerControlled && item.GetTargetAgent() == target)
			{
				num++;
			}
		}
		return num;
	}

	private List<Agent> FindEnemies(Agent agent, float radius)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		List<Agent> list = new List<Agent>();
		float num = radius * radius;
		foreach (Agent item in (List<Agent>)(object)Mission.Current.Agents)
		{
			if (item.IsHuman && item.IsActive() && AreEnemies(agent, item))
			{
				Vec3 position = agent.Position;
				if (((Vec3)(ref position)).DistanceSquared(item.Position) <= num)
				{
					list.Add(item);
				}
			}
		}
		if (list.Count > 60)
		{
			list.RemoveRange(60, list.Count - 60);
		}
		return list;
	}

	private List<Agent> FindAllies(Agent agent, float radius)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		List<Agent> list = new List<Agent>();
		float num = radius * radius;
		foreach (Agent item in (List<Agent>)(object)Mission.Current.Agents)
		{
			if (item.IsHuman && item.IsActive() && item.Team == agent.Team)
			{
				Vec3 position = agent.Position;
				if (((Vec3)(ref position)).DistanceSquared(item.Position) <= num)
				{
					list.Add(item);
				}
			}
		}
		if (list.Count > 60)
		{
			list.RemoveRange(60, list.Count - 60);
		}
		return list;
	}

	private Agent FindClosestEnemy(Agent agent, float radius)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (agent == null || !agent.IsActive())
		{
			return null;
		}
		Team team = agent.Team;
		if (team == null)
		{
			return null;
		}
		Agent result = null;
		float num = radius * radius;
		foreach (Agent item in (List<Agent>)(object)Mission.Current.Agents)
		{
			if (item == null || item == agent || !item.IsHuman || !item.IsActive())
			{
				continue;
			}
			Team team2 = item.Team;
			if (team2 != null && AreEnemies(agent, item))
			{
				Vec3 position = agent.Position;
				float num2 = ((Vec3)(ref position)).DistanceSquared(item.Position);
				if (num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private void RecoverIdleAgent(Agent agent)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Agent targetAgent = agent.GetTargetAgent();
		if (IsValidTarget(agent, targetAgent))
		{
			return;
		}
		Agent val = FindClosestEnemy(agent, 16f);
		if (val != null)
		{
			agent.SetTargetAgent(val);
			return;
		}
		Agent val2 = null;
		float num = float.MaxValue;
		foreach (Agent item in (List<Agent>)(object)Mission.Current.Agents)
		{
			if (item.IsHuman && item.IsActive() && AreEnemies(agent, item))
			{
				Vec3 position = agent.Position;
				float num2 = ((Vec3)(ref position)).DistanceSquared(item.Position);
				if (num2 < num)
				{
					num = num2;
					val2 = item;
				}
			}
		}
		if (val2 != null)
		{
			agent.SetTargetAgent(val2);
		}
	}

	private static int RandomInt(int max)
	{
		return rng.Next(max);
	}
}
