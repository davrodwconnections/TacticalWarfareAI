using TaleWorlds.MountAndBlade;

namespace RBMAI;

public class AgentPanicFix : MissionLogic
{
	public override void OnAgentPanicked(Agent affectedAgent)
	{
		affectedAgent.ClearTargetFrame();
	}

	public override void OnAgentControllerSetToPlayer(Agent agent)
	{
		agent.ClearTargetFrame();
	}
}
