using System.Collections.Generic;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace RBMAI;

public class BattleStatsVM : ViewModel
{
	private string atkarc = ((object)new TextObject("{=RBM_AI_001}ATK ARC:", (Dictionary<string, object>)null)).ToString() + " 0";

	private string atkha = ((object)new TextObject("{=RBM_AI_002}ATK HA :", (Dictionary<string, object>)null)).ToString() + " 0";

	private string atkcav = ((object)new TextObject("{=RBM_AI_003}ATK CAV:", (Dictionary<string, object>)null)).ToString() + " 0";

	private string atkinf = ((object)new TextObject("{=RBM_AI_004}ATK INF:", (Dictionary<string, object>)null)).ToString() + " 0";

	private string defarc = ((object)new TextObject("{=RBM_AI_005}DEF ARC:", (Dictionary<string, object>)null)).ToString() + " 0";

	private string defha = ((object)new TextObject("{=RBM_AI_006}DEF HA :", (Dictionary<string, object>)null)).ToString() + " 0";

	private string defcav = ((object)new TextObject("{=RBM_AI_007}DEF CAV:", (Dictionary<string, object>)null)).ToString() + " 0";

	private string definf = ((object)new TextObject("{=RBM_AI_008}DEF INF:", (Dictionary<string, object>)null)).ToString() + " 0";

	[DataSourceProperty]
	public string Atkarc
	{
		get
		{
			return atkarc;
		}
		set
		{
			atkarc = value;
			((ViewModel)this).OnPropertyChanged("Atkarc");
		}
	}

	[DataSourceProperty]
	public string Atkha
	{
		get
		{
			return atkha;
		}
		set
		{
			atkha = value;
			((ViewModel)this).OnPropertyChanged("Atkha");
		}
	}

	[DataSourceProperty]
	public string Atkcav
	{
		get
		{
			return atkcav;
		}
		set
		{
			atkcav = value;
			((ViewModel)this).OnPropertyChanged("Atkcav");
		}
	}

	[DataSourceProperty]
	public string Atkinf
	{
		get
		{
			return atkinf;
		}
		set
		{
			atkinf = value;
			((ViewModel)this).OnPropertyChanged("Atkinf");
		}
	}

	[DataSourceProperty]
	public string Defarc
	{
		get
		{
			return defarc;
		}
		set
		{
			defarc = value;
			((ViewModel)this).OnPropertyChanged("Defarc");
		}
	}

	[DataSourceProperty]
	public string Defha
	{
		get
		{
			return defha;
		}
		set
		{
			defha = value;
			((ViewModel)this).OnPropertyChanged("Defha");
		}
	}

	[DataSourceProperty]
	public string Defcav
	{
		get
		{
			return defcav;
		}
		set
		{
			defcav = value;
			((ViewModel)this).OnPropertyChanged("Defcav");
		}
	}

	[DataSourceProperty]
	public string Definf
	{
		get
		{
			return definf;
		}
		set
		{
			definf = value;
			((ViewModel)this).OnPropertyChanged("Definf");
		}
	}
}
