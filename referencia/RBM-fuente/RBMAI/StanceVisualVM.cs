using System.Collections.Generic;
using RBMConfig;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace RBMAI;

public class StanceVisualVM : ViewModel
{
	private string enemyName = "";

	private string postureLabel = ((object)new TextObject("{=RBM_AI_023}Posture", (Dictionary<string, object>)null)).ToString();

	private string staminaLabel = ((object)new TextObject("{=RBM_AI_024}Stamina", (Dictionary<string, object>)null)).ToString();

	private bool showEnemyStatus = false;

	private bool showPlayerPostureStatus = true;

	private bool showPostureBar = global::RBMConfig.RBMConfig.postureEnabled;

	private bool showStaminaBar = global::RBMConfig.RBMConfig.staminaEnabled;

	private int enemyHealth = 100;

	private int enemyHealthMax = 50;

	private int enemyPosture = 100;

	private int enemyPostureMax = 50;

	private int enemyStamina = 100;

	private int enemyStaminaMax = 50;

	private int playerPosture = 100;

	private string playerPostureText = "100";

	private int playerPostureMax = 50;

	private string playerPostureMaxText = "50";

	private int playerStamina = 100;

	private string playerStaminaText = "100";

	private int playerStaminaMax = 50;

	private string playerStaminaMaxText = "50";

	[DataSourceProperty]
	public string EnemyName
	{
		get
		{
			return enemyName;
		}
		set
		{
			enemyName = value;
			((ViewModel)this).OnPropertyChanged("EnemyName");
		}
	}

	[DataSourceProperty]
	public string PostureLabel
	{
		get
		{
			return postureLabel;
		}
		set
		{
			postureLabel = value;
			((ViewModel)this).OnPropertyChanged("PostureLabel");
		}
	}

	[DataSourceProperty]
	public string StaminaLabel
	{
		get
		{
			return staminaLabel;
		}
		set
		{
			staminaLabel = value;
			((ViewModel)this).OnPropertyChanged("StaminaLabel");
		}
	}

	[DataSourceProperty]
	public bool ShowPlayerPostureStatus
	{
		get
		{
			return showPlayerPostureStatus;
		}
		set
		{
			showPlayerPostureStatus = value;
			((ViewModel)this).OnPropertyChanged("ShowPlayerPostureStatus");
			((ViewModel)this).OnPropertyChanged("ShowPlayerPostureBar");
			((ViewModel)this).OnPropertyChanged("ShowPlayerStaminaBar");
		}
	}

	[DataSourceProperty]
	public bool ShowEnemyStatus
	{
		get
		{
			return showEnemyStatus;
		}
		set
		{
			showEnemyStatus = value;
			((ViewModel)this).OnPropertyChanged("ShowEnemyStatus");
			((ViewModel)this).OnPropertyChanged("ShowEnemyPostureBar");
			((ViewModel)this).OnPropertyChanged("ShowEnemyStaminaBar");
		}
	}

	[DataSourceProperty]
	public bool ShowPlayerPostureBar => showPlayerPostureStatus && showPostureBar;

	[DataSourceProperty]
	public bool ShowPlayerStaminaBar => showPlayerPostureStatus && showStaminaBar;

	[DataSourceProperty]
	public bool ShowEnemyPostureBar => showEnemyStatus && showPostureBar;

	[DataSourceProperty]
	public bool ShowEnemyStaminaBar => showEnemyStatus && showStaminaBar;

	[DataSourceProperty]
	public int EnemyHealth
	{
		get
		{
			return enemyHealth;
		}
		set
		{
			enemyHealth = value;
			((ViewModel)this).OnPropertyChangedWithValue(value, "EnemyHealth");
		}
	}

	[DataSourceProperty]
	public int EnemyHealthMax
	{
		get
		{
			return enemyHealthMax;
		}
		set
		{
			enemyHealthMax = value;
			((ViewModel)this).OnPropertyChangedWithValue(value, "EnemyHealthMax");
		}
	}

	[DataSourceProperty]
	public int EnemyPosture
	{
		get
		{
			return enemyPosture;
		}
		set
		{
			enemyPosture = value;
			((ViewModel)this).OnPropertyChangedWithValue(value, "EnemyPosture");
		}
	}

	[DataSourceProperty]
	public int EnemyPostureMax
	{
		get
		{
			return enemyPostureMax;
		}
		set
		{
			enemyPostureMax = value;
			((ViewModel)this).OnPropertyChangedWithValue(value, "EnemyPostureMax");
		}
	}

	[DataSourceProperty]
	public int EnemyStamina
	{
		get
		{
			return enemyStamina;
		}
		set
		{
			enemyStamina = value;
			((ViewModel)this).OnPropertyChangedWithValue(value, "EnemyStamina");
		}
	}

	[DataSourceProperty]
	public int EnemyStaminaMax
	{
		get
		{
			return enemyStaminaMax;
		}
		set
		{
			enemyStaminaMax = value;
			((ViewModel)this).OnPropertyChangedWithValue(value, "EnemyStaminaMax");
		}
	}

	[DataSourceProperty]
	public int PlayerPosture
	{
		get
		{
			return playerPosture;
		}
		set
		{
			playerPosture = value;
			((ViewModel)this).OnPropertyChangedWithValue(value, "PlayerPosture");
		}
	}

	[DataSourceProperty]
	public int PlayerPostureMax
	{
		get
		{
			return playerPostureMax;
		}
		set
		{
			playerPostureMax = value;
			((ViewModel)this).OnPropertyChangedWithValue(value, "PlayerPostureMax");
		}
	}

	[DataSourceProperty]
	public string PlayerPostureText
	{
		get
		{
			return playerPostureText;
		}
		set
		{
			playerPostureText = value;
			((ViewModel)this).OnPropertyChangedWithValue<string>(value, "PlayerPostureText");
		}
	}

	[DataSourceProperty]
	public string PlayerPostureMaxText
	{
		get
		{
			return playerPostureMaxText;
		}
		set
		{
			playerPostureMaxText = value;
			((ViewModel)this).OnPropertyChangedWithValue<string>(value, "PlayerPostureMaxText");
		}
	}

	[DataSourceProperty]
	public int PlayerStamina
	{
		get
		{
			return playerStamina;
		}
		set
		{
			playerStamina = value;
			((ViewModel)this).OnPropertyChangedWithValue(value, "PlayerStamina");
		}
	}

	[DataSourceProperty]
	public int PlayerStaminaMax
	{
		get
		{
			return playerStaminaMax;
		}
		set
		{
			playerStaminaMax = value;
			((ViewModel)this).OnPropertyChangedWithValue(value, "PlayerStaminaMax");
		}
	}

	[DataSourceProperty]
	public string PlayerStaminaText
	{
		get
		{
			return playerStaminaText;
		}
		set
		{
			playerStaminaText = value;
			((ViewModel)this).OnPropertyChangedWithValue<string>(value, "PlayerStaminaText");
		}
	}

	[DataSourceProperty]
	public string PlayerStaminaMaxText
	{
		get
		{
			return playerStaminaMaxText;
		}
		set
		{
			playerStaminaMaxText = value;
			((ViewModel)this).OnPropertyChangedWithValue<string>(value, "PlayerStaminaMaxText");
		}
	}
}
