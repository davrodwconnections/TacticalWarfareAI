using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using HarmonyLib;
using RBMAI;
using RBMConfig;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

public class SiegeArcherPoints : MissionLogic
{
	[HarmonyPatch(typeof(ArrangementOrder))]
	[HarmonyPatch("IsStrategicAreaClose")]
	private class IsStrategicAreaClosePatch
	{
		private static bool Prefix(ref StrategicArea strategicArea, ref Formation formation, ref ArrangementOrder __instance, ref bool __result)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			float num = 200f;
			if (strategicArea.IsUsableBy(formation.Team.Side))
			{
				WeakGameEntity gameEntity;
				if (strategicArea.IgnoreHeight)
				{
					if (((ScriptComponentBehavior)strategicArea).GameEntity != (GameEntity)null)
					{
						gameEntity = ((ScriptComponentBehavior)strategicArea).GameEntity;
						float x = ((WeakGameEntity)(ref gameEntity)).GlobalPosition.x;
						Vec2 orderPosition = formation.OrderPosition;
						if (MathF.Abs(x - ((Vec2)(ref orderPosition)).X) <= num)
						{
							gameEntity = ((ScriptComponentBehavior)strategicArea).GameEntity;
							float y = ((WeakGameEntity)(ref gameEntity)).GlobalPosition.y;
							orderPosition = formation.OrderPosition;
							__result = MathF.Abs(y - ((Vec2)(ref orderPosition)).Y) <= num;
							return false;
						}
					}
					__result = false;
					return false;
				}
				WorldPosition val = formation.CreateNewOrderWorldPosition((WorldPositionEnforcedCache)0);
				gameEntity = ((ScriptComponentBehavior)strategicArea).GameEntity;
				Vec3 globalPosition = ((WeakGameEntity)(ref gameEntity)).GlobalPosition;
				__result = ((WorldPosition)(ref val)).DistanceSquaredWithLimit(ref globalPosition, num * num + 1E-05f) < num * num;
				return false;
			}
			__result = false;
			return false;
		}
	}

	public bool firstTime = true;

	public bool xmlExists = false;

	public static bool isEditingXml = true;

	public bool editingWarningDisplayed = false;

	public bool isFirstTimeLoading = true;

	public override void OnMissionTick(float dt)
	{
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Invalid comparison between Unknown and I4
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Expected O, but got Unknown
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_091c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_0958: Unknown result type (might be due to invalid IL or missing references)
		//IL_095d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		if (isFirstTimeLoading && Mission.Current != null && Mission.Current.IsSiegeBattle)
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(RBMAI.Utilities.GetSiegeArcherPointsPath() + Mission.Current.Scene.GetName() + "_" + Mission.Current.Scene.GetUpgradeLevelMask() + ".xml"))
			{
				xmlDocument.Load(RBMAI.Utilities.GetSiegeArcherPointsPath() + Mission.Current.Scene.GetName() + "_" + Mission.Current.Scene.GetUpgradeLevelMask() + ".xml");
				xmlExists = true;
			}
			if (xmlExists)
			{
				List<GameEntity> list = new List<GameEntity>();
				Mission.Current.Scene.GetEntities(ref list);
				StrategicArea strategicArea;
				List<StrategicArea> list2 = (from amo in ((IEnumerable<MissionObject>)Mission.Current.ActiveMissionObjects).Where(delegate(MissionObject amo)
					{
						//IL_0032: Unknown result type (might be due to invalid IL or missing references)
						//IL_0037: Unknown result type (might be due to invalid IL or missing references)
						//IL_0051: Unknown result type (might be due to invalid IL or missing references)
						//IL_0056: Unknown result type (might be due to invalid IL or missing references)
						int result;
						if ((strategicArea = (StrategicArea)(object)((amo is StrategicArea) ? amo : null)) != null && strategicArea.IsActive && strategicArea.IsUsableBy((BattleSideEnum)0))
						{
							WeakGameEntity gameEntity2 = ((ScriptComponentBehavior)strategicArea).GameEntity;
							if (!((WeakGameEntity)(ref gameEntity2)).GetOldPrefabName().Contains("archer_position"))
							{
								gameEntity2 = ((ScriptComponentBehavior)strategicArea).GameEntity;
								result = (((WeakGameEntity)(ref gameEntity2)).GetOldPrefabName().Contains("strategic_archer_point") ? 1 : 0);
							}
							else
							{
								result = 1;
							}
						}
						else
						{
							result = 0;
						}
						return (byte)result != 0;
					})
					select (StrategicArea)(object)((amo is StrategicArea) ? amo : null)).ToList();
				foreach (StrategicArea item in list2)
				{
					Mission.Current.Teams.Defender.TeamAI.RemoveStrategicArea(item);
					if (Mission.Current.Teams.DefenderAlly != null)
					{
						Mission.Current.Teams.DefenderAlly.TeamAI.RemoveStrategicArea(item);
					}
					WeakGameEntity gameEntity = ((ScriptComponentBehavior)item).GameEntity;
					((WeakGameEntity)(ref gameEntity)).RemoveAllChildren();
					gameEntity = ((ScriptComponentBehavior)item).GameEntity;
					((WeakGameEntity)(ref gameEntity)).Remove(1);
				}
				foreach (GameEntity item2 in list)
				{
					if (item2.HasScriptOfType<StrategicArea>() && (!item2.HasTag("PlayerStratPoint") & !item2.HasTag("BeerMarkerPlayer")) && item2.GetOldPrefabName() == "strategic_archer_point" && item2.GetFirstScriptOfType<StrategicArea>().IsUsableBy((BattleSideEnum)0))
					{
						Mission.Current.Teams.Defender.TeamAI.RemoveStrategicArea(item2.GetFirstScriptOfType<StrategicArea>());
						if (Mission.Current.Teams.DefenderAlly != null)
						{
							Mission.Current.Teams.DefenderAlly.TeamAI.RemoveStrategicArea(item2.GetFirstScriptOfType<StrategicArea>());
						}
						item2.RemoveAllChildren();
						item2.Remove(1);
					}
				}
				List<GameEntity> list3 = Mission.Current.Scene.FindEntitiesWithTag("BeerMarkerBase").ToList();
				foreach (GameEntity item3 in list3)
				{
					item3.RemoveAllChildren();
					item3.Remove(1);
				}
				List<GameEntity> list4 = Mission.Current.Scene.FindEntitiesWithTag("PlayerStratPoint").ToList();
				List<GameEntity> list5 = Mission.Current.Scene.FindEntitiesWithTag("BeerMarkerPlayer").ToList();
				foreach (GameEntity item4 in list4)
				{
					Mission.Current.Teams.Defender.TeamAI.RemoveStrategicArea(item4.GetFirstScriptOfType<StrategicArea>());
					if (Mission.Current.Teams.DefenderAlly != null)
					{
						Mission.Current.Teams.DefenderAlly.TeamAI.RemoveStrategicArea(item4.GetFirstScriptOfType<StrategicArea>());
					}
					item4.RemoveAllChildren();
					item4.Remove(1);
				}
				foreach (GameEntity item5 in list5)
				{
					item5.RemoveAllChildren();
					item5.Remove(1);
				}
				MatrixFrame val = default(MatrixFrame);
				foreach (XmlNode childNode in xmlDocument.SelectSingleNode("/points").ChildNodes)
				{
					double[] array = Array.ConvertAll(childNode.InnerText.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries), double.Parse);
					((MatrixFrame)(ref val))._002Ector((float)array[0], (float)array[1], (float)array[2], (float)array[3], (float)array[4], (float)array[5], (float)array[6], (float)array[7], (float)array[8], (float)array[9], (float)array[10], (float)array[11]);
					GameEntity val2 = GameEntity.Instantiate(Mission.Current.Scene, "strategic_archer_point", val, true);
					val2.SetMobility((Mobility)1);
					val2.AddTag("PlayerStratPoint");
					val2.SetVisibilityExcludeParents(true);
					strategicArea = val2.GetFirstScriptOfType<StrategicArea>();
					strategicArea.InitializeAutogenerated(1f, 1, Mission.Current.Teams.Defender.Side);
					GameEntity val3 = GameEntity.Instantiate(Mission.Current.Scene, "arrow_new_icon", val, true);
					val3.AddTag("BeerMarkerPlayer");
					val3.SetVisibilityExcludeParents(false);
					Vec3 globalScale = val3.GetGlobalScale();
					((Vec3)(ref globalScale)).Normalize();
					val3.SetMobility((Mobility)1);
					strategicArea.IsActive = true;
					Mission.Current.Teams.Defender.TeamAI.AddStrategicArea(strategicArea);
					if (Mission.Current.Teams.DefenderAlly != null)
					{
						Mission.Current.Teams.DefenderAlly.TeamAI.AddStrategicArea(strategicArea);
					}
				}
			}
			isFirstTimeLoading = false;
		}
		else
		{
			if (!firstTime || Mission.Current == null || !Mission.Current.IsSiegeBattle || !Mission.Current.PlayerTeam.IsDefender || (int)Mission.Current.Mode == 6)
			{
				return;
			}
			if (firstTime && !global::RBMConfig.RBMConfig.developerMode)
			{
				firstTime = false;
				return;
			}
			InformationManager.DisplayMessage(new InformationMessage("!!! DEVELOPER MODE, NORMAL USER SHOULDN'T SEE THIS MESSAGE"));
			List<GameEntity> list6 = new List<GameEntity>();
			Mission.Current.Scene.GetEntities(ref list6);
			XmlDocument xmlDocument2 = new XmlDocument();
			if (File.Exists(RBMAI.Utilities.GetSiegeArcherPointsPath() + Mission.Current.Scene.GetName() + "_" + Mission.Current.Scene.GetUpgradeLevelMask() + ".xml"))
			{
				xmlDocument2.Load(RBMAI.Utilities.GetSiegeArcherPointsPath() + Mission.Current.Scene.GetName() + "_" + Mission.Current.Scene.GetUpgradeLevelMask() + ".xml");
				xmlExists = true;
			}
			else
			{
				XmlDeclaration newChild = xmlDocument2.CreateXmlDeclaration("1.0", "UTF-8", null);
				XmlElement documentElement = xmlDocument2.DocumentElement;
				xmlDocument2.InsertBefore(newChild, documentElement);
				xmlDocument2.AppendChild(xmlDocument2.CreateElement(string.Empty, "points", string.Empty));
			}
			XmlNode xmlNode2 = xmlDocument2.SelectSingleNode("/points");
			if (xmlNode2 == null)
			{
				xmlNode2 = xmlDocument2.CreateElement(string.Empty, "points", string.Empty);
			}
			xmlNode2.RemoveAll();
			foreach (GameEntity item6 in list6)
			{
				if (item6.HasScriptOfType<StrategicArea>() && item6.GetFirstScriptOfType<StrategicArea>().IsUsableBy((BattleSideEnum)0) && item6.GetOldPrefabName() == "strategic_archer_point")
				{
					XmlElement xmlElement = xmlDocument2.CreateElement(string.Empty, "point", string.Empty);
					string text = "";
					text = text + item6.GetGlobalFrame().rotation.s.x + "," + item6.GetGlobalFrame().rotation.s.y + "," + item6.GetGlobalFrame().rotation.s.z + ",";
					text = text + item6.GetGlobalFrame().rotation.f.x + "," + item6.GetGlobalFrame().rotation.f.y + "," + item6.GetGlobalFrame().rotation.f.z + ",";
					text = text + item6.GetGlobalFrame().rotation.u.x + "," + item6.GetGlobalFrame().rotation.u.y + "," + item6.GetGlobalFrame().rotation.u.z + ",";
					text = text + item6.GetGlobalFrame().origin.x + "," + item6.GetGlobalFrame().origin.y + "," + item6.GetGlobalFrame().origin.z;
					xmlElement.InnerText = text;
					xmlNode2.AppendChild(xmlElement);
				}
			}
			xmlDocument2.Save(RBMAI.Utilities.GetSiegeArcherPointsPath() + Mission.Current.Scene.GetName() + "_" + Mission.Current.Scene.GetUpgradeLevelMask() + ".xml");
			firstTime = false;
		}
	}
}
