using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace TacticalWarfareAI.Core
{
    /// <summary>
    /// The in-game settings page (Mod Configuration Menu v5).
    ///
    /// Every property is a PROXY straight into <see cref="TwaSettings"/> — MCM never owns a
    /// second copy of any value. The result is one precedence rule with no syncing code:
    /// the text file loads first (OnSubModuleLoad), then MCM registers and pushes whatever the
    /// player last saved in the menu over it. No MCM installed → the text file simply stays
    /// in charge.
    ///
    /// IMPORTANT: nothing outside <see cref="McmIntegration"/> may reference this class. Its
    /// base type lives in MCMv5.dll, so merely JIT-compiling a method that touches it throws
    /// when MCM is not installed. That is the soft-dependency contract.
    /// </summary>
    internal sealed class McmSettings : AttributeGlobalSettings<McmSettings>
    {
        public override string Id => "TacticalWarfareAI_v1";
        public override string DisplayName => "Tactical Warfare AI";
        public override string FolderName => "TacticalWarfareAI";
        public override string FormatType => "json2";

        // ------------------------------------------------------------ 1. formations
        [SettingPropertyBool("Enable Formation Intelligence", Order = 0, RequireRestart = false,
            HintText = "Formations react to what is happening: shield wall under arrow fire, square against cavalry, cavalry pincer flanking.")]
        [SettingPropertyGroup("1. Formations", GroupOrder = 1)]
        public bool EnableFormationIntelligence
        {
            get => TwaSettings.EnableFormationIntelligence;
            set => TwaSettings.EnableFormationIntelligence = value;
        }

        [SettingPropertyFloatingInteger("Shield Wall Under-Fire Ratio", 0.01f, 1f, "0.00", Order = 1, RequireRestart = false,
            HintText = "Fraction of a formation that must be under missile fire before it locks shields. Default 0.12.")]
        [SettingPropertyGroup("1. Formations", GroupOrder = 1)]
        public float ShieldWallUnderFireRatio
        {
            get => TwaSettings.ShieldWallUnderFireRatio;
            set => TwaSettings.ShieldWallUnderFireRatio = value;
        }

        [SettingPropertyFloatingInteger("Shield Wall Min Shield Ratio", 0.05f, 1f, "0.00", Order = 2, RequireRestart = false,
            HintText = "Minimum fraction of the formation that actually carries a shield. Default 0.45.")]
        [SettingPropertyGroup("1. Formations", GroupOrder = 1)]
        public float ShieldWallMinShieldRatio
        {
            get => TwaSettings.ShieldWallMinShieldRatio;
            set => TwaSettings.ShieldWallMinShieldRatio = value;
        }

        [SettingPropertyFloatingInteger("Cavalry Threat Distance", 20f, 200f, "0", Order = 3, RequireRestart = false,
            HintText = "Distance (m) at which approaching enemy cavalry counts as a charge. Default 70.")]
        [SettingPropertyGroup("1. Formations", GroupOrder = 1)]
        public float CavalryThreatDistance
        {
            get => TwaSettings.CavalryThreatDistance;
            set => TwaSettings.CavalryThreatDistance = value;
        }

        [SettingPropertyFloatingInteger("Cavalry Threat Ratio", 0.05f, 1f, "0.00", Order = 4, RequireRestart = false,
            HintText = "Enemy cavalry ratio that triggers an anti-cavalry arrangement. Default 0.30.")]
        [SettingPropertyGroup("1. Formations", GroupOrder = 1)]
        public float CavalryThreatRatio
        {
            get => TwaSettings.CavalryThreatRatio;
            set => TwaSettings.CavalryThreatRatio = value;
        }

        [SettingPropertyFloatingInteger("Melee Contact Distance", 2f, 30f, "0", Order = 5, RequireRestart = false,
            HintText = "Below this distance (m) to the nearest enemy the formation is 'in melee' and stops re-arranging. Default 9.")]
        [SettingPropertyGroup("1. Formations", GroupOrder = 1)]
        public float MeleeContactDistance
        {
            get => TwaSettings.MeleeContactDistance;
            set => TwaSettings.MeleeContactDistance = value;
        }

        [SettingPropertyBool("Enable Cavalry Pincer", Order = 6, RequireRestart = false,
            HintText = "Idle cavalry swings wide and charges the enemy rear instead of charging head-on.")]
        [SettingPropertyGroup("1. Formations", GroupOrder = 1)]
        public bool EnablePincer
        {
            get => TwaSettings.EnablePincer;
            set => TwaSettings.EnablePincer = value;
        }

        [SettingPropertyFloatingInteger("Pincer Lateral Offset", 5f, 100f, "0", Order = 7, RequireRestart = false,
            HintText = "How far to the side of the target the flanking waypoint sits (m). Default 28.")]
        [SettingPropertyGroup("1. Formations", GroupOrder = 1)]
        public float PincerLateralOffset
        {
            get => TwaSettings.PincerLateralOffset;
            set => TwaSettings.PincerLateralOffset = value;
        }

        [SettingPropertyFloatingInteger("Pincer Rear Offset", 0f, 100f, "0", Order = 8, RequireRestart = false,
            HintText = "How far behind the target the flanking waypoint sits (m). Default 18.")]
        [SettingPropertyGroup("1. Formations", GroupOrder = 1)]
        public float PincerRearOffset
        {
            get => TwaSettings.PincerRearOffset;
            set => TwaSettings.PincerRearOffset = value;
        }

        [SettingPropertyFloatingInteger("Pincer Commit Distance", 5f, 60f, "0", Order = 9, RequireRestart = false,
            HintText = "Distance (m) from the waypoint at which the flankers convert to a charge. Default 16.")]
        [SettingPropertyGroup("1. Formations", GroupOrder = 1)]
        public float PincerCommitDistance
        {
            get => TwaSettings.PincerCommitDistance;
            set => TwaSettings.PincerCommitDistance = value;
        }

        // ------------------------------------------------------------ 2. melee skill
        [SettingPropertyBool("Enable Melee Skill Scaling", Order = 0, RequireRestart = false,
            HintText = "Individual duelling ability scales with troop tier: recruits flail, elites chamber-block and riposte. Combat Fatigue needs this ON.")]
        [SettingPropertyGroup("2. Melee Skill", GroupOrder = 2)]
        public bool EnableMeleeSkillScaling
        {
            get => TwaSettings.EnableMeleeSkillScaling;
            set => TwaSettings.EnableMeleeSkillScaling = value;
        }

        [SettingPropertyInteger("Recruit Level", 1, 20, "0", Order = 1, RequireRestart = false,
            HintText = "Troop level treated as tier 0. Below this everyone fights like a recruit. Default 6.")]
        [SettingPropertyGroup("2. Melee Skill", GroupOrder = 2)]
        public int RecruitLevel
        {
            get => TwaSettings.RecruitLevel;
            set => TwaSettings.RecruitLevel = value;
        }

        [SettingPropertyInteger("Elite Level", 15, 63, "0", Order = 2, RequireRestart = false,
            HintText = "Troop level treated as max tier: at or above this, full skill. Default 31.")]
        [SettingPropertyGroup("2. Melee Skill", GroupOrder = 2)]
        public int EliteLevel
        {
            get => TwaSettings.EliteLevel;
            set => TwaSettings.EliteLevel = value;
        }

        [SettingPropertyFloatingInteger("Min Skill Factor", 0f, 1f, "0.00", Order = 3, RequireRestart = false,
            HintText = "Skill floor for the very worst troops. Default 0.10.")]
        [SettingPropertyGroup("2. Melee Skill", GroupOrder = 2)]
        public float MinSkillFactor
        {
            get => TwaSettings.MinSkillFactor;
            set => TwaSettings.MinSkillFactor = value;
        }

        [SettingPropertyFloatingInteger("Melee Skill Strength", 0f, 1f, "0.00", Order = 4, RequireRestart = false,
            HintText = "Blends the whole curve against vanilla: 0 = untouched vanilla, 1 = full effect. Default 1.00.")]
        [SettingPropertyGroup("2. Melee Skill", GroupOrder = 2)]
        public float MeleeSkillStrength
        {
            get => TwaSettings.MeleeSkillStrength;
            set => TwaSettings.MeleeSkillStrength = value;
        }

        // ------------------------------------------------------------ 3. targeting
        [SettingPropertyBool("Enable Target Prioritization", Order = 0, RequireRestart = false,
            HintText = "Ranged units pick smarter targets: charging cavalry over distant infantry, exposed men over shielded ones. Applies from the next battle.")]
        [SettingPropertyGroup("3. Targeting", GroupOrder = 3)]
        public bool EnableTargetPrioritization
        {
            get => TwaSettings.EnableTargetPrioritization;
            set => TwaSettings.EnableTargetPrioritization = value;
        }

        [SettingPropertyFloatingInteger("Target Scan Radius", 10f, 100f, "0", Order = 1, RequireRestart = false,
            HintText = "Radius (m) scanned when looking for a better target. Default 35.")]
        [SettingPropertyGroup("3. Targeting", GroupOrder = 3)]
        public float TargetScanRadius
        {
            get => TwaSettings.TargetScanRadius;
            set => TwaSettings.TargetScanRadius = value;
        }

        [SettingPropertyBool("Allow Horse Targets (experimental)", Order = 2, RequireRestart = false,
            HintText = "Let archers aim at the horse instead of the rider. Experimental: the engine's aim solver is not documented to accept mounts.")]
        [SettingPropertyGroup("3. Targeting", GroupOrder = 3)]
        public bool AllowHorseTargets
        {
            get => TwaSettings.AllowHorseTargets;
            set => TwaSettings.AllowHorseTargets = value;
        }

        // ------------------------------------------------------------ 4. spacing
        [SettingPropertyBool("Enable Spacing Control", Order = 0, RequireRestart = false,
            HintText = "Engagement distance follows weapon reach (pikes hold out, swords step in) and blobbed-up fighters spread out. Applies from the next battle.")]
        [SettingPropertyGroup("4. Spacing", GroupOrder = 4)]
        public bool EnableSpacingControl
        {
            get => TwaSettings.EnableSpacingControl;
            set => TwaSettings.EnableSpacingControl = value;
        }

        [SettingPropertyFloatingInteger("Reference Weapon Reach", 50f, 300f, "0", Order = 1, RequireRestart = false,
            HintText = "Weapon length (cm) that maps to normal spacing. Default 110.")]
        [SettingPropertyGroup("4. Spacing", GroupOrder = 4)]
        public float ReferenceWeaponReach
        {
            get => TwaSettings.ReferenceWeaponReach;
            set => TwaSettings.ReferenceWeaponReach = value;
        }

        [SettingPropertyFloatingInteger("Min Spacing Factor", 0.3f, 1f, "0.00", Order = 2, RequireRestart = false,
            HintText = "Shortest allowed engagement-distance multiplier. Default 0.70.")]
        [SettingPropertyGroup("4. Spacing", GroupOrder = 4)]
        public float MinSpacingFactor
        {
            get => TwaSettings.MinSpacingFactor;
            set => TwaSettings.MinSpacingFactor = value;
        }

        [SettingPropertyFloatingInteger("Max Spacing Factor", 1f, 5f, "0.00", Order = 3, RequireRestart = false,
            HintText = "Longest allowed engagement-distance multiplier. Default 2.30.")]
        [SettingPropertyGroup("4. Spacing", GroupOrder = 4)]
        public float MaxSpacingFactor
        {
            get => TwaSettings.MaxSpacingFactor;
            set => TwaSettings.MaxSpacingFactor = value;
        }

        [SettingPropertyFloatingInteger("Blob Radius", 0.5f, 5f, "0.0", Order = 4, RequireRestart = false,
            HintText = "Allies inside this radius (m) count towards blobbing. Default 1.7.")]
        [SettingPropertyGroup("4. Spacing", GroupOrder = 4)]
        public float BlobRadius
        {
            get => TwaSettings.BlobRadius;
            set => TwaSettings.BlobRadius = value;
        }

        [SettingPropertyInteger("Blob Ally Threshold", 1, 12, "0", Order = 5, RequireRestart = false,
            HintText = "More allies than this inside the blob radius = blobbed, spread out. Default 4.")]
        [SettingPropertyGroup("4. Spacing", GroupOrder = 4)]
        public int BlobAllyThreshold
        {
            get => TwaSettings.BlobAllyThreshold;
            set => TwaSettings.BlobAllyThreshold = value;
        }

        [SettingPropertyInteger("Surround Advantage", 1, 10, "0", Order = 6, RequireRestart = false,
            HintText = "Enemies outnumbered by at least this many nearby allies get worked around instead of mobbed frontally. Default 3.")]
        [SettingPropertyGroup("4. Spacing", GroupOrder = 4)]
        public int SurroundAdvantage
        {
            get => TwaSettings.SurroundAdvantage;
            set => TwaSettings.SurroundAdvantage = value;
        }

        // ------------------------------------------------------------ 5. combat fatigue
        [SettingPropertyBool("Enable Combat Fatigue", Order = 0, RequireRestart = false,
            HintText = "Soldiers tire: swinging, blocking and taking hits drain 0-100 stamina; exhausted men block and attack like recruits. Needs Melee Skill Scaling ON.")]
        [SettingPropertyGroup("5. Combat Fatigue", GroupOrder = 5)]
        public bool EnableCombatFatigue
        {
            get => TwaSettings.EnableCombatFatigue;
            set => TwaSettings.EnableCombatFatigue = value;
        }

        [SettingPropertyFloatingInteger("Swing Stamina Cost", 0f, 15f, "0.0", Order = 1, RequireRestart = false,
            HintText = "Stamina cost of one melee swing that connects with anything. Default 3.0.")]
        [SettingPropertyGroup("5. Combat Fatigue", GroupOrder = 5)]
        public float SwingStaminaCost
        {
            get => TwaSettings.SwingStaminaCost;
            set => TwaSettings.SwingStaminaCost = value;
        }

        [SettingPropertyFloatingInteger("Shield Block Stamina Cost", 0f, 15f, "0.0", Order = 2, RequireRestart = false,
            HintText = "Stamina cost of stopping a blow with a shield. Default 1.5.")]
        [SettingPropertyGroup("5. Combat Fatigue", GroupOrder = 5)]
        public float ShieldBlockStaminaCost
        {
            get => TwaSettings.ShieldBlockStaminaCost;
            set => TwaSettings.ShieldBlockStaminaCost = value;
        }

        [SettingPropertyFloatingInteger("Parry Stamina Cost", 0f, 15f, "0.0", Order = 3, RequireRestart = false,
            HintText = "Stamina cost of parrying with a weapon (includes chamber blocks). Default 2.5.")]
        [SettingPropertyGroup("5. Combat Fatigue", GroupOrder = 5)]
        public float ParryStaminaCost
        {
            get => TwaSettings.ParryStaminaCost;
            set => TwaSettings.ParryStaminaCost = value;
        }

        [SettingPropertyFloatingInteger("Stamina Cost Per Damage Taken", 0f, 1f, "0.00", Order = 4, RequireRestart = false,
            HintText = "Stamina lost per point of damage actually taken. Default 0.10.")]
        [SettingPropertyGroup("5. Combat Fatigue", GroupOrder = 5)]
        public float HitStaminaCostPerDamage
        {
            get => TwaSettings.HitStaminaCostPerDamage;
            set => TwaSettings.HitStaminaCostPerDamage = value;
        }

        [SettingPropertyFloatingInteger("Stamina Regen Per Second", 0f, 20f, "0.0", Order = 5, RequireRestart = false,
            HintText = "Stamina regained per second while resting. Default 3.5.")]
        [SettingPropertyGroup("5. Combat Fatigue", GroupOrder = 5)]
        public float StaminaRegenPerSecond
        {
            get => TwaSettings.StaminaRegenPerSecond;
            set => TwaSettings.StaminaRegenPerSecond = value;
        }

        [SettingPropertyFloatingInteger("Stamina Regen Delay", 0f, 15f, "0.0", Order = 6, RequireRestart = false,
            HintText = "Seconds after the last exertion before regeneration starts. Default 2.5.")]
        [SettingPropertyGroup("5. Combat Fatigue", GroupOrder = 5)]
        public float StaminaRegenDelay
        {
            get => TwaSettings.StaminaRegenDelay;
            set => TwaSettings.StaminaRegenDelay = value;
        }

        [SettingPropertyFloatingInteger("Fatigue Threshold", 1f, 100f, "0", Order = 7, RequireRestart = false,
            HintText = "Stamina level below which the skill penalty ramps in. Default 60.")]
        [SettingPropertyGroup("5. Combat Fatigue", GroupOrder = 5)]
        public float FatigueThreshold
        {
            get => TwaSettings.FatigueThreshold;
            set => TwaSettings.FatigueThreshold = value;
        }

        [SettingPropertyFloatingInteger("Fatigue Skill Floor", 0f, 1f, "0.00", Order = 8, RequireRestart = false,
            HintText = "Skill multiplier at zero stamina. 0.35 = an exhausted elite fights like a low-tier. Default 0.35.")]
        [SettingPropertyGroup("5. Combat Fatigue", GroupOrder = 5)]
        public float FatigueSkillFloor
        {
            get => TwaSettings.FatigueSkillFloor;
            set => TwaSettings.FatigueSkillFloor = value;
        }

        [SettingPropertyFloatingInteger("Fatigue Refresh Delta", 2f, 25f, "0", Order = 9, RequireRestart = false,
            HintText = "Stamina points of change before an agent's stats are re-run (the costly call). Lower = snappier, costlier. Default 8.")]
        [SettingPropertyGroup("5. Combat Fatigue", GroupOrder = 5)]
        public float FatigueRefreshDelta
        {
            get => TwaSettings.FatigueRefreshDelta;
            set => TwaSettings.FatigueRefreshDelta = value;
        }

        // ------------------------------------------------------------ 6. positioning & terrain
        [SettingPropertyBool("Enable Positioning & Terrain", Order = 0, RequireRestart = false,
            HintText = "Archers claim nearby high ground and shelter behind infantry when charged; defending infantry anchors on elevation. Field battles only.")]
        [SettingPropertyGroup("6. Positioning", GroupOrder = 6)]
        public bool EnablePositioning
        {
            get => TwaSettings.EnablePositioning;
            set => TwaSettings.EnablePositioning = value;
        }

        [SettingPropertyFloatingInteger("High Ground Search Radius", 20f, 150f, "0", Order = 1, RequireRestart = false,
            HintText = "Radius (m) archers scan for better ground. Default 55.")]
        [SettingPropertyGroup("6. Positioning", GroupOrder = 6)]
        public float HighGroundSearchRadius
        {
            get => TwaSettings.HighGroundSearchRadius;
            set => TwaSettings.HighGroundSearchRadius = value;
        }

        [SettingPropertyFloatingInteger("Min Height Advantage", 1f, 15f, "0.0", Order = 2, RequireRestart = false,
            HintText = "Minimum height gain (m) before relocating is worth it. Default 3.0.")]
        [SettingPropertyGroup("6. Positioning", GroupOrder = 6)]
        public float MinHeightAdvantage
        {
            get => TwaSettings.MinHeightAdvantage;
            set => TwaSettings.MinHeightAdvantage = value;
        }

        [SettingPropertyFloatingInteger("Max Detach Distance", 30f, 200f, "0", Order = 3, RequireRestart = false,
            HintText = "Archers never take a hill farther than this (m) from their own infantry. Default 90.")]
        [SettingPropertyGroup("6. Positioning", GroupOrder = 6)]
        public float MaxDetachDistance
        {
            get => TwaSettings.MaxDetachDistance;
            set => TwaSettings.MaxDetachDistance = value;
        }

        [SettingPropertyFloatingInteger("Archer Threat Distance", 15f, 120f, "0", Order = 4, RequireRestart = false,
            HintText = "Enemy melee closer than this (m) sends foot archers behind the infantry. Default 45.")]
        [SettingPropertyGroup("6. Positioning", GroupOrder = 6)]
        public float ArcherThreatDistance
        {
            get => TwaSettings.ArcherThreatDistance;
            set => TwaSettings.ArcherThreatDistance = value;
        }

        [SettingPropertyFloatingInteger("Shelter Depth", 5f, 60f, "0", Order = 5, RequireRestart = false,
            HintText = "How far behind the infantry line sheltering archers stand (m). Default 22.")]
        [SettingPropertyGroup("6. Positioning", GroupOrder = 6)]
        public float ShelterDepth
        {
            get => TwaSettings.ShelterDepth;
            set => TwaSettings.ShelterDepth = value;
        }

        [SettingPropertyFloatingInteger("Position Commit Seconds", 2f, 30f, "0", Order = 6, RequireRestart = false,
            HintText = "Seconds a formation commits to an ordered position before reconsidering. Prevents stutter. Default 8.")]
        [SettingPropertyGroup("6. Positioning", GroupOrder = 6)]
        public float PositionCommitSeconds
        {
            get => TwaSettings.PositionCommitSeconds;
            set => TwaSettings.PositionCommitSeconds = value;
        }

        [SettingPropertyFloatingInteger("Defend High Ground Radius", 10f, 100f, "0", Order = 7, RequireRestart = false,
            HintText = "Radius (m) the main infantry line scans when anchoring defensively. Default 40.")]
        [SettingPropertyGroup("6. Positioning", GroupOrder = 6)]
        public float DefendHighGroundRadius
        {
            get => TwaSettings.DefendHighGroundRadius;
            set => TwaSettings.DefendHighGroundRadius = value;
        }

        [SettingPropertyFloatingInteger("Defend Min Enemy Distance", 30f, 200f, "0", Order = 8, RequireRestart = false,
            HintText = "The infantry anchor only runs while the nearest enemy melee is beyond this (m). Default 80.")]
        [SettingPropertyGroup("6. Positioning", GroupOrder = 6)]
        public float DefendMinEnemyDistance
        {
            get => TwaSettings.DefendMinEnemyDistance;
            set => TwaSettings.DefendMinEnemyDistance = value;
        }

        // ------------------------------------------------------------ 7. fire discipline
        [SettingPropertyBool("Enable Fire Discipline", Order = 0, RequireRestart = false,
            HintText = "Master switch for archer fire control: hold fire out of effective range, volley together, do not shoot through your own line.")]
        [SettingPropertyGroup("7. Fire Discipline", GroupOrder = 7)]
        public bool EnableFireDiscipline
        {
            get => TwaSettings.EnableFireDiscipline;
            set => TwaSettings.EnableFireDiscipline = value;
        }

        [SettingPropertyBool("Hold Fire Out Of Range", Order = 1, RequireRestart = false,
            HintText = "Archers save arrows instead of loosing the moment anything is technically in range.")]
        [SettingPropertyGroup("7. Fire Discipline", GroupOrder = 7)]
        public bool EnableRangeDiscipline
        {
            get => TwaSettings.EnableRangeDiscipline;
            set => TwaSettings.EnableRangeDiscipline = value;
        }

        [SettingPropertyFloatingInteger("Open Fire At (fraction of range)", 0.2f, 1f, "0.00", Order = 2, RequireRestart = false,
            HintText = "A holding formation opens fire once the enemy is inside this fraction of its real missile range. Default 0.70.")]
        [SettingPropertyGroup("7. Fire Discipline", GroupOrder = 7)]
        public float EffectiveRangeFraction
        {
            get => TwaSettings.EffectiveRangeFraction;
            set => TwaSettings.EffectiveRangeFraction = value;
        }

        [SettingPropertyFloatingInteger("Cease Fire At (fraction of range)", 0.3f, 1.2f, "0.00", Order = 3, RequireRestart = false,
            HintText = "A firing formation stops beyond this fraction of range. Keep it ABOVE 'Open Fire At' — the gap is what stops the order flapping. Default 0.85.")]
        [SettingPropertyGroup("7. Fire Discipline", GroupOrder = 7)]
        public float HoldFireRangeFraction
        {
            get => TwaSettings.HoldFireRangeFraction;
            set => TwaSettings.HoldFireRangeFraction = value;
        }

        [SettingPropertyBool("Concentrate Volleys", Order = 4, RequireRestart = false,
            HintText = "All ranged formations on a team shoot at the same enemy formation, so volleys break one unit instead of scratching four.")]
        [SettingPropertyGroup("7. Fire Discipline", GroupOrder = 7)]
        public bool EnableFocusFire
        {
            get => TwaSettings.EnableFocusFire;
            set => TwaSettings.EnableFocusFire = value;
        }

        [SettingPropertyFloatingInteger("Focus Fire Bonus", 0f, 200f, "0", Order = 5, RequireRestart = false,
            HintText = "How strongly archers prefer the concentrated target. A nudge, not a command: an incoming rider still outranks it. Default 45.")]
        [SettingPropertyGroup("7. Fire Discipline", GroupOrder = 7)]
        public float FocusFireBonus
        {
            get => TwaSettings.FocusFireBonus;
            set => TwaSettings.FocusFireBonus = value;
        }

        [SettingPropertyFloatingInteger("Focus Switch Hysteresis", 0f, 150f, "0", Order = 6, RequireRestart = false,
            HintText = "How much better a new target must be before the team switches focus. Higher = more stubborn. Default 35.")]
        [SettingPropertyGroup("7. Fire Discipline", GroupOrder = 7)]
        public float FocusSwitchHysteresis
        {
            get => TwaSettings.FocusSwitchHysteresis;
            set => TwaSettings.FocusSwitchHysteresis = value;
        }

        [SettingPropertyBool("Check Friendly Firing Lane", Order = 7, RequireRestart = false,
            HintText = "Hold fire when your own infantry stands between the archers and their target.")]
        [SettingPropertyGroup("7. Fire Discipline", GroupOrder = 7)]
        public bool EnableFriendlyLaneCheck
        {
            get => TwaSettings.EnableFriendlyLaneCheck;
            set => TwaSettings.EnableFriendlyLaneCheck = value;
        }

        [SettingPropertyFloatingInteger("Friendly Lane Half Width", 0f, 30f, "0", Order = 8, RequireRestart = false,
            HintText = "Half-width (m) of the firing corridor, on top of the ally formation's own width. Higher = more cautious. Default 6.")]
        [SettingPropertyGroup("7. Fire Discipline", GroupOrder = 7)]
        public float FriendlyLaneHalfWidth
        {
            get => TwaSettings.FriendlyLaneHalfWidth;
            set => TwaSettings.FriendlyLaneHalfWidth = value;
        }

        [SettingPropertyFloatingInteger("Shoot Over Height Margin", 0f, 20f, "0.0", Order = 9, RequireRestart = false,
            HintText = "Height advantage (m) that lets archers shoot over their own line instead of holding. Default 2.5.")]
        [SettingPropertyGroup("7. Fire Discipline", GroupOrder = 7)]
        public float ShootOverHeightMargin
        {
            get => TwaSettings.ShootOverHeightMargin;
            set => TwaSettings.ShootOverHeightMargin = value;
        }

        // ------------------------------------------------------------ 8. weapon choice
        [SettingPropertyBool("Enable Weapon Choice", Order = 0, RequireRestart = false,
            HintText = "Spearmen draw a sidearm once the enemy is inside the point, and keep the spear out while holding a braced line — the reason soldiers carried two weapons.")]
        [SettingPropertyGroup("8. Weapon Choice", GroupOrder = 8)]
        public bool EnableWeaponChoice
        {
            get => TwaSettings.EnableWeaponChoice;
            set => TwaSettings.EnableWeaponChoice = value;
        }

        [SettingPropertyFloatingInteger("Polearm Min Useful Fraction", 0.2f, 1f, "0.00", Order = 1, RequireRestart = false,
            HintText = "Fraction of its own length inside which a polearm is useless. 0.55 = a 2.5 m spear gives up at about 1.4 m. Default 0.55.")]
        [SettingPropertyGroup("8. Weapon Choice", GroupOrder = 8)]
        public float PolearmMinUsefulFraction
        {
            get => TwaSettings.PolearmMinUsefulFraction;
            set => TwaSettings.PolearmMinUsefulFraction = value;
        }

        [SettingPropertyFloatingInteger("Crowded Polearm Favor", 0f, 1f, "0.00", Order = 2, RequireRestart = false,
            HintText = "How much the spear is still wanted once the enemy is inside the point. Lower = drops it sooner. Default 0.25.")]
        [SettingPropertyGroup("8. Weapon Choice", GroupOrder = 8)]
        public float CrowdedPolearmFavor
        {
            get => TwaSettings.CrowdedPolearmFavor;
            set => TwaSettings.CrowdedPolearmFavor = value;
        }

        [SettingPropertyFloatingInteger("Crowded Sidearm Favor", 1f, 5f, "0.00", Order = 3, RequireRestart = false,
            HintText = "How strongly the sword is wanted in that same crush. Default 2.20.")]
        [SettingPropertyGroup("8. Weapon Choice", GroupOrder = 8)]
        public float CrowdedSidearmFavor
        {
            get => TwaSettings.CrowdedSidearmFavor;
            set => TwaSettings.CrowdedSidearmFavor = value;
        }

        [SettingPropertyFloatingInteger("Braced Polearm Favor", 1f, 5f, "0.00", Order = 4, RequireRestart = false,
            HintText = "How strongly the spear is kept out while holding a braced line with distance to spare. Default 1.60.")]
        [SettingPropertyGroup("8. Weapon Choice", GroupOrder = 8)]
        public float BracedPolearmFavor
        {
            get => TwaSettings.BracedPolearmFavor;
            set => TwaSettings.BracedPolearmFavor = value;
        }

        [SettingPropertyFloatingInteger("Two-Handed Crush Distance", 0.5f, 6f, "0.0", Order = 5, RequireRestart = false,
            HintText = "Distance (m) below which a two-hander in a close line has no room to swing. Default 2.2.")]
        [SettingPropertyGroup("8. Weapon Choice", GroupOrder = 8)]
        public float TwoHandedCrushDistance
        {
            get => TwaSettings.TwoHandedCrushDistance;
            set => TwaSettings.TwoHandedCrushDistance = value;
        }

        [SettingPropertyFloatingInteger("Weapon Choice Scan Radius", 4f, 40f, "0", Order = 6, RequireRestart = false,
            HintText = "Radius (m) of the fallback search for the enemy that decides weapon choice. Default 12.")]
        [SettingPropertyGroup("8. Weapon Choice", GroupOrder = 8)]
        public float WeaponChoiceScanRadius
        {
            get => TwaSettings.WeaponChoiceScanRadius;
            set => TwaSettings.WeaponChoiceScanRadius = value;
        }

        [SettingPropertyBool("Assertive Weapon Switch", Order = 7, RequireRestart = false,
            HintText = "Force the wield with the game's own method instead of only nudging the AI's preference. Guarantees the switch; can look abrupt. Try this if the nudge alone does nothing.")]
        [SettingPropertyGroup("8. Weapon Choice", GroupOrder = 8)]
        public bool AssertiveWeaponSwitch
        {
            get => TwaSettings.AssertiveWeaponSwitch;
            set => TwaSettings.AssertiveWeaponSwitch = value;
        }

        [SettingPropertyFloatingInteger("Weapon Switch Cooldown", 1f, 30f, "0", Order = 8, RequireRestart = false,
            HintText = "Seconds before the same soldier may be forced to switch weapons again. Default 6.")]
        [SettingPropertyGroup("8. Weapon Choice", GroupOrder = 8)]
        public float WeaponSwitchCooldown
        {
            get => TwaSettings.WeaponSwitchCooldown;
            set => TwaSettings.WeaponSwitchCooldown = value;
        }

        // ------------------------------------------------------------ 9. fear
        [SettingPropertyBool("Enable Combat Hesitation", Order = 0, RequireRestart = false,
            HintText = "Men are afraid. Lines close to weapon distance and hover; the fighting happens in short surges by a committed minority. Driven by the game's own morale value, plus troop tier, local odds and exhaustion.")]
        [SettingPropertyGroup("9. Fear", GroupOrder = 9)]
        public bool EnableCombatHesitation
        {
            get => TwaSettings.EnableCombatHesitation;
            set => TwaSettings.EnableCombatHesitation = value;
        }

        [SettingPropertyFloatingInteger("Committed Contact Distance", 1f, 8f, "0.0", Order = 1, RequireRestart = false,
            HintText = "Inside this distance (m) the man is already committed and fear stops applying — he fights instead of freezing. Default 2.6.")]
        [SettingPropertyGroup("9. Fear", GroupOrder = 9)]
        public float CommittedContactDistance
        {
            get => TwaSettings.CommittedContactDistance;
            set => TwaSettings.CommittedContactDistance = value;
        }

        [SettingPropertyFloatingInteger("Max Hesitation Factor", 1f, 8f, "0.00", Order = 2, RequireRestart = false,
            HintText = "How much a terrified man drags his feet. Higher = the gap between the lines opens wider. Default 3.20.")]
        [SettingPropertyGroup("9. Fear", GroupOrder = 9)]
        public float MaxHesitationFactor
        {
            get => TwaSettings.MaxHesitationFactor;
            set => TwaSettings.MaxHesitationFactor = value;
        }

        [SettingPropertyFloatingInteger("Min Aggression Factor", 0.05f, 1f, "0.00", Order = 3, RequireRestart = false,
            HintText = "How little a terrified man swings. Lower = hovers with his guard up instead of attacking. Default 0.35.")]
        [SettingPropertyGroup("9. Fear", GroupOrder = 9)]
        public float MinAggressionFactor
        {
            get => TwaSettings.MinAggressionFactor;
            set => TwaSettings.MinAggressionFactor = value;
        }

        [SettingPropertyFloatingInteger("Surge Share", 0f, 1f, "0.00", Order = 4, RequireRestart = false,
            HintText = "Baseline fraction of a line committed and fighting at any moment; the rest hang back. Rotates every few seconds. Steady troops exceed it, levies fall short. Set to 1 to disable hesitation entirely. Default 0.30.")]
        [SettingPropertyGroup("9. Fear", GroupOrder = 9)]
        public float SurgeShare
        {
            get => TwaSettings.SurgeShare;
            set => TwaSettings.SurgeShare = value;
        }

        // ------------------------------------------------------------ 10. reading the opponent
        [SettingPropertyBool("Enable Opponent Reading", Order = 0, RequireRestart = false,
            HintText = "Each man adjusts his guard to the weapon in front of him: cover against a spear, work the angle against a shield, punish an unshielded two-hander. Sets the disposition — the engine still does the per-swing timing.")]
        [SettingPropertyGroup("10. Opponent Reading", GroupOrder = 10)]
        public bool EnableOpponentReading
        {
            get => TwaSettings.EnableOpponentReading;
            set => TwaSettings.EnableOpponentReading = value;
        }

        [SettingPropertyFloatingInteger("Vs Spear: Guard", 0.5f, 3f, "0.00", Order = 1, RequireRestart = false,
            HintText = "How much harder a man covers up against a polearm. Default 1.35.")]
        [SettingPropertyGroup("10. Opponent Reading", GroupOrder = 10)]
        public float VersusSpearGuard
        {
            get => TwaSettings.VersusSpearGuard;
            set => TwaSettings.VersusSpearGuard = value;
        }

        [SettingPropertyFloatingInteger("Vs Spear: Counter", 0.5f, 3f, "0.00", Order = 2, RequireRestart = false,
            HintText = "How hard he looks for the counter behind the thrust — the way you actually beat a spear. Default 1.50.")]
        [SettingPropertyGroup("10. Opponent Reading", GroupOrder = 10)]
        public float VersusSpearCounter
        {
            get => TwaSettings.VersusSpearCounter;
            set => TwaSettings.VersusSpearCounter = value;
        }

        [SettingPropertyFloatingInteger("Vs Shield: Aggression", 0.1f, 1.5f, "0.00", Order = 3, RequireRestart = false,
            HintText = "How much he still swings into a shield that is pointed at him. Low = stops feeding it and works around instead. Default 0.55.")]
        [SettingPropertyGroup("10. Opponent Reading", GroupOrder = 10)]
        public float VersusShieldAggression
        {
            get => TwaSettings.VersusShieldAggression;
            set => TwaSettings.VersusShieldAggression = value;
        }

        [SettingPropertyFloatingInteger("Vs Two-Hander: Aggression", 0.5f, 3f, "0.00", Order = 4, RequireRestart = false,
            HintText = "How hard he presses an unshielded two-hander — dangerous, but wide open between swings. Default 1.25.")]
        [SettingPropertyGroup("10. Opponent Reading", GroupOrder = 10)]
        public float VersusTwoHanderAggression
        {
            get => TwaSettings.VersusTwoHanderAggression;
            set => TwaSettings.VersusTwoHanderAggression = value;
        }

        [SettingPropertyFloatingInteger("Vs Two-Hander: Counter", 0.5f, 3f, "0.00", Order = 5, RequireRestart = false,
            HintText = "Counter-readiness against an unshielded two-hander. Default 1.40.")]
        [SettingPropertyGroup("10. Opponent Reading", GroupOrder = 10)]
        public float VersusTwoHanderCounter
        {
            get => TwaSettings.VersusTwoHanderCounter;
            set => TwaSettings.VersusTwoHanderCounter = value;
        }

        // ------------------------------------------------------------ 11. morale
        [SettingPropertyBool("Enable Morale Shock", Order = 0, RequireRestart = false,
            HintText = "Battles are decided when a side runs, not when it dies. Deaths nearby, a fallen captain and enemies on the flank drain morale; a living captain steadies. Feeds the game's own morale so a break still looks vanilla.")]
        [SettingPropertyGroup("11. Morale", GroupOrder = 11)]
        public bool EnableMoraleShock
        {
            get => TwaSettings.EnableMoraleShock;
            set => TwaSettings.EnableMoraleShock = value;
        }

        [SettingPropertyFloatingInteger("Casualty Morale Hit", 0f, 20f, "0.0", Order = 1, RequireRestart = false,
            HintText = "Morale lost by a man standing right where a comrade fell, fading with distance. Default 3.5.")]
        [SettingPropertyGroup("11. Morale", GroupOrder = 11)]
        public float CasualtyMoraleHit
        {
            get => TwaSettings.CasualtyMoraleHit;
            set => TwaSettings.CasualtyMoraleHit = value;
        }

        [SettingPropertyFloatingInteger("Casualty Shock Radius", 2f, 30f, "0", Order = 2, RequireRestart = false,
            HintText = "Radius (m) within which a death is felt at all. Default 9.")]
        [SettingPropertyGroup("11. Morale", GroupOrder = 11)]
        public float CasualtyShockRadius
        {
            get => TwaSettings.CasualtyShockRadius;
            set => TwaSettings.CasualtyShockRadius = value;
        }

        [SettingPropertyFloatingInteger("Captain Loss Morale Hit", 0f, 60f, "0", Order = 3, RequireRestart = false,
            HintText = "Morale lost by the WHOLE formation when its captain falls. Default 14.")]
        [SettingPropertyGroup("11. Morale", GroupOrder = 11)]
        public float CaptainLossMoraleHit
        {
            get => TwaSettings.CaptainLossMoraleHit;
            set => TwaSettings.CaptainLossMoraleHit = value;
        }

        [SettingPropertyBool("Enable Flank Shock", Order = 4, RequireRestart = false,
            HintText = "Enemies arriving on the flank or rear drain morale. Historically this, not frontal pressure, is what broke formations.")]
        [SettingPropertyGroup("11. Morale", GroupOrder = 11)]
        public bool EnableFlankShock
        {
            get => TwaSettings.EnableFlankShock;
            set => TwaSettings.EnableFlankShock = value;
        }

        [SettingPropertyFloatingInteger("Flank Morale Drain", 0f, 25f, "0.0", Order = 5, RequireRestart = false,
            HintText = "Morale drained per second while an enemy formation sits off the flank or rear. Default 4.")]
        [SettingPropertyGroup("11. Morale", GroupOrder = 11)]
        public float FlankMoraleDrain
        {
            get => TwaSettings.FlankMoraleDrain;
            set => TwaSettings.FlankMoraleDrain = value;
        }

        [SettingPropertyFloatingInteger("Flank Shock Radius", 10f, 150f, "0", Order = 6, RequireRestart = false,
            HintText = "Radius (m) within which an enemy formation counts as a flanking threat. Default 45.")]
        [SettingPropertyGroup("11. Morale", GroupOrder = 11)]
        public float FlankShockRadius
        {
            get => TwaSettings.FlankShockRadius;
            set => TwaSettings.FlankShockRadius = value;
        }

        [SettingPropertyFloatingInteger("Flank Cosine Threshold", 0f, 0.9f, "0.00", Order = 7, RequireRestart = false,
            HintText = "How far off the front counts as a flank. 0.35 is roughly outside a 70-degree frontal cone; higher = more paranoid. Default 0.35.")]
        [SettingPropertyGroup("11. Morale", GroupOrder = 11)]
        public float FlankCosineThreshold
        {
            get => TwaSettings.FlankCosineThreshold;
            set => TwaSettings.FlankCosineThreshold = value;
        }

        [SettingPropertyBool("Enable Captain Steadying", Order = 8, RequireRestart = false,
            HintText = "A living captain holds his men together. This is the counterweight that stops every formation eventually routing.")]
        [SettingPropertyGroup("11. Morale", GroupOrder = 11)]
        public bool EnableCaptainSteadying
        {
            get => TwaSettings.EnableCaptainSteadying;
            set => TwaSettings.EnableCaptainSteadying = value;
        }

        [SettingPropertyFloatingInteger("Captain Steady Rate", 0f, 20f, "0.0", Order = 9, RequireRestart = false,
            HintText = "Morale restored per second to a man near his own captain. Default 3.")]
        [SettingPropertyGroup("11. Morale", GroupOrder = 11)]
        public float CaptainSteadyRate
        {
            get => TwaSettings.CaptainSteadyRate;
            set => TwaSettings.CaptainSteadyRate = value;
        }

        [SettingPropertyFloatingInteger("Captain Steady Radius", 3f, 60f, "0", Order = 10, RequireRestart = false,
            HintText = "Radius (m) of the captain's steadying presence. Default 15.")]
        [SettingPropertyGroup("11. Morale", GroupOrder = 11)]
        public float CaptainSteadyRadius
        {
            get => TwaSettings.CaptainSteadyRadius;
            set => TwaSettings.CaptainSteadyRadius = value;
        }

        // ------------------------------------------------------------ 12. cavalry cycle
        [SettingPropertyBool("Enable Cavalry Charge Cycle", Order = 0, RequireRestart = false,
            HintText = "Cavalry charges, rides clear once the momentum is gone, re-forms and charges again — instead of bogging down in the melee and being dragged off its horses. A pursuit is never interrupted.")]
        [SettingPropertyGroup("12. Cavalry Cycle", GroupOrder = 12)]
        public bool EnableCavalryCycle
        {
            get => TwaSettings.EnableCavalryCycle;
            set => TwaSettings.EnableCavalryCycle = value;
        }

        [SettingPropertyFloatingInteger("Spent Charge Speed", 0.5f, 8f, "0.0", Order = 1, RequireRestart = false,
            HintText = "Below this average speed (m/s) while in contact, the charge has spent itself and it is time to ride clear. Default 2.2.")]
        [SettingPropertyGroup("12. Cavalry Cycle", GroupOrder = 12)]
        public float SpentChargeSpeed
        {
            get => TwaSettings.SpentChargeSpeed;
            set => TwaSettings.SpentChargeSpeed = value;
        }

        [SettingPropertyFloatingInteger("Cavalry Contact Distance", 3f, 40f, "0", Order = 2, RequireRestart = false,
            HintText = "Distance (m) to the nearest enemy formation that counts as being in contact. Default 12.")]
        [SettingPropertyGroup("12. Cavalry Cycle", GroupOrder = 12)]
        public float CavalryContactDistance
        {
            get => TwaSettings.CavalryContactDistance;
            set => TwaSettings.CavalryContactDistance = value;
        }

        [SettingPropertyFloatingInteger("Charge Grace Period", 1f, 30f, "0", Order = 3, RequireRestart = false,
            HintText = "Seconds after a charge starts before it may be judged spent. Stops a charge being pulled out while it is still cutting through. Default 6.")]
        [SettingPropertyGroup("12. Cavalry Cycle", GroupOrder = 12)]
        public float ChargeGracePeriod
        {
            get => TwaSettings.ChargeGracePeriod;
            set => TwaSettings.ChargeGracePeriod = value;
        }

        [SettingPropertyFloatingInteger("Withdraw Distance", 20f, 200f, "0", Order = 4, RequireRestart = false,
            HintText = "How far back (m) the squadron rides to re-form. Default 70.")]
        [SettingPropertyGroup("12. Cavalry Cycle", GroupOrder = 12)]
        public float WithdrawDistance
        {
            get => TwaSettings.WithdrawDistance;
            set => TwaSettings.WithdrawDistance = value;
        }

        [SettingPropertyFloatingInteger("Rally Arrival Tolerance", 5f, 50f, "0", Order = 5, RequireRestart = false,
            HintText = "Distance (m) from the rally point that counts as having arrived. Default 18.")]
        [SettingPropertyGroup("12. Cavalry Cycle", GroupOrder = 12)]
        public float RallyArrivalTolerance
        {
            get => TwaSettings.RallyArrivalTolerance;
            set => TwaSettings.RallyArrivalTolerance = value;
        }

        [SettingPropertyFloatingInteger("Rally Seconds", 0f, 20f, "0", Order = 6, RequireRestart = false,
            HintText = "Seconds spent re-forming before charging again. Default 4.")]
        [SettingPropertyGroup("12. Cavalry Cycle", GroupOrder = 12)]
        public float RallySeconds
        {
            get => TwaSettings.RallySeconds;
            set => TwaSettings.RallySeconds = value;
        }

        [SettingPropertyFloatingInteger("Max Withdraw Seconds", 5f, 60f, "0", Order = 7, RequireRestart = false,
            HintText = "Give up on reaching the rally point after this long and re-form anyway. Stops a blocked squadron riding forever. Default 20.")]
        [SettingPropertyGroup("12. Cavalry Cycle", GroupOrder = 12)]
        public float MaxWithdrawSeconds
        {
            get => TwaSettings.MaxWithdrawSeconds;
            set => TwaSettings.MaxWithdrawSeconds = value;
        }

        [SettingPropertyFloatingInteger("Pursuit Power Ratio", 0f, 1f, "0.00", Order = 8, RequireRestart = false,
            HintText = "Local enemy/ally power below which this counts as a pursuit rather than a stalled charge — and a pursuit is never interrupted. Default 0.45.")]
        [SettingPropertyGroup("12. Cavalry Cycle", GroupOrder = 12)]
        public float PursuitPowerRatio
        {
            get => TwaSettings.PursuitPowerRatio;
            set => TwaSettings.PursuitPowerRatio = value;
        }

        // ------------------------------------------------------------ 13. spear vs horse
        [SettingPropertyBool("Enable Anti-Cavalry Spear", Order = 0, RequireRestart = false,
            HintText = "Against a rider the spear stays out at every distance and the man plants himself. NOTE: bracing itself cannot be commanded — the engine owns it. This stops the mod preventing a brace and holds the posture that allows one.")]
        [SettingPropertyGroup("13. Spear vs Horse", GroupOrder = 13)]
        public bool EnableAntiCavalrySpear
        {
            get => TwaSettings.EnableAntiCavalrySpear;
            set => TwaSettings.EnableAntiCavalrySpear = value;
        }

        [SettingPropertyFloatingInteger("Anti-Cavalry Polearm Favor", 1f, 5f, "0.00", Order = 1, RequireRestart = false,
            HintText = "How strongly the spear is kept in hand against a mounted enemy. Default 2.50.")]
        [SettingPropertyGroup("13. Spear vs Horse", GroupOrder = 13)]
        public float AntiCavalryPolearmFavor
        {
            get => TwaSettings.AntiCavalryPolearmFavor;
            set => TwaSettings.AntiCavalryPolearmFavor = value;
        }

        [SettingPropertyFloatingInteger("Anti-Cavalry Sidearm Favor", 0f, 1f, "0.00", Order = 2, RequireRestart = false,
            HintText = "How much the sword is still wanted against a horse. Low = do not draw it. Default 0.30.")]
        [SettingPropertyGroup("13. Spear vs Horse", GroupOrder = 13)]
        public float AntiCavalrySidearmFavor
        {
            get => TwaSettings.AntiCavalrySidearmFavor;
            set => TwaSettings.AntiCavalrySidearmFavor = value;
        }

        [SettingPropertyFloatingInteger("Brace Stand Firm Factor", 1f, 10f, "0.0", Order = 3, RequireRestart = false,
            HintText = "How planted the spearman stands against a charge. Standing still is the whole technique, and it is what the engine needs before it will brace him. Default 4.0.")]
        [SettingPropertyGroup("13. Spear vs Horse", GroupOrder = 13)]
        public float BraceStandFirmFactor
        {
            get => TwaSettings.BraceStandFirmFactor;
            set => TwaSettings.BraceStandFirmFactor = value;
        }

        [SettingPropertyFloatingInteger("Brace Aggression Factor", 0.1f, 1.5f, "0.00", Order = 4, RequireRestart = false,
            HintText = "How much he still swings while set against a charge. Low = holds the point and lets the rider come onto it. Default 0.45.")]
        [SettingPropertyGroup("13. Spear vs Horse", GroupOrder = 13)]
        public float BraceAggressionFactor
        {
            get => TwaSettings.BraceAggressionFactor;
            set => TwaSettings.BraceAggressionFactor = value;
        }

        [SettingPropertyFloatingInteger("Brace Guard Factor", 0.5f, 3f, "0.00", Order = 5, RequireRestart = false,
            HintText = "Guard multiplier while set against a charge. Default 1.25.")]
        [SettingPropertyGroup("13. Spear vs Horse", GroupOrder = 13)]
        public float BraceGuardFactor
        {
            get => TwaSettings.BraceGuardFactor;
            set => TwaSettings.BraceGuardFactor = value;
        }

        // ------------------------------------------------------------ 14. engagement pairing
        [SettingPropertyBool("Enable Engagement Pairing", Order = 0, RequireRestart = false,
            HintText = "Stops the melee becoming a ball. Each man claims one opponent and keeps him; an enemy takes at most a couple of attackers; men with nobody free hold their place in the line instead of shouldering in.")]
        [SettingPropertyGroup("14. Engagement Pairing", GroupOrder = 14)]
        public bool EnableEngagementPairing
        {
            get => TwaSettings.EnableEngagementPairing;
            set => TwaSettings.EnableEngagementPairing = value;
        }

        [SettingPropertyInteger("Max Attackers Per Enemy", 1, 6, "0", Order = 1, RequireRestart = false,
            HintText = "How many men may be on one enemy. 2 gives the occasional two-on-one without letting a knot form. Raise it and the ball comes back. Default 2.")]
        [SettingPropertyGroup("14. Engagement Pairing", GroupOrder = 14)]
        public int MaxClaimantsPerEnemy
        {
            get => TwaSettings.MaxClaimantsPerEnemy;
            set => TwaSettings.MaxClaimantsPerEnemy = value;
        }

        [SettingPropertyFloatingInteger("Engagement Radius", 2f, 20f, "0", Order = 2, RequireRestart = false,
            HintText = "Radius (m) a man searches for someone to fight. Default 6.")]
        [SettingPropertyGroup("14. Engagement Pairing", GroupOrder = 14)]
        public float EngagementRadius
        {
            get => TwaSettings.EngagementRadius;
            set => TwaSettings.EngagementRadius = value;
        }

        [SettingPropertyFloatingInteger("Engagement Contact Distance", 1f, 15f, "0", Order = 3, RequireRestart = false,
            HintText = "An enemy this close (m) means the man is in a fight and the pairing applies. Default 4.")]
        [SettingPropertyGroup("14. Engagement Pairing", GroupOrder = 14)]
        public float EngagementContactDistance
        {
            get => TwaSettings.EngagementContactDistance;
            set => TwaSettings.EngagementContactDistance = value;
        }

        [SettingPropertyFloatingInteger("Duel Break Distance", 3f, 30f, "0", Order = 4, RequireRestart = false,
            HintText = "Once this far (m) from his opponent the duel is over and he picks again. Low = men change partners often; high = they chase. Default 9.")]
        [SettingPropertyGroup("14. Engagement Pairing", GroupOrder = 14)]
        public float DuelBreakDistance
        {
            get => TwaSettings.DuelBreakDistance;
            set => TwaSettings.DuelBreakDistance = value;
        }

        [SettingPropertyFloatingInteger("Distance Weight", 0f, 50f, "0", Order = 5, RequireRestart = false,
            HintText = "How strongly a man prefers the nearest opponent. Default 10.")]
        [SettingPropertyGroup("14. Engagement Pairing", GroupOrder = 14)]
        public float EngagementDistanceWeight
        {
            get => TwaSettings.EngagementDistanceWeight;
            set => TwaSettings.EngagementDistanceWeight = value;
        }

        [SettingPropertyFloatingInteger("Frontal Weight", 0f, 150f, "0", Order = 6, RequireRestart = false,
            HintText = "How strongly he refuses to cross the field for a target and fights his own frontage instead. This is a large part of what kills the swirl. Default 45.")]
        [SettingPropertyGroup("14. Engagement Pairing", GroupOrder = 14)]
        public float EngagementFrontalWeight
        {
            get => TwaSettings.EngagementFrontalWeight;
            set => TwaSettings.EngagementFrontalWeight = value;
        }

        [SettingPropertyFloatingInteger("Unclaimed Bonus", 0f, 100f, "0", Order = 7, RequireRestart = false,
            HintText = "Bonus for an enemy nobody is fighting yet. Spreads the melee into pairs rather than knots. Default 25.")]
        [SettingPropertyGroup("14. Engagement Pairing", GroupOrder = 14)]
        public float UnclaimedBonus
        {
            get => TwaSettings.UnclaimedBonus;
            set => TwaSettings.UnclaimedBonus = value;
        }

        [SettingPropertyBool("Hold The Line When Unmatched", Order = 8, RequireRestart = false,
            HintText = "A man with no free opponent is pinned to his formation slot instead of shouldering into a full fight. This is the single behaviour that prevents the ball — turn it off and the rest is much weaker.")]
        [SettingPropertyGroup("14. Engagement Pairing", GroupOrder = 14)]
        public bool HoldLineWhenUnmatched
        {
            get => TwaSettings.HoldLineWhenUnmatched;
            set => TwaSettings.HoldLineWhenUnmatched = value;
        }

        // ------------------------------------------------------------ 15. cavalry routing
        [SettingPropertyBool("Enable Cavalry Routing", Order = 0, RequireRestart = false,
            HintText = "Cavalry rides AROUND its own infantry instead of piling into the backs of it. Also re-forms on the wing rather than behind the friendly centre, which is where cavalry was historically deployed and for exactly this reason.")]
        [SettingPropertyGroup("15. Cavalry Routing", GroupOrder = 15)]
        public bool EnableCavalryRouting
        {
            get => TwaSettings.EnableCavalryRouting;
            set => TwaSettings.EnableCavalryRouting = value;
        }

        [SettingPropertyFloatingInteger("Lane Clearance", 0f, 30f, "0", Order = 1, RequireRestart = false,
            HintText = "Margin (m) added to a friendly formation's own width before it counts as blocking the path. Higher = gives its own men a wider berth. Default 8.")]
        [SettingPropertyGroup("15. Cavalry Routing", GroupOrder = 15)]
        public float CavalryLaneClearance
        {
            get => TwaSettings.CavalryLaneClearance;
            set => TwaSettings.CavalryLaneClearance = value;
        }

        [SettingPropertyFloatingInteger("Detour Margin", 0f, 50f, "0", Order = 2, RequireRestart = false,
            HintText = "Extra distance (m) the detour is pushed past the obstacle's edge. Default 12.")]
        [SettingPropertyGroup("15. Cavalry Routing", GroupOrder = 15)]
        public float CavalryDetourMargin
        {
            get => TwaSettings.CavalryDetourMargin;
            set => TwaSettings.CavalryDetourMargin = value;
        }

        [SettingPropertyBool("Check Destination Is Reachable", Order = 3, RequireRestart = false,
            HintText = "Ask the navmesh whether the destination can actually be walked to. A detour computed in flat 2D can land on the far side of a ravine.")]
        [SettingPropertyGroup("15. Cavalry Routing", GroupOrder = 15)]
        public bool EnableCavalryReachabilityCheck
        {
            get => TwaSettings.EnableCavalryReachabilityCheck;
            set => TwaSettings.EnableCavalryReachabilityCheck = value;
        }

        [SettingPropertyFloatingInteger("Path Agent Radius", 0.5f, 5f, "0.0", Order = 4, RequireRestart = false,
            HintText = "Agent radius (m) passed to the navmesh query. Default 1.5.")]
        [SettingPropertyGroup("15. Cavalry Routing", GroupOrder = 15)]
        public float CavalryPathAgentRadius
        {
            get => TwaSettings.CavalryPathAgentRadius;
            set => TwaSettings.CavalryPathAgentRadius = value;
        }

        [SettingPropertyFloatingInteger("Max Detour Ratio", 1.2f, 6f, "0.0", Order = 5, RequireRestart = false,
            HintText = "Reject a destination whose real walking path is longer than this multiple of the straight line — it is behind an obstacle. Default 2.5.")]
        [SettingPropertyGroup("15. Cavalry Routing", GroupOrder = 15)]
        public float CavalryMaxDetourRatio
        {
            get => TwaSettings.CavalryMaxDetourRatio;
            set => TwaSettings.CavalryMaxDetourRatio = value;
        }

        [SettingPropertyBool("Stage Cavalry On The Wing", Order = 6, RequireRestart = false,
            HintText = "Re-form on the flank of the friendly line rather than behind its centre. Prevention rather than cure: cavalry parked on the wing never has to cross its own army.")]
        [SettingPropertyGroup("15. Cavalry Routing", GroupOrder = 15)]
        public bool EnableCavalryWingStaging
        {
            get => TwaSettings.EnableCavalryWingStaging;
            set => TwaSettings.EnableCavalryWingStaging = value;
        }

        [SettingPropertyFloatingInteger("Wing Offset", 0f, 100f, "0", Order = 7, RequireRestart = false,
            HintText = "How far beyond the friendly line's own edge (m) the wing station sits. Default 25.")]
        [SettingPropertyGroup("15. Cavalry Routing", GroupOrder = 15)]
        public float CavalryWingOffset
        {
            get => TwaSettings.CavalryWingOffset;
            set => TwaSettings.CavalryWingOffset = value;
        }

        [SettingPropertyFloatingInteger("Wing Setback", 0f, 100f, "0", Order = 8, RequireRestart = false,
            HintText = "How far behind the friendly line (m) the wing station sits, so the squadron is covered while it re-forms. Default 20.")]
        [SettingPropertyGroup("15. Cavalry Routing", GroupOrder = 15)]
        public float CavalryWingSetback
        {
            get => TwaSettings.CavalryWingSetback;
            set => TwaSettings.CavalryWingSetback = value;
        }

        // ------------------------------------------------------------ performance
        [SettingPropertyFloatingInteger("Agent Pass Interval", 0.03f, 1f, "0.00", Order = 0, RequireRestart = false,
            HintText = "Seconds between agent passes (targeting + spacing + fatigue refreshes). Lower = snappier, costlier. Default 0.10.")]
        [SettingPropertyGroup("16. Performance", GroupOrder = 16)]
        public float AgentPassInterval
        {
            get => TwaSettings.AgentPassInterval;
            set => TwaSettings.AgentPassInterval = value;
        }

        [SettingPropertyInteger("Agents Per Pass", 16, 256, "0", Order = 1, RequireRestart = false,
            HintText = "Agents examined per pass. Higher = costlier. Default 64.")]
        [SettingPropertyGroup("16. Performance", GroupOrder = 16)]
        public int AgentsPerPass
        {
            get => TwaSettings.AgentsPerPass;
            set => TwaSettings.AgentsPerPass = value;
        }

        [SettingPropertyFloatingInteger("Formation Pass Interval", 0.25f, 3f, "0.00", Order = 2, RequireRestart = false,
            HintText = "Seconds between commander re-decisions. Default 0.75.")]
        [SettingPropertyGroup("16. Performance", GroupOrder = 16)]
        public float FormationPassInterval
        {
            get => TwaSettings.FormationPassInterval;
            set => TwaSettings.FormationPassInterval = value;
        }

        [SettingPropertyInteger("Stat Refreshes Per Pass", 2, 64, "0", Order = 3, RequireRestart = false,
            HintText = "Budget of Agent.UpdateAgentProperties() calls per pass — the expensive one, shared by spacing and fatigue. Default 12.")]
        [SettingPropertyGroup("16. Performance", GroupOrder = 16)]
        public int StatRefreshesPerPass
        {
            get => TwaSettings.StatRefreshesPerPass;
            set => TwaSettings.StatRefreshesPerPass = value;
        }

        // ------------------------------------------------------------ debug
        [SettingPropertyBool("Verbose Logging", Order = 0, RequireRestart = false,
            HintText = "Writes per-decision DEBUG lines to Documents\\Mount and Blade II Bannerlord\\Logs\\TacticalWarfareAI.log.")]
        [SettingPropertyGroup("17. Debug", GroupOrder = 17)]
        public bool VerboseLogging
        {
            get => TwaSettings.VerboseLogging;
            set => TwaSettings.VerboseLogging = value;
        }
    }
}
