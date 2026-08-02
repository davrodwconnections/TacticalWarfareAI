using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace ChaosBattle;

public class SubModule : MBSubModuleBase
{
	protected override void OnSubModuleLoad()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		((MBSubModuleBase)this).OnSubModuleLoad();
		InformationManager.DisplayMessage(new InformationMessage("Chaos Battle Mod Loaded!", Color.FromUint(16711680u)));
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		((MBSubModuleBase)this).OnMissionBehaviorInitialize(mission);
		mission.AddMissionBehavior((MissionBehavior)(object)new ChaosMissionBehavior());
	}
}
