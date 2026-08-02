using System;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace TacticalWarfareAI.Core
{
    /// <summary>
    /// Every tunable number lives here so nothing is hard-coded deep inside the AI code.
    /// Values are loaded from
    ///   Modules/TacticalWarfareAI/ModuleData/tactical_warfare_ai.txt
    /// (a plain "key = value" text file). If the file is missing, the defaults below are used.
    ///
    /// The performance budgets at the bottom are the reason this mod stays cheap in
    /// 1000+ unit battles: work per frame is CAPPED, so bigger battles refresh more
    /// slowly instead of costing more CPU. That trades responsiveness for a flat frame time.
    /// </summary>
    public static class TwaSettings
    {
        // ---------------------------------------------------------------- master switches
        public static bool EnableFormationIntelligence = true;   // feature 1
        public static bool EnableMeleeSkillScaling     = true;   // feature 2
        public static bool EnableTargetPrioritization  = true;   // feature 3
        public static bool EnableSpacingControl        = true;   // feature 4
        public static bool EnableCombatFatigue         = true;   // feature 5
        public static bool EnablePositioning           = true;   // feature 6
        public static bool EnableFireDiscipline        = true;   // feature 7
        public static bool EnableWeaponChoice          = true;   // feature 8
        public static bool EnableCombatHesitation      = true;   // feature 9
        public static bool EnableOpponentReading       = true;   // feature 10
        public static bool EnableMoraleShock           = true;   // feature 11
        public static bool EnableCavalryCycle          = true;   // feature 12
        public static bool EnableAntiCavalrySpear      = true;   // feature 13
        public static bool EnableEngagementPairing     = true;   // feature 14
        public static bool EnableCavalryRouting        = true;   // feature 15
        public static bool VerboseLogging              = false;

        // ------------------------------------------------------------- feature routing
        //
        // These three properties exist because the alternative â€” a hand-written list of flags
        // at each place that has to decide whether to do any work â€” produced the same defect
        // twice: a feature was added, one of the lists was not updated, and that feature was
        // silently dead whenever it was the only one enabled. Nothing logged, nothing crashed,
        // the counter simply stayed at zero.
        //
        // ADDING A FEATURE: put its flag in exactly one of the three lists below (or two, if
        // it genuinely runs in both places) and every gate in the codebase follows. No gate
        // anywhere else may test individual flags to decide whether to run at all.

        /// <summary>
        /// Any feature at all. Gates registering the mission logic, which is what resets every
        /// controller between battles â€” so this must stay a superset of the other two, or a
        /// controller's statics would carry the previous battle's clock into the next one.
        /// </summary>
        public static bool AnyFeatureEnabled
        {
            get { return AnyAgentPassFeature || AnyTacticBeatFeature || EnableMeleeSkillScaling; }
        }

        /// <summary>
        /// Features driven from the per-agent pass in the mission logic. Feature 2 is absent on
        /// purpose: it lives entirely in the stat postfix and needs no pass.
        /// </summary>
        public static bool AnyAgentPassFeature
        {
            get
            {
                return EnableTargetPrioritization   // 3
                    || EnableSpacingControl         // 4
                    || EnableCombatFatigue          // 5
                    || EnableWeaponChoice           // 8
                    || EnableCombatHesitation       // 9
                    || EnableOpponentReading        // 10
                    || EnableAntiCavalrySpear       // 13
                    || EnableEngagementPairing      // 14
                    || EnableCrowdRelief            // 16
                    || EnableComposure;             // 25
            }
        }

        /// <summary>
        /// Features driven from the tactic postfix, i.e. the commander's own beat. Feature 15
        /// is absent because it is a helper called by 1 and 12; on its own it does nothing.
        /// </summary>
        public static bool AnyTacticBeatFeature
        {
            get
            {
                return EnableFormationIntelligence  // 1
                    || EnableSpacingControl         // 4 â€” its formation half runs on this beat
                    || EnablePositioning            // 6
                    || EnableFireDiscipline         // 7
                    || EnableBraceAgainstCavalry    // 19
                    || EnableWeaponAwareArrangement // 20
                    || EnableDirectedCharge         // 21
                    || EnableSkirmishHold           // 24
                    || EnableMoraleShock            // 11
                    || EnableFormationMindset       // 26
                    || EnableCavalryCycle;          // 12
            }
        }

        // ------------------------------------------------------- performance budgets
        /// <summary>Seconds between agent-level passes (targeting + spacing).</summary>
        public static float AgentPassInterval = 0.10f;

        /// <summary>Max agents examined per agent-level pass, across the whole mission.</summary>
        public static int AgentsPerPass = 64;

        /// <summary>Seconds between formation-level passes (arrangement + pincer).</summary>
        public static float FormationPassInterval = 0.75f;

        /// <summary>
        /// Max calls to Agent.UpdateAgentProperties() per pass. That call re-runs the whole
        /// stat model for one agent, so it is the single most expensive thing we do.
        /// </summary>
        public static int StatRefreshesPerPass = 12;

        /// <summary>Radius (metres) used when scanning for better targets.</summary>
        public static float TargetScanRadius = 35f;

        /// <summary>
        /// Let archers aim at the horse itself instead of its rider. OFF by default: the
        /// engine's aim solver is not documented to accept a mount as a target agent, so this
        /// is experimental. With it off, mounted riders simply get a large priority bonus,
        /// which is the reliable way to make archers shoot at charging cavalry.
        /// </summary>
        public static bool AllowHorseTargets = false;

        // -------------------------------------------------- feature 1: formation reactions
        /// <summary>Fraction of a formation under missile fire before it locks shields.</summary>
        public static float ShieldWallUnderFireRatio = 0.12f;

        /// <summary>Minimum fraction of the formation that actually carries a shield.</summary>
        public static float ShieldWallMinShieldRatio = 0.45f;

        /// <summary>Distance (m) at which an approaching cavalry formation counts as a charge.</summary>
        public static float CavalryThreatDistance = 70f;

        /// <summary>Enemy cavalry ratio that triggers an anti-cavalry arrangement.</summary>
        public static float CavalryThreatRatio = 0.30f;

        /// <summary>Below this distance to the nearest enemy, the formation is "in melee" and we stop re-arranging it.</summary>
        public static float MeleeContactDistance = 9f;

        /// <summary>Enable cavalry pincer / flank routing.</summary>
        public static bool EnablePincer = true;

        /// <summary>How far to the side of the target formation the flanking waypoint sits (m).</summary>
        public static float PincerLateralOffset = 28f;

        /// <summary>How far behind the target formation the flanking waypoint sits (m).</summary>
        public static float PincerRearOffset = 18f;

        /// <summary>Distance (m) from the waypoint at which the flankers convert to a charge.</summary>
        public static float PincerCommitDistance = 16f;

        // ----------------------------------------------- feature 2: melee skill by tier
        /// <summary>Troop level treated as "tier 0" (recruit). Below this everyone is a recruit.</summary>
        public static int RecruitLevel = 6;

        /// <summary>Troop level treated as "max tier" (elite). At/above this, skill factor = 1.</summary>
        public static int EliteLevel = 31;

        /// <summary>Skill factor floor for the very worst troops (0..1).</summary>
        public static float MinSkillFactor = 0.10f;

        /// <summary>Global multiplier on the whole melee-skill curve. 1 = as designed, 0 = vanilla.</summary>
        public static float MeleeSkillStrength = 1.0f;

        // ------------------------------------------------------- feature 4: spacing
        /// <summary>Reference weapon reach (cm) that maps to a spacing factor of 1.0.</summary>
        /// <summary>
        /// Reference weapon reach in METRES that maps to a spacing factor of 1.0. 1.10 m is an
        /// arming sword. Metres, not centimetres: the engine's GetRealWeaponLength() returns
        /// metres, and this was 110 for a long time â€” which silently clamped every weapon in
        /// the game to the minimum spacing.
        /// </summary>
        public static float ReferenceWeaponReach = 1.10f;

        public static float MinSpacingFactor = 0.70f;
        public static float MaxSpacingFactor = 2.30f;

        /// <summary>Allies inside this radius (m) count towards "blobbing".</summary>
        public static float BlobRadius = 1.7f;

        /// <summary>More allies than this inside BlobRadius = blobbed.</summary>
        public static int BlobAllyThreshold = 4;

        /// <summary>Enemies outnumbered by at least this many allies nearby get surrounded.</summary>
        public static int SurroundAdvantage = 3;

        // ------------------------------------------------- feature 5: combat fatigue
        /// <summary>Stamina cost of one melee swing that connects with anything.</summary>
        public static float SwingStaminaCost = 3.0f;

        /// <summary>Stamina cost of stopping a blow with a shield.</summary>
        public static float ShieldBlockStaminaCost = 1.5f;

        /// <summary>Stamina cost of parrying a blow with a weapon (includes chamber blocks).</summary>
        public static float ParryStaminaCost = 2.5f;

        /// <summary>Stamina lost per point of damage actually taken.</summary>
        public static float HitStaminaCostPerDamage = 0.10f;

        /// <summary>Stamina regained per second while resting.</summary>
        public static float StaminaRegenPerSecond = 3.5f;

        /// <summary>Seconds after the last drain before regeneration starts.</summary>
        public static float StaminaRegenDelay = 2.5f;

        /// <summary>Stamina level below which the skill penalty ramps in (0..100).</summary>
        public static float FatigueThreshold = 60f;

        /// <summary>Skill multiplier at zero stamina (0..1). 0.35 = elite fights like a low-tier.</summary>
        public static float FatigueSkillFloor = 0.35f;

        /// <summary>Stamina points of change before an agent's stats are re-run (the costly call).</summary>
        public static float FatigueRefreshDelta = 8f;

        // ----------------------------------------------- feature 6: positioning & terrain
        /// <summary>Radius (m) archers scan for better ground.</summary>
        public static float HighGroundSearchRadius = 55f;

        /// <summary>Minimum height gain (m) before relocating is worth it.</summary>
        public static float MinHeightAdvantage = 3f;

        /// <summary>Archers never take a hill farther than this (m) from their own infantry.</summary>
        public static float MaxDetachDistance = 90f;

        /// <summary>Enemy melee closer than this (m) sends foot archers behind the infantry.</summary>
        public static float ArcherThreatDistance = 45f;

        /// <summary>How far behind the infantry line the sheltering archers stand (m).</summary>
        public static float ShelterDepth = 22f;

        /// <summary>Seconds a formation commits to an ordered position before reconsidering.</summary>
        public static float PositionCommitSeconds = 8f;

        // --- 6c: archers stand loose and wide -------------------------------------------
        /// <summary>
        /// Sub-switch: put AI foot archers in a loose, wide arrangement instead of the packed
        /// block the native commander gives them. Separating the FORMATIONS from each other was
        /// only half of "the archers bunch up" â€” this is the other half, the men inside one
        /// formation. Taken from Realistic Battle Mod, which does exactly this and nothing more
        /// elaborate: ArrangementOrderLoose + FormOrderWide.
        /// </summary>
        public static bool EnableArcherSpread = true;

        // --- 6d: archers step forward when they cannot shoot ----------------------------
        /// <summary>
        /// Sub-switch: when a formation of archers has gone quiet for too long, walk it a short
        /// way forward and keep doing so until it starts loosing again.
        ///
        /// The trick is that it never asks WHY they cannot shoot â€” a hill, their own front rank,
        /// a bad angle. It only notices that they are not shooting. RBM does the same, and it is
        /// the reason their archers never stand around uselessly.
        /// </summary>
        public static bool EnableArcherUnblock = true;

        /// <summary>Seconds since a man last loosed before he counts as silent.</summary>
        public static float ArcherIdleFireSeconds = 12f;

        /// <summary>Fraction (0..1) of the formation that must be silent before it is judged blocked.</summary>
        public static float ArcherSilentRatio = 0.65f;

        /// <summary>How far (m) a blocked formation steps towards the enemy each time.</summary>
        public static float ArcherNudgeDistance = 10f;

        /// <summary>Seconds between nudges, so a blocked formation creeps rather than sprints.</summary>
        public static float ArcherNudgeCommitSeconds = 5f;

        /// <summary>Radius (m) the main infantry line scans when anchoring defensively.</summary>
        public static float DefendHighGroundRadius = 40f;

        /// <summary>The infantry anchor only runs while the nearest enemy melee is beyond this (m).</summary>
        public static float DefendMinEnemyDistance = 80f;

        // ------------------------------------------------- feature 7: fire discipline
        /// <summary>Sub-switch: hold fire beyond effective range.</summary>
        public static bool EnableRangeDiscipline = true;

        /// <summary>Fraction of real missile range at which a holding formation opens fire.</summary>
        public static float EffectiveRangeFraction = 0.70f;

        /// <summary>Fraction of real missile range beyond which a firing formation stops. Must exceed EffectiveRangeFraction (that gap is the hysteresis).</summary>
        public static float HoldFireRangeFraction = 0.85f;

        /// <summary>
        /// Let feature 7 run in sieges as well as field battles.
        ///
        /// The controller used to bail out of every siege, which meant the mod's fire discipline
        /// was absent from exactly the fight where it matters most: archers on a wall shooting
        /// into their own men at a breach, emptying quivers at a formation still crossing the
        /// field, or spreading four formations' fire across four targets instead of breaking
        /// one. Nothing in the logic assumes open ground â€” it works in ranges and formation
        /// positions, and a siege has both.
        ///
        /// NOT YET OBSERVED IN A SIEGE. Everything else in this mod earned its place by moving a
        /// counter in a real battle; this has not had that test.
        /// </summary>
        public static bool EnableSiegeFireDiscipline = true;

        /// <summary>Sub-switch: concentrate the whole team's missile weight on one formation.</summary>
        public static bool EnableFocusFire = true;

        /// <summary>Score bonus applied to agents belonging to the team's focus formation.</summary>
        public static float FocusFireBonus = 45f;

        /// <summary>
        /// How much a shield held towards the archer discourages picking that man as a target.
        ///
        /// This was a hardcoded 70, which made it a veto rather than a preference: a shielded
        /// man at 15 m scored below a rider at 100 m, so archers reached past the enemy in front
        /// of them for someone they often could not hit, and then stood there. Real archers did
        /// not audition for the cleanest shot â€” they loosed volleys and kept loosing. Kept as a
        /// mild nudge, not a refusal.
        /// </summary>
        public static float ShieldedTargetPenalty = 15f;

        /// <summary>A new focus must beat the current one by this much before the team switches.</summary>
        public static float FocusSwitchHysteresis = 35f;

        /// <summary>Sub-switch: hold fire when friendly infantry stands in the lane.</summary>
        public static bool EnableFriendlyLaneCheck = true;

        /// <summary>Half-width (m) of the firing corridor, on top of the ally formation's own width.</summary>
        public static float FriendlyLaneHalfWidth = 6f;

        /// <summary>
        /// Allies further ahead than this (m) are shot OVER rather than blocking the shot: a
        /// volley arcs, so only the men on the flat part of the trajectory are in danger.
        /// Must stay comfortably below <see cref="ShelterDepth"/> (22 m), or archers that took
        /// shelter behind their own infantry would hold fire for the rest of the battle.
        /// </summary>
        public static float FriendlyLaneFlatRange = 14f;

        /// <summary>Height advantage (m) that lets archers shoot over their own line instead of holding.</summary>
        public static float ShootOverHeightMargin = 2.5f;

        // ------------------------------------------------- feature 8: weapon choice
        /// <summary>Fraction of its own length inside which a polearm is useless. 0.55 = a 2.5 m spear gives up at ~1.4 m.</summary>
        public static float PolearmMinUsefulFraction = 0.55f;

        /// <summary>Polearm preference multiplier once the enemy is inside the point. Low = drop the shaft.</summary>
        public static float CrowdedPolearmFavor = 0.25f;

        /// <summary>Sidearm preference multiplier in that same crush.</summary>
        public static float CrowdedSidearmFavor = 2.20f;

        /// <summary>Polearm preference multiplier while standing in a braced line with distance to spare.</summary>
        public static float BracedPolearmFavor = 1.60f;

        /// <summary>Distance (m) below which a two-hander in a close line has no room to swing.</summary>
        public static float TwoHandedCrushDistance = 2.2f;

        /// <summary>Radius (m) of the fallback search for the enemy that decides weapon choice.</summary>
        public static float WeaponChoiceScanRadius = 12f;

        /// <summary>
        /// Radius (m) a spearman watches for mounted enemies, independently of who he is
        /// currently fighting. Wider than the normal scan because a horse crosses that ground
        /// in about a second and the decision has to be made before it arrives.
        /// </summary>
        public static float AntiCavalryWatchRadius = 20f;

        /// <summary>
        /// Force the wield through Agent.TryToWieldWeaponInSlot instead of only biasing the
        /// engine's preference. Guarantees the switch happens; can look abrupt. OFF by default.
        /// </summary>
        public static bool AssertiveWeaponSwitch = false;

        /// <summary>Seconds before the same agent may be forced to switch weapons again.</summary>
        public static float WeaponSwitchCooldown = 6f;

        // ---------------------------------------- feature 9: fear and the killing gap
        /// <summary>Inside this distance (m) the man is committed and fear no longer applies.</summary>
        public static float CommittedContactDistance = 2.6f;

        /// <summary>
        /// Added to a man's own weapon reach when deciding whether he is committed. Keeps a
        /// spearman standing at the length of his spear from being treated as still hesitating
        /// at the edge, which a fixed CommittedContactDistance did.
        /// </summary>
        public static float CommittedReachMargin = 0.6f;

        /// <summary>Movement-delay multiplier for a man at his most afraid. Higher = hangs back harder.</summary>
        public static float MaxHesitationFactor = 3.20f;

        /// <summary>Attack-chance multiplier for a man at his most afraid. Lower = hovers instead of swinging.</summary>
        public static float MinAggressionFactor = 0.35f;

        /// <summary>Baseline share of a line committed and surging at any moment (steady troops exceed it).</summary>
        public static float SurgeShare = 0.30f;

        // ------------------------------------------ feature 10: reading the opponent
        /// <summary>Guard multiplier against a polearm: cover up, do not trade.</summary>
        public static float VersusSpearGuard = 1.35f;

        /// <summary>Counter-readiness multiplier against a polearm: go in behind the thrust.</summary>
        public static float VersusSpearCounter = 1.50f;

        /// <summary>Attack-chance multiplier against a shield that is facing you. Low = stop feeding it.</summary>
        public static float VersusShieldAggression = 0.55f;

        /// <summary>
        /// How hard a man works round the edge of a shield that is facing him. This is the other
        /// half of <see cref="VersusShieldAggression"/>: without it, "stop swinging into the
        /// shield" is just standing there doing nothing. Applied through the INTENT group so
        /// features 4 and 14 cannot suppress it along with the anti-blob circling.
        /// </summary>
        public static float VersusShieldSideStep = 1.70f;

        /// <summary>Attack-chance multiplier against an unshielded two-hander: punish the gaps.</summary>
        public static float VersusTwoHanderAggression = 1.25f;

        /// <summary>Counter-readiness multiplier against an unshielded two-hander.</summary>
        public static float VersusTwoHanderCounter = 1.40f;

        // ------------------------------------ feature 11: morale and line breaking
        /// <summary>Morale lost by a man standing right where a comrade fell (scaled down with distance).</summary>
        public static float CasualtyMoraleHit = 3.5f;

        /// <summary>Radius (m) within which a death is felt at all.</summary>
        public static float CasualtyShockRadius = 9f;

        /// <summary>Morale lost by the WHOLE formation when its captain falls.</summary>
        public static float CaptainLossMoraleHit = 14f;

        /// <summary>Sub-switch: being taken in flank or rear drains morale.</summary>
        public static bool EnableFlankShock = true;

        /// <summary>Morale drained per second while an enemy formation sits off the flank or rear.</summary>
        public static float FlankMoraleDrain = 4f;

        /// <summary>Radius (m) within which an enemy formation counts as a flanking threat.</summary>
        public static float FlankShockRadius = 45f;

        /// <summary>Cosine below which a bearing counts as flank/rear. 0.35 ~ outside a 70-degree frontal cone.</summary>
        public static float FlankCosineThreshold = 0.35f;

        /// <summary>Sub-switch: a living captain nearby steadies his men.</summary>
        public static bool EnableCaptainSteadying = true;

        /// <summary>Morale restored per second to a man near his own captain.</summary>
        public static float CaptainSteadyRate = 3f;

        /// <summary>Radius (m) of the captain's steadying presence.</summary>
        public static float CaptainSteadyRadius = 15f;

        // ------------------------------------------- feature 12: cavalry charge cycle
        /// <summary>Below this average speed (m/s) while in contact, the charge has spent itself.</summary>
        public static float SpentChargeSpeed = 2.2f;

        /// <summary>
        /// Fraction (0..1) of a squadron's riders that must be trading blows before the charge
        /// counts as bogged down. Replaces the old CavalryContactDistance ring, which measured
        /// centre-to-centre distance between two formations and therefore almost never tripped:
        /// blocks locked in a melee still have their centres far apart. Low = pulls back at the
        /// first resistance, high = only when truly stuck.
        /// </summary>
        public static float CavalryMeleeRatio = 0.25f;

        /// <summary>
        /// How many seconds back to look at Agent.LastMeleeAttackTime / LastMeleeHitTime when
        /// deciding whether a rider is currently in a fight. Too short and a man between swings
        /// reads as free; too long and a squadron that already broke clean still reads as stuck.
        /// </summary>
        public static float MeleeRecencySeconds = 6f;

        /// <summary>Seconds after a charge starts before it may be judged spent.</summary>
        public static float ChargeGracePeriod = 6f;

        /// <summary>How far back (m) the squadron rides to re-form.</summary>
        public static float WithdrawDistance = 70f;

        /// <summary>Distance (m) from the rally point that counts as having arrived.</summary>
        public static float RallyArrivalTolerance = 18f;

        /// <summary>Seconds spent re-forming before charging again.</summary>
        public static float RallySeconds = 4f;

        /// <summary>Give up on reaching the rally point after this many seconds and re-form anyway.</summary>
        public static float MaxWithdrawSeconds = 20f;

        // ------------------------------------------- feature 17: tiredness in the body
        /// <summary>Sub-switch of feature 5: fatigue also slows the swing, the step and the reload.</summary>
        public static bool EnablePhysicalFatigue = true;

        /// <summary>Master dial, 0..1. How much of the physical fatigue effect is applied at all.</summary>
        public static float PhysicalFatigueStrength = 0.7f;

        /// <summary>
        /// Fraction of swing speed that survives at zero stamina. HELD HIGH DELIBERATELY: slow
        /// swings were reported as the single worst-feeling thing this mod ever did, so this is
        /// the number to raise towards 1.0 first if combat starts feeling sluggish again.
        /// </summary>
        public static float FatigueSwingFloor = 0.85f;

        /// <summary>Fraction of weapon handling and reload speed that survives at zero stamina.</summary>
        public static float FatigueHandlingFloor = 0.75f;

        /// <summary>Fraction of movement speed that survives at zero stamina. Punished least.</summary>
        public static float FatigueMoveFloor = 0.90f;

        // ------------------------------------------- AIAttackOnDecideChance
        /// <summary>
        /// Whether to write AIAttackOnDecideChance at all â€” the engine field deciding whether a
        /// man acts on a given beat rather than what he does once he has decided.
        ///
        /// OFF BY DEFAULT AFTER A FAILED EXPERIMENT. Realistic Battle Mod runs 0.10-0.15 here and
        /// its combat is praised for being patient; this mod tried a supposedly safer 0.15-0.35
        /// and combat still collapsed into two ranks waiting for each other. The reason is that
        /// RBM has no hesitation feature and this mod does (feature 9), so the two stack. To
        /// revisit this, weaken feature 9 FIRST, then raise these numbers gradually.
        /// </summary>
        public static bool EnableAttackOnDecide = false;

        /// <summary>Attack-on-decide chance for an unskilled man. Higher = more willing to act.</summary>
        public static float AttackOnDecideMin = 0.35f;

        /// <summary>Attack-on-decide chance for a fully skilled man.</summary>
        public static float AttackOnDecideMax = 0.70f;

        // ------------------------------------------- feature 18: ranged skill
        /// <summary>Master switch: archer accuracy and rate of fire scale with the man's skill.</summary>
        public static bool EnableRangedSkill = true;

        /// <summary>How far towards the mod's curve to pull the engine's ranged values, 0..1.</summary>
        public static float RangedSkillStrength = 0.8f;

        // ------------------------------------------- combat difficulty
        /// <summary>
        /// Multiplier applied to every skill-derived knob, taken from the player's own combat
        /// difficulty setting. Without it the mod ignored a slider the player deliberately moved.
        ///
        /// READ BY REFLECTION, ON PURPOSE. CampaignOptions lives in TaleWorlds.CampaignSystem,
        /// which this project deliberately does not reference: TWA is a mission-level mod and
        /// must keep working in custom battles, the training field and multiplayer, where no
        /// campaign exists at all. Taking a hard reference for one enum would couple the whole
        /// mod to the campaign assembly for no gain.
        ///
        /// Resolved ONCE and cached. Reflection per agent per stat refresh would be exactly the
        /// kind of hidden per-frame cost the diagnostic tool was built to hunt down.
        /// </summary>
        public static float DifficultyFactor()
        {
            if (!EnableDifficultyScaling) return 1f;
            if (!_difficultyResolved) ResolveDifficulty();
            return _difficultyFactor;
        }

        private static bool _difficultyResolved;
        private static float _difficultyFactor = 1f;

        /// <summary>Call when a mission starts, so a difficulty changed between battles is picked up.</summary>
        public static void InvalidateDifficulty()
        {
            _difficultyResolved = false;
            _difficultyFactor = 1f;
        }

        private static void ResolveDifficulty()
        {
            _difficultyResolved = true;
            _difficultyFactor = 1f; // no campaign, or anything unexpected: full difficulty

            try
            {
                Type options = Type.GetType(
                    "TaleWorlds.CampaignSystem.CampaignOptions, TaleWorlds.CampaignSystem", false);
                if (options == null) return;

                PropertyInfo prop = options.GetProperty("CombatAIDifficulty",
                    BindingFlags.Public | BindingFlags.Static);
                if (prop == null) return;

                object value = prop.GetValue(null, null);
                if (value == null) return;

                // Compared by name rather than by casting to the enum type, which would need the
                // reference this method exists to avoid.
                string name = value.ToString();
                if (name == "Easy")   { _difficultyFactor = EasySkillFactor;   return; }
                if (name == "Normal") { _difficultyFactor = NormalSkillFactor; return; }
                // Hard / Realistic: the mod's own curve, untouched.
            }
            catch
            {
                // A missing campaign is the normal case in a custom battle, not a fault.
            }
        }

        /// <summary>
        /// Master switch for reading the player's combat difficulty at all.
        ///
        /// OFF BY DEFAULT, and that is a deliberate safety choice rather than an oversight. This
        /// multiplier scales the skill input shared by features 2, 9, 10, 17 and 18 at once, so
        /// switching it on quietly retunes combat that has already been tested and accepted â€” on
        /// Normal every soldier on the field would suddenly fight at 85% of the skill he had
        /// yesterday, with no other change to explain it. Turn it on knowingly, and re-test.
        /// </summary>
        public static bool EnableDifficultyScaling = false;

        /// <summary>Skill multiplier on Easy combat difficulty.</summary>
        public static float EasySkillFactor = 0.70f;

        /// <summary>Skill multiplier on Normal combat difficulty.</summary>
        public static float NormalSkillFactor = 0.85f;

        // ------------------------------------------- feature 25: composure
        /// <summary>
        /// Master switch for posture â€” balance and composure inside a single exchange, as
        /// distinct from feature 5's stamina, which is endurance across a battle.
        /// </summary>
        public static bool EnableComposure = true;

        /// <summary>Posture every man has before skill and armour are counted.</summary>
        public static float PostureBase = 30f;

        /// <summary>Posture added at full melee competence. Deliberately the largest term.</summary>
        public static float PostureFromSkill = 80f;

        /// <summary>Posture added per unit of armour weight. Mass is what keeps a man upright.</summary>
        public static float PostureFromArmour = 1f;

        /// <summary>
        /// Posture recovered per second while somebody is on him.
        ///
        /// Not zero: a man does catch some of his balance between blows. Much lower than the
        /// resting rate, because the whole point of the feature is that stepping back pays.
        /// </summary>
        public static float PostureRegenEngaged = 2f;

        /// <summary>Posture recovered per second with nobody on him. He is getting his breath back.</summary>
        public static float PostureRegenResting = 9f;

        /// <summary>Posture spent swinging.</summary>
        public static float PostureSwingCost = 4f;

        /// <summary>Posture spent taking a blow on the shield.</summary>
        public static float PostureShieldBlockCost = 9f;

        /// <summary>
        /// Posture spent turning a blow with the weapon. Cheaper than a shield block on purpose:
        /// a parry is the skilled answer and should be rewarded, which is also how RBM models it.
        /// </summary>
        public static float PostureParryCost = 6f;

        /// <summary>Posture spent per point of damage actually taken.</summary>
        public static float PostureHitCostPerDamage = 0.30f;

        /// <summary>
        /// Below this fraction of his own maximum, a man is visibly off balance: he presses less
        /// and gives ground more. This is the threshold feature 9 reads.
        /// </summary>
        public static float ComposureThreshold = 0.5f;

        /// <summary>
        /// How much of his aggression survives at zero posture. Never zero: a man off balance is
        /// cautious, not paralysed, and this mod has twice made combat too passive already.
        /// </summary>
        public static float ComposureAggressionFloor = 0.55f;

        /// <summary>How much extra guard a man off balance puts up.</summary>
        public static float ComposureGuardCeiling = 1.30f;

        /// <summary>
        /// Score bonus feature 3 gives an opponent whose posture is broken.
        ///
        /// This is the mod's own addition and RBM has no equivalent: pressing the man who is off
        /// balance is how real fights end, and without it the melee picks targets as though every
        /// enemy were equally ready.
        /// </summary>
        public static float BrokenPostureTargetBonus = 40f;

        // ------------------------------------------- feature 24: throw first, then close
        /// <summary>
        /// Skirmishers hold at throwing distance and empty their javelins before closing.
        ///
        /// They did not charge with a bundle of javelins on their back: they closed to throwing
        /// distance, threw everything they carried, and only then went in. The game runs them
        /// straight into contact, where a javelin is dead weight.
        /// </summary>
        public static bool EnableSkirmishHold = true;

        // ------------------------------------------------------------------ feature 26
        /// <summary>
        /// FEATURE 26 — the formation decides for itself, and votes in the engine's own arbiter.
        ///
        /// The architectural change: instead of seizing a formation's MovementOrder after the
        /// engine has decided, the mod scales the weights FindBestBehavior is choosing between.
        /// See FormationMindset for why that ends a whole class of defect rather than adding a
        /// behaviour.
        /// </summary>
        public static bool EnableFormationMindset = true;

        /// <summary>
        /// Seconds a formation sticks with a decision before re-examining it.
        ///
        /// HYSTERESIS, NOT AN OPTIMISATION. A formation that re-decides every beat oscillates
        /// between charging and falling back, and an oscillating formation walks in place. That
        /// is the same failure feature 16 produced by re-aiming men every 2.5 s. Do not lower
        /// this to make the AI "more responsive"; responsive is what it is called on the way to
        /// twitchy.
        /// </summary>
        public static float MindsetCommitSeconds = 12f;

        /// <summary>Local power ratio below which a formation is losing where it stands.</summary>
        public static float MindsetBrokenOdds = 0.55f;

        /// <summary>Fraction of the formation already lost before falling back is considered.</summary>
        public static float MindsetSpentFraction = 0.35f;

        /// <summary>Local power ratio below which a formation looks for friends instead of a fight.</summary>
        public static float MindsetWeakOdds = 0.8f;

        /// <summary>Local power ratio above which going round the end becomes worth it.</summary>
        public static float MindsetStrongOdds = 1.35f;

        /// <summary>
        /// Multiplier applied to behaviours that match the decision. Deliberately moderate: it
        /// moves the odds inside FindBestBehavior, it does not decide the vote by itself.
        /// </summary>
        public static float MindsetFavour = 1.6f;

        /// <summary>
        /// Multiplier applied to behaviours that contradict the decision. Kept well above zero —
        /// crushing the engine's options is how AttackOnDecide produced two armies staring at each
        /// other across the field.
        /// </summary>
        public static float MindsetDiscourage = 0.6f;

        /// <summary>Fraction (0..1) of the men who must still be carrying something to throw.</summary>
        public static float SkirmishThrowerRatio = 0.4f;

        /// <summary>
        /// Fraction of the formation's OWN missile range within which holding is worth anything.
        ///
        /// Must stay at or below feature 7's <see cref="EffectiveRangeFraction"/>, or the two
        /// combine into a dead feature: this one halts the skirmishers, and feature 7 then
        /// forbids them to throw from where they were halted. A flat distance was tried first and
        /// produced exactly that.
        /// </summary>
        public static float SkirmishRangeFraction = 0.85f;

        /// <summary>Closer than this (m), stopping only invites the charge â€” let them close.</summary>
        public static float SkirmishMinDistance = 12f;

        /// <summary>How long a hold lasts before the formation is handed back to its own tactic.</summary>
        public static float SkirmishHoldSeconds = 8f;

        // ------------------------------------------- feature 23: not with its back to the wall
        /// <summary>
        /// The defensive tactic refuses ground too close to the edge of the battlefield.
        ///
        /// It scores ground on slope, width and cover and is entirely blind to the boundary, so
        /// it will anchor a line a few metres from the edge â€” where the formation has nowhere to
        /// fall back to, no room to re-form after a charge goes through it, and a wing pinned
        /// against an invisible wall. Fighting with your back to an obstacle is a real tactic,
        /// but only when the obstacle protects you; the map boundary protects nobody.
        /// </summary>
        public static bool EnableBoundaryAwarePositions = true;

        /// <summary>
        /// Clear ground (m) a tactical position must have behind it, before the formation's own
        /// half-width is added on top.
        /// </summary>
        public static float BoundaryClearance = 60f;

        /// <summary>
        /// Seconds during which the same tactical position, once turned down, is accepted if the
        /// engine offers it again.
        ///
        /// This is a safety valve rather than a tuning knob. The defensive tactic re-runs its
        /// whole position search â€” two LINQ queries with a ToList over every position and region
        /// on the map â€” whenever its current choice is judged ineligible, and it leaves the choice
        /// unchanged if nothing qualifies. On a map where everything is near the edge, rejecting
        /// would put the engine in that search loop on every tick for the rest of the battle.
        /// Turning a position down once, and accepting it if the engine insists, ends the loop
        /// after two searches.
        /// </summary>
        public static float BoundaryRetryWindow = 20f;

        // ------------------------------------------- feature 22: the shield goes where the danger is
        /// <summary>
        /// In a shield wall, the front rank covers forward, the men on the open ends of the line
        /// cover that flank, and â€” see below â€” the interior ranks lift their shields when arrows
        /// are falling.
        ///
        /// The engine hands every man in a wall the same posture, which is why a Bannerlord
        /// shield wall never looks like one. Only acts inside an actual shield wall; outside one
        /// the engine's own choice is usually right.
        /// </summary>
        public static bool EnableShieldStance = true;

        /// <summary>
        /// Interior ranks under fire raise shields overhead. This is the testudo, and it is the
        /// most recognisable thing a disciplined formation ever did. Separate switch because it
        /// is the one part that could look wrong if the engine's animations disagree.
        /// </summary>
        public static bool EnableOverheadShields = true;

        /// <summary>How heavily a formation must be under fire before the interior ranks cover up.</summary>
        public static float OverheadShieldFireRatio = 0.15f;

        /// <summary>
        /// How many files in from either end of the line still count as "could be the flank".
        ///
        /// This bounds a cost, not a behaviour. The engine's neighbour lookup walks column by
        /// column and is called per unit; asking it for every man in a wall is unbounded work.
        /// A margin of a couple of files covers the gaps that casualties open up. Raise it if
        /// heavily-thinned formations stop covering their flank; lower it to spend less.
        /// </summary>
        public static int ShieldEdgeFiles = 2;

        // ------------------------------------------- feature 21: the line is aimed
        /// <summary>
        /// Infantry charges an enemy formation chosen on merit rather than whichever happens to
        /// be nearest.
        ///
        /// Only this mod's cavalry ever chose a target, which left horsemen picking off archers
        /// with care while the infantry line walked into whatever block was in front of it.
        /// Commanders aimed their line: at the weaker wing, at a formation already engaged, at
        /// one whose flank was open.
        /// </summary>
        public static bool EnableDirectedCharge = true;

        /// <summary>
        /// Formations smaller than this keep following the native tactic. A handful of men sent
        /// across the field on their own errand is a gift to the enemy.
        /// </summary>
        public static int DirectedChargeMinUnits = 15;

        // ------------------------------------------- feature 20: arrangement follows the weapon
        /// <summary>
        /// A formation mostly carrying weapons that need a full arc to swing is put in open
        /// order instead of packed shoulder to shoulder.
        ///
        /// The native commander arranges every infantry formation alike, and this mod only ever
        /// loosened one in response to being SHOT AT. A block of two-handed axes and great
        /// polearms in close order is the worst formation in the game: the men foul each other
        /// on every stroke. Troops whose weapons needed room fought in open order, and were
        /// never asked to lock shields they did not have.
        /// </summary>
        public static bool EnableWeaponAwareArrangement = true;

        /// <summary>
        /// Fraction (0..1) of the armed men who must be holding a two-handed weapon before the
        /// formation counts as a shock formation. Counts what is IN HAND, so a formation that
        /// swaps to spears against cavalry (feature 8) stops qualifying and tightens up again.
        /// </summary>
        public static float ShockWeaponRatio = 0.5f;

        // ------------------------------------------- feature 19: stand and receive it
        /// <summary>
        /// Threatened infantry stops walking to receive a cavalry charge, instead of forming
        /// square and continuing to advance into it.
        /// </summary>
        public static bool EnableBraceAgainstCavalry = true;

        /// <summary>
        /// Do not order the halt once the horses are closer than this (m). Freezing men a second
        /// before impact helps nobody; the native charge behaviour handles that better.
        /// </summary>
        public static float BraceMinDistance = 25f;

        /// <summary>Do not bother halting for cavalry further away than this (m).</summary>
        public static float BraceMaxDistance = 90f;

        /// <summary>
        /// How long a halt lasts before the formation is handed back to its own tactic. Long
        /// enough to receive the charge, short enough that a formation is not frozen for the
        /// battle if the horses veer off.
        /// </summary>
        public static float BraceSeconds = 12f;

        // ------------------------------------------- feature 16: elbow room
        /// <summary>
        /// Master switch: men packed shoulder to shoulder in a melee shoulder their own
        /// neighbours aside to make room to swing.
        /// </summary>
        public static bool EnableCrowdRelief    = false;   // apagada 01-08-2026: fallo en batalla, ver el .cs

        /// <summary>Radius (m) searched for crowding allies. Small on purpose â€” this is about the men touching you.</summary>
        public static float CrowdReliefRadius = 4f;

        /// <summary>How many allies within that radius (counting the man himself) before he is crowded.</summary>
        public static int CrowdReliefMinNeighbours = 5;

        /// <summary>
        /// How far (m) he shoulders away from his neighbours. ChaosBattle, where this idea comes
        /// from, uses 6.5 m and includes ENEMIES in the average â€” which does not make room, it
        /// makes the man retreat. An elbow is 1.8 m.
        /// </summary>
        public static float CrowdReliefPush = 1.8f;

        /// <summary>Seconds before the same man may be nudged again. Too short and the line stutters.</summary>
        public static float CrowdReliefIntervalSeconds = 2.5f;

        // ------------------------------------------- feature 13: the spear vs the horse
        /// <summary>Polearm preference against a mounted enemy. High = the spear stays out, always.</summary>
        public static float AntiCavalryPolearmFavor = 2.50f;

        /// <summary>Sidearm preference against a mounted enemy. Low = do not draw the sword at a horse.</summary>
        public static float AntiCavalrySidearmFavor = 0.30f;

        /// <summary>Movement-delay factor for a braced spearman. High = planted, which is what bracing needs.</summary>
        public static float BraceStandFirmFactor = 4.0f;

        /// <summary>Attack-chance multiplier while set against a charge: hold the point, do not chase.</summary>
        public static float BraceAggressionFactor = 0.45f;

        /// <summary>Guard multiplier while set against a charge.</summary>
        public static float BraceGuardFactor = 1.25f;

        // -------------------------------------------- feature 14: engagement pairing
        /// <summary>How many men may be on one enemy. 2 gives the occasional 2-on-1 without letting a knot form.</summary>
        public static int MaxClaimantsPerEnemy = 2;

        /// <summary>Radius (m) a man searches for someone to fight.</summary>
        public static float EngagementRadius = 6f;

        /// <summary>An enemy this close (m) means the man is in a fight and this feature applies.</summary>
        public static float EngagementContactDistance = 4f;

        /// <summary>Once this far (m) from his opponent, the duel is over and he re-chooses.</summary>
        public static float DuelBreakDistance = 9f;

        /// <summary>Weight on distance when choosing. Higher = strongly prefers the nearest.</summary>
        public static float EngagementDistanceWeight = 10f;

        /// <summary>Weight on being in front. Higher = refuses to cross the field for a target.</summary>
        public static float EngagementFrontalWeight = 45f;

        /// <summary>Score bonus for an enemy nobody is fighting yet. Spreads the melee into pairs.</summary>
        public static float UnclaimedBonus = 25f;

        /// <summary>
        /// When no free opponent is in reach, pin the man to his formation slot instead of
        /// letting him shoulder into a full fight. This is the behaviour that stops the ball.
        /// </summary>
        public static bool HoldLineWhenUnmatched = true;

        // ----------------------------------------- feature 15: cavalry routing
        /// <summary>Half-width margin (m) added to a friendly formation before it counts as blocking the lane.</summary>
        public static float CavalryLaneClearance = 8f;

        /// <summary>Extra distance (m) the detour is pushed past the obstacle's edge.</summary>
        public static float CavalryDetourMargin = 12f;

        /// <summary>Sub-switch: reject destinations the formation cannot actually walk to.</summary>
        public static bool EnableCavalryReachabilityCheck = true;

        /// <summary>Agent radius (m) passed to the navmesh path query.</summary>
        public static float CavalryPathAgentRadius = 1.5f;

        /// <summary>Reject a destination whose real path is longer than this multiple of the straight line.</summary>
        public static float CavalryMaxDetourRatio = 2.5f;

        /// <summary>Sub-switch: stage and rally cavalry off the wing rather than behind the centre.</summary>
        public static bool EnableCavalryWingStaging = true;

        /// <summary>How far beyond the friendly line's own edge (m) the wing station sits.</summary>
        public static float CavalryWingOffset = 25f;

        /// <summary>How far behind the friendly line (m) the wing station sits.</summary>
        public static float CavalryWingSetback = 20f;

        // ------------------------------------------------------------------ loading
        public static void Load(string moduleDataDirectory)
        {
            try
            {
                string path = Path.Combine(moduleDataDirectory, "tactical_warfare_ai.txt");
                if (!File.Exists(path))
                {
                    TwaLog.Info("No config file at '" + path + "'; using built-in defaults.");
                    return;
                }

                foreach (string rawLine in File.ReadAllLines(path))
                {
                    string line = rawLine.Trim();
                    if (line.Length == 0 || line[0] == '#' || line[0] == ';') continue;

                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;

                    string key = line.Substring(0, eq).Trim();
                    string value = line.Substring(eq + 1).Trim();
                    Apply(key, value);
                }

                TwaLog.Info("Configuration loaded from " + path);
            }
            catch (Exception e)
            {
                TwaLog.Error("Failed to read configuration; keeping defaults.", e);
            }
        }

        private static void Apply(string key, string value)
        {
            switch (key)
            {
                case "EnableFormationIntelligence": EnableFormationIntelligence = ParseBool(value, EnableFormationIntelligence); break;
                case "EnableMeleeSkillScaling":     EnableMeleeSkillScaling     = ParseBool(value, EnableMeleeSkillScaling); break;
                case "EnableTargetPrioritization":  EnableTargetPrioritization  = ParseBool(value, EnableTargetPrioritization); break;
                case "EnableSpacingControl":        EnableSpacingControl        = ParseBool(value, EnableSpacingControl); break;
                case "EnableCombatFatigue":         EnableCombatFatigue         = ParseBool(value, EnableCombatFatigue); break;
                case "EnablePositioning":           EnablePositioning           = ParseBool(value, EnablePositioning); break;
                case "EnableFireDiscipline":        EnableFireDiscipline        = ParseBool(value, EnableFireDiscipline); break;
                case "EnableWeaponChoice":          EnableWeaponChoice          = ParseBool(value, EnableWeaponChoice); break;
                case "EnableCombatHesitation":      EnableCombatHesitation      = ParseBool(value, EnableCombatHesitation); break;
                case "EnableOpponentReading":       EnableOpponentReading       = ParseBool(value, EnableOpponentReading); break;
                case "EnableMoraleShock":           EnableMoraleShock           = ParseBool(value, EnableMoraleShock); break;
                case "EnableCavalryCycle":          EnableCavalryCycle          = ParseBool(value, EnableCavalryCycle); break;
                case "EnableAntiCavalrySpear":      EnableAntiCavalrySpear      = ParseBool(value, EnableAntiCavalrySpear); break;
                case "EnableEngagementPairing":     EnableEngagementPairing     = ParseBool(value, EnableEngagementPairing); break;
                case "EnableCavalryRouting":        EnableCavalryRouting        = ParseBool(value, EnableCavalryRouting); break;
                case "VerboseLogging":              VerboseLogging              = ParseBool(value, VerboseLogging); break;

                case "AgentPassInterval":       AgentPassInterval       = ParseFloat(value, AgentPassInterval); break;
                case "AgentsPerPass":           AgentsPerPass           = ParseInt(value, AgentsPerPass); break;
                case "FormationPassInterval":   FormationPassInterval   = ParseFloat(value, FormationPassInterval); break;
                case "StatRefreshesPerPass":    StatRefreshesPerPass    = ParseInt(value, StatRefreshesPerPass); break;
                case "TargetScanRadius":        TargetScanRadius        = ParseFloat(value, TargetScanRadius); break;
                case "AllowHorseTargets":       AllowHorseTargets       = ParseBool(value, AllowHorseTargets); break;

                case "ShieldWallUnderFireRatio": ShieldWallUnderFireRatio = ParseFloat(value, ShieldWallUnderFireRatio); break;
                case "ShieldWallMinShieldRatio": ShieldWallMinShieldRatio = ParseFloat(value, ShieldWallMinShieldRatio); break;
                case "CavalryThreatDistance":    CavalryThreatDistance    = ParseFloat(value, CavalryThreatDistance); break;
                case "CavalryThreatRatio":       CavalryThreatRatio       = ParseFloat(value, CavalryThreatRatio); break;
                case "MeleeContactDistance":     MeleeContactDistance     = ParseFloat(value, MeleeContactDistance); break;
                case "EnablePincer":             EnablePincer             = ParseBool(value, EnablePincer); break;
                case "PincerLateralOffset":      PincerLateralOffset      = ParseFloat(value, PincerLateralOffset); break;
                case "PincerRearOffset":         PincerRearOffset         = ParseFloat(value, PincerRearOffset); break;
                case "PincerCommitDistance":     PincerCommitDistance     = ParseFloat(value, PincerCommitDistance); break;

                case "RecruitLevel":       RecruitLevel       = ParseInt(value, RecruitLevel); break;
                case "EliteLevel":         EliteLevel         = ParseInt(value, EliteLevel); break;
                case "MinSkillFactor":     MinSkillFactor     = ParseFloat(value, MinSkillFactor); break;
                case "MeleeSkillStrength": MeleeSkillStrength = ParseFloat(value, MeleeSkillStrength); break;

                case "ReferenceWeaponReach": ReferenceWeaponReach = ParseFloat(value, ReferenceWeaponReach); break;
                case "MinSpacingFactor":     MinSpacingFactor     = ParseFloat(value, MinSpacingFactor); break;
                case "MaxSpacingFactor":     MaxSpacingFactor     = ParseFloat(value, MaxSpacingFactor); break;
                case "CavalryLaneClearance":            CavalryLaneClearance            = ParseFloat(value, CavalryLaneClearance); break;
                case "CavalryDetourMargin":             CavalryDetourMargin             = ParseFloat(value, CavalryDetourMargin); break;
                case "EnableCavalryReachabilityCheck":  EnableCavalryReachabilityCheck  = ParseBool(value, EnableCavalryReachabilityCheck); break;
                case "CavalryPathAgentRadius":          CavalryPathAgentRadius          = ParseFloat(value, CavalryPathAgentRadius); break;
                case "CavalryMaxDetourRatio":           CavalryMaxDetourRatio           = ParseFloat(value, CavalryMaxDetourRatio); break;
                case "EnableCavalryWingStaging":        EnableCavalryWingStaging        = ParseBool(value, EnableCavalryWingStaging); break;
                case "CavalryWingOffset":               CavalryWingOffset               = ParseFloat(value, CavalryWingOffset); break;
                case "CavalryWingSetback":              CavalryWingSetback              = ParseFloat(value, CavalryWingSetback); break;

                case "MaxClaimantsPerEnemy":      MaxClaimantsPerEnemy      = ParseInt(value, MaxClaimantsPerEnemy); break;
                case "EngagementRadius":          EngagementRadius          = ParseFloat(value, EngagementRadius); break;
                case "EngagementContactDistance": EngagementContactDistance = ParseFloat(value, EngagementContactDistance); break;
                case "DuelBreakDistance":         DuelBreakDistance         = ParseFloat(value, DuelBreakDistance); break;
                case "EngagementDistanceWeight":  EngagementDistanceWeight  = ParseFloat(value, EngagementDistanceWeight); break;
                case "EngagementFrontalWeight":   EngagementFrontalWeight   = ParseFloat(value, EngagementFrontalWeight); break;
                case "UnclaimedBonus":            UnclaimedBonus            = ParseFloat(value, UnclaimedBonus); break;
                case "HoldLineWhenUnmatched":     HoldLineWhenUnmatched     = ParseBool(value, HoldLineWhenUnmatched); break;

                case "CasualtyMoraleHit":       CasualtyMoraleHit       = ParseFloat(value, CasualtyMoraleHit); break;
                case "CasualtyShockRadius":     CasualtyShockRadius     = ParseFloat(value, CasualtyShockRadius); break;
                case "CaptainLossMoraleHit":    CaptainLossMoraleHit    = ParseFloat(value, CaptainLossMoraleHit); break;
                case "EnableFlankShock":        EnableFlankShock        = ParseBool(value, EnableFlankShock); break;
                case "FlankMoraleDrain":        FlankMoraleDrain        = ParseFloat(value, FlankMoraleDrain); break;
                case "FlankShockRadius":        FlankShockRadius        = ParseFloat(value, FlankShockRadius); break;
                case "FlankCosineThreshold":    FlankCosineThreshold    = ParseFloat(value, FlankCosineThreshold); break;
                case "EnableCaptainSteadying":  EnableCaptainSteadying  = ParseBool(value, EnableCaptainSteadying); break;
                case "CaptainSteadyRate":       CaptainSteadyRate       = ParseFloat(value, CaptainSteadyRate); break;
                case "CaptainSteadyRadius":     CaptainSteadyRadius     = ParseFloat(value, CaptainSteadyRadius); break;

                case "SpentChargeSpeed":        SpentChargeSpeed        = ParseFloat(value, SpentChargeSpeed); break;
                case "EnablePhysicalFatigue":   EnablePhysicalFatigue   = ParseBool(value, EnablePhysicalFatigue); break;
                case "PhysicalFatigueStrength": PhysicalFatigueStrength = ParseFloat(value, PhysicalFatigueStrength); break;
                case "FatigueSwingFloor":       FatigueSwingFloor       = ParseFloat(value, FatigueSwingFloor); break;
                case "FatigueHandlingFloor":    FatigueHandlingFloor    = ParseFloat(value, FatigueHandlingFloor); break;
                case "FatigueMoveFloor":        FatigueMoveFloor        = ParseFloat(value, FatigueMoveFloor); break;
                case "EnableSiegeFireDiscipline": EnableSiegeFireDiscipline = ParseBool(value, EnableSiegeFireDiscipline); break;
                case "EnableAttackOnDecide":    EnableAttackOnDecide    = ParseBool(value, EnableAttackOnDecide); break;
                case "AttackOnDecideMin":       AttackOnDecideMin       = ParseFloat(value, AttackOnDecideMin); break;
                case "AttackOnDecideMax":       AttackOnDecideMax       = ParseFloat(value, AttackOnDecideMax); break;
                case "EnableRangedSkill":       EnableRangedSkill       = ParseBool(value, EnableRangedSkill); break;
                case "RangedSkillStrength":     RangedSkillStrength     = ParseFloat(value, RangedSkillStrength); break;
                case "EnableDifficultyScaling": EnableDifficultyScaling = ParseBool(value, EnableDifficultyScaling); break;
                case "EasySkillFactor":         EasySkillFactor         = ParseFloat(value, EasySkillFactor); break;
                case "NormalSkillFactor":       NormalSkillFactor       = ParseFloat(value, NormalSkillFactor); break;
                case "EnableComposure":         EnableComposure         = ParseBool(value, EnableComposure); break;
                case "PostureBase":             PostureBase             = ParseFloat(value, PostureBase); break;
                case "PostureFromSkill":        PostureFromSkill        = ParseFloat(value, PostureFromSkill); break;
                case "PostureFromArmour":       PostureFromArmour       = ParseFloat(value, PostureFromArmour); break;
                case "PostureRegenEngaged":     PostureRegenEngaged     = ParseFloat(value, PostureRegenEngaged); break;
                case "PostureRegenResting":     PostureRegenResting     = ParseFloat(value, PostureRegenResting); break;
                case "PostureSwingCost":        PostureSwingCost        = ParseFloat(value, PostureSwingCost); break;
                case "PostureShieldBlockCost":  PostureShieldBlockCost  = ParseFloat(value, PostureShieldBlockCost); break;
                case "PostureParryCost":        PostureParryCost        = ParseFloat(value, PostureParryCost); break;
                case "PostureHitCostPerDamage": PostureHitCostPerDamage = ParseFloat(value, PostureHitCostPerDamage); break;
                case "ComposureThreshold":      ComposureThreshold      = ParseFloat(value, ComposureThreshold); break;
                case "ComposureAggressionFloor": ComposureAggressionFloor = ParseFloat(value, ComposureAggressionFloor); break;
                case "ComposureGuardCeiling":   ComposureGuardCeiling   = ParseFloat(value, ComposureGuardCeiling); break;
                case "BrokenPostureTargetBonus": BrokenPostureTargetBonus = ParseFloat(value, BrokenPostureTargetBonus); break;
                case "EnableSkirmishHold":      EnableSkirmishHold      = ParseBool(value, EnableSkirmishHold); break;

                case "EnableFormationMindset":  EnableFormationMindset  = ParseBool(value, EnableFormationMindset); break;
                case "MindsetCommitSeconds":    MindsetCommitSeconds    = ParseFloat(value, MindsetCommitSeconds); break;
                case "MindsetBrokenOdds":       MindsetBrokenOdds       = ParseFloat(value, MindsetBrokenOdds); break;
                case "MindsetSpentFraction":    MindsetSpentFraction    = ParseFloat(value, MindsetSpentFraction); break;
                case "MindsetWeakOdds":         MindsetWeakOdds         = ParseFloat(value, MindsetWeakOdds); break;
                case "MindsetStrongOdds":       MindsetStrongOdds       = ParseFloat(value, MindsetStrongOdds); break;
                case "MindsetFavour":           MindsetFavour           = ParseFloat(value, MindsetFavour); break;
                case "MindsetDiscourage":       MindsetDiscourage       = ParseFloat(value, MindsetDiscourage); break;
                case "SkirmishThrowerRatio":    SkirmishThrowerRatio    = ParseFloat(value, SkirmishThrowerRatio); break;
                case "SkirmishRangeFraction":   SkirmishRangeFraction   = ParseFloat(value, SkirmishRangeFraction); break;
                case "SkirmishMinDistance":     SkirmishMinDistance     = ParseFloat(value, SkirmishMinDistance); break;
                case "SkirmishHoldSeconds":     SkirmishHoldSeconds     = ParseFloat(value, SkirmishHoldSeconds); break;
                case "EnableBoundaryAwarePositions": EnableBoundaryAwarePositions = ParseBool(value, EnableBoundaryAwarePositions); break;
                case "BoundaryClearance":       BoundaryClearance       = ParseFloat(value, BoundaryClearance); break;
                case "BoundaryRetryWindow":     BoundaryRetryWindow     = ParseFloat(value, BoundaryRetryWindow); break;
                case "EnableShieldStance":      EnableShieldStance      = ParseBool(value, EnableShieldStance); break;
                case "EnableOverheadShields":   EnableOverheadShields   = ParseBool(value, EnableOverheadShields); break;
                case "OverheadShieldFireRatio": OverheadShieldFireRatio = ParseFloat(value, OverheadShieldFireRatio); break;
                case "ShieldEdgeFiles":         ShieldEdgeFiles         = ParseInt(value, ShieldEdgeFiles); break;
                case "EnableDirectedCharge":    EnableDirectedCharge    = ParseBool(value, EnableDirectedCharge); break;
                case "DirectedChargeMinUnits":  DirectedChargeMinUnits  = ParseInt(value, DirectedChargeMinUnits); break;
                case "EnableWeaponAwareArrangement": EnableWeaponAwareArrangement = ParseBool(value, EnableWeaponAwareArrangement); break;
                case "ShockWeaponRatio":        ShockWeaponRatio        = ParseFloat(value, ShockWeaponRatio); break;
                case "EnableBraceAgainstCavalry": EnableBraceAgainstCavalry = ParseBool(value, EnableBraceAgainstCavalry); break;
                case "BraceMinDistance":        BraceMinDistance        = ParseFloat(value, BraceMinDistance); break;
                case "BraceMaxDistance":        BraceMaxDistance        = ParseFloat(value, BraceMaxDistance); break;
                case "BraceSeconds":            BraceSeconds            = ParseFloat(value, BraceSeconds); break;
                case "EnableCrowdRelief":       EnableCrowdRelief       = ParseBool(value, EnableCrowdRelief); break;
                case "CrowdReliefRadius":       CrowdReliefRadius       = ParseFloat(value, CrowdReliefRadius); break;
                case "CrowdReliefMinNeighbours": CrowdReliefMinNeighbours = ParseInt(value, CrowdReliefMinNeighbours); break;
                case "CrowdReliefPush":         CrowdReliefPush         = ParseFloat(value, CrowdReliefPush); break;
                case "CrowdReliefIntervalSeconds": CrowdReliefIntervalSeconds = ParseFloat(value, CrowdReliefIntervalSeconds); break;
                case "CavalryMeleeRatio":       CavalryMeleeRatio       = ParseFloat(value, CavalryMeleeRatio); break;
                case "MeleeRecencySeconds":     MeleeRecencySeconds     = ParseFloat(value, MeleeRecencySeconds); break;
                case "ChargeGracePeriod":       ChargeGracePeriod       = ParseFloat(value, ChargeGracePeriod); break;
                case "WithdrawDistance":        WithdrawDistance        = ParseFloat(value, WithdrawDistance); break;
                case "RallyArrivalTolerance":   RallyArrivalTolerance   = ParseFloat(value, RallyArrivalTolerance); break;
                case "RallySeconds":            RallySeconds            = ParseFloat(value, RallySeconds); break;
                case "MaxWithdrawSeconds":      MaxWithdrawSeconds      = ParseFloat(value, MaxWithdrawSeconds); break;

                case "AntiCavalryPolearmFavor": AntiCavalryPolearmFavor = ParseFloat(value, AntiCavalryPolearmFavor); break;
                case "AntiCavalrySidearmFavor": AntiCavalrySidearmFavor = ParseFloat(value, AntiCavalrySidearmFavor); break;
                case "BraceStandFirmFactor":    BraceStandFirmFactor    = ParseFloat(value, BraceStandFirmFactor); break;
                case "BraceAggressionFactor":   BraceAggressionFactor   = ParseFloat(value, BraceAggressionFactor); break;
                case "BraceGuardFactor":        BraceGuardFactor        = ParseFloat(value, BraceGuardFactor); break;

                case "CommittedContactDistance":  CommittedContactDistance  = ParseFloat(value, CommittedContactDistance); break;
                case "CommittedReachMargin":      CommittedReachMargin      = ParseFloat(value, CommittedReachMargin); break;
                case "MaxHesitationFactor":       MaxHesitationFactor       = ParseFloat(value, MaxHesitationFactor); break;
                case "MinAggressionFactor":       MinAggressionFactor       = ParseFloat(value, MinAggressionFactor); break;
                case "SurgeShare":                SurgeShare                = ParseFloat(value, SurgeShare); break;

                case "VersusSpearGuard":          VersusSpearGuard          = ParseFloat(value, VersusSpearGuard); break;
                case "VersusSpearCounter":        VersusSpearCounter        = ParseFloat(value, VersusSpearCounter); break;
                case "VersusShieldAggression":    VersusShieldAggression    = ParseFloat(value, VersusShieldAggression); break;
                case "VersusShieldSideStep":      VersusShieldSideStep      = ParseFloat(value, VersusShieldSideStep); break;
                case "VersusTwoHanderAggression": VersusTwoHanderAggression = ParseFloat(value, VersusTwoHanderAggression); break;
                case "VersusTwoHanderCounter":    VersusTwoHanderCounter    = ParseFloat(value, VersusTwoHanderCounter); break;

                case "PolearmMinUsefulFraction": PolearmMinUsefulFraction = ParseFloat(value, PolearmMinUsefulFraction); break;
                case "CrowdedPolearmFavor":      CrowdedPolearmFavor      = ParseFloat(value, CrowdedPolearmFavor); break;
                case "CrowdedSidearmFavor":      CrowdedSidearmFavor      = ParseFloat(value, CrowdedSidearmFavor); break;
                case "BracedPolearmFavor":       BracedPolearmFavor       = ParseFloat(value, BracedPolearmFavor); break;
                case "TwoHandedCrushDistance":   TwoHandedCrushDistance   = ParseFloat(value, TwoHandedCrushDistance); break;
                case "WeaponChoiceScanRadius":   WeaponChoiceScanRadius   = ParseFloat(value, WeaponChoiceScanRadius); break;
                case "AntiCavalryWatchRadius":   AntiCavalryWatchRadius   = ParseFloat(value, AntiCavalryWatchRadius); break;
                case "AssertiveWeaponSwitch":    AssertiveWeaponSwitch    = ParseBool(value, AssertiveWeaponSwitch); break;
                case "WeaponSwitchCooldown":     WeaponSwitchCooldown     = ParseFloat(value, WeaponSwitchCooldown); break;

                case "EnableRangeDiscipline":   EnableRangeDiscipline   = ParseBool(value, EnableRangeDiscipline); break;
                case "EffectiveRangeFraction":  EffectiveRangeFraction  = ParseFloat(value, EffectiveRangeFraction); break;
                case "HoldFireRangeFraction":   HoldFireRangeFraction   = ParseFloat(value, HoldFireRangeFraction); break;
                case "EnableFocusFire":         EnableFocusFire         = ParseBool(value, EnableFocusFire); break;
                case "FocusFireBonus":          FocusFireBonus          = ParseFloat(value, FocusFireBonus); break;
                case "ShieldedTargetPenalty":   ShieldedTargetPenalty   = ParseFloat(value, ShieldedTargetPenalty); break;
                case "FocusSwitchHysteresis":   FocusSwitchHysteresis   = ParseFloat(value, FocusSwitchHysteresis); break;
                case "EnableFriendlyLaneCheck": EnableFriendlyLaneCheck = ParseBool(value, EnableFriendlyLaneCheck); break;
                case "FriendlyLaneHalfWidth":   FriendlyLaneHalfWidth   = ParseFloat(value, FriendlyLaneHalfWidth); break;
                case "FriendlyLaneFlatRange":   FriendlyLaneFlatRange   = ParseFloat(value, FriendlyLaneFlatRange); break;
                case "ShootOverHeightMargin":   ShootOverHeightMargin   = ParseFloat(value, ShootOverHeightMargin); break;

                case "HighGroundSearchRadius":  HighGroundSearchRadius  = ParseFloat(value, HighGroundSearchRadius); break;
                case "MinHeightAdvantage":      MinHeightAdvantage      = ParseFloat(value, MinHeightAdvantage); break;
                case "MaxDetachDistance":       MaxDetachDistance       = ParseFloat(value, MaxDetachDistance); break;
                case "ArcherThreatDistance":    ArcherThreatDistance    = ParseFloat(value, ArcherThreatDistance); break;
                case "ShelterDepth":            ShelterDepth            = ParseFloat(value, ShelterDepth); break;
                case "PositionCommitSeconds":   PositionCommitSeconds   = ParseFloat(value, PositionCommitSeconds); break;
                case "EnableArcherSpread":      EnableArcherSpread      = ParseBool(value, EnableArcherSpread); break;
                case "EnableArcherUnblock":     EnableArcherUnblock     = ParseBool(value, EnableArcherUnblock); break;
                case "ArcherIdleFireSeconds":   ArcherIdleFireSeconds   = ParseFloat(value, ArcherIdleFireSeconds); break;
                case "ArcherSilentRatio":       ArcherSilentRatio       = ParseFloat(value, ArcherSilentRatio); break;
                case "ArcherNudgeDistance":     ArcherNudgeDistance     = ParseFloat(value, ArcherNudgeDistance); break;
                case "ArcherNudgeCommitSeconds": ArcherNudgeCommitSeconds = ParseFloat(value, ArcherNudgeCommitSeconds); break;
                case "DefendHighGroundRadius":  DefendHighGroundRadius  = ParseFloat(value, DefendHighGroundRadius); break;
                case "DefendMinEnemyDistance":  DefendMinEnemyDistance  = ParseFloat(value, DefendMinEnemyDistance); break;

                case "SwingStaminaCost":        SwingStaminaCost        = ParseFloat(value, SwingStaminaCost); break;
                case "ShieldBlockStaminaCost":  ShieldBlockStaminaCost  = ParseFloat(value, ShieldBlockStaminaCost); break;
                case "ParryStaminaCost":        ParryStaminaCost        = ParseFloat(value, ParryStaminaCost); break;
                case "HitStaminaCostPerDamage": HitStaminaCostPerDamage = ParseFloat(value, HitStaminaCostPerDamage); break;
                case "StaminaRegenPerSecond":   StaminaRegenPerSecond   = ParseFloat(value, StaminaRegenPerSecond); break;
                case "StaminaRegenDelay":       StaminaRegenDelay       = ParseFloat(value, StaminaRegenDelay); break;
                case "FatigueThreshold":        FatigueThreshold        = ParseFloat(value, FatigueThreshold); break;
                case "FatigueSkillFloor":       FatigueSkillFloor       = ParseFloat(value, FatigueSkillFloor); break;
                case "FatigueRefreshDelta":     FatigueRefreshDelta     = ParseFloat(value, FatigueRefreshDelta); break;

                case "BlobRadius":           BlobRadius           = ParseFloat(value, BlobRadius); break;
                case "BlobAllyThreshold":    BlobAllyThreshold    = ParseInt(value, BlobAllyThreshold); break;
                case "SurroundAdvantage":    SurroundAdvantage    = ParseInt(value, SurroundAdvantage); break;

                // Read by the installer script, not by the mod. Listed here so it does not
                // show up in the log as an unknown key on every launch.
                case "ConfigSchema": break;

                default:
                    TwaLog.Info("Unknown config key '" + key + "' ignored.");
                    break;
            }
        }

        private static bool ParseBool(string s, bool fallback)
        {
            bool r;
            return bool.TryParse(s, out r) ? r : fallback;
        }

        private static int ParseInt(string s, int fallback)
        {
            int r;
            return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out r) ? r : fallback;
        }

        private static float ParseFloat(string s, float fallback)
        {
            float r;
            return float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out r) ? r : fallback;
        }
    }
}
