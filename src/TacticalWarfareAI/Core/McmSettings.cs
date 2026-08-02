using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace TacticalWarfareAI.Core
{
    /// <summary>
    /// The in-game page (Mod Configuration Menu v5). READ ONLY, on purpose.
    ///
    /// WHY NOTHING HERE IS EDITABLE
    ///   This page used to expose every tunable as a live control. That turned out to be the
    ///   single largest source of real defects in the mod, and the reason is structural rather
    ///   than accidental: several features borrow state from the engine for the duration of a
    ///   battle — automatic target selection is switched off on an agent, a formation is put on
    ///   hold-your-fire, a man is pinned to his slot in the line — and every one of those is
    ///   handed back along a path that only runs while the feature is switched ON. Turning a
    ///   feature off mid-battle therefore stranded that state permanently: archers that never
    ///   fired again, men who stood swinging at a corpse, soldiers frozen in place.
    ///
    ///   Making the settings immutable at runtime does not paper over those bugs, it deletes
    ///   the transition that caused them. Every value is read once from
    ///   ModuleData/tactical_warfare_ai.txt at load and is then constant for the session, so
    ///   there is no "feature turned off" moment for anything to leak through.
    ///
    ///   Tuning happens in that text file. Changes take effect the next time the game starts.
    ///
    /// HOW THE READ-ONLY PART IS ENFORCED
    ///   MCM requires a settable property to render a row, so each one below has a setter that
    ///   deliberately ignores what it is given. Nothing here writes to <see cref="TwaSettings"/>.
    ///   Whatever the player types is discarded and the real value reappears on reopening.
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

        /// <summary>
        /// Every row funnels through here. Named for what it does so that a future edit that
        /// tries to make a row writable has to delete an explicitly-named discard first.
        /// </summary>
        private static void Discard(string ignored)
        {
            // Intentionally empty. See the class comment: this page is a display, not a form.
        }

        private static string OnOff(bool value)
        {
            return value ? "ON" : "off";
        }

        // ------------------------------------------------------------ 0. how to configure
        [SettingPropertyText("How to change these", Order = 0, RequireRestart = false,
            HintText = "This page is READ ONLY — it shows what the mod is doing, it does not change it. " +
                       "Edit Modules/TacticalWarfareAI/ModuleData/tactical_warfare_ai.txt and restart the game. " +
                       "Settings are deliberately fixed for the whole session: several features borrow engine " +
                       "state per battle (an agent's target selection, a formation's fire order, a man's place " +
                       "in the line) and hand it back only while the feature is on, so switching one off " +
                       "mid-battle used to strand that state permanently.")]
        [SettingPropertyGroup("Read me first", GroupOrder = 0)]
        public string HowToConfigure
        {
            get => "Edit ModuleData/tactical_warfare_ai.txt, then restart the game.";
            set => Discard(value);
        }

        [SettingPropertyText("Battle-tested", Order = 1, RequireRestart = false,
            HintText = "Features 1-5 have been observed working in a real battle. Features 6-15 compile and " +
                       "have passed code review, but have never run in one. Treat them as unproven.")]
        [SettingPropertyGroup("Read me first", GroupOrder = 0)]
        public string TestedStatus
        {
            get => "1-5 confirmed in battle. 6-15 unproven.";
            set => Discard(value);
        }

        [SettingPropertyText("Log file", Order = 2, RequireRestart = false,
            HintText = "Documents/Mount and Blade II Bannerlord/Logs/TacticalWarfareAI.log — the 'pass stats' " +
                       "line proves which features actually ran. Set VerboseLogging = true in the text file " +
                       "for per-decision detail.")]
        [SettingPropertyGroup("Read me first", GroupOrder = 0)]
        public string LogLocation
        {
            get => "Logs/TacticalWarfareAI.log";
            set => Discard(value);
        }

        // ------------------------------------------------------------ the features
        [SettingPropertyText("1. Formation intelligence", Order = 1, RequireRestart = false,
            HintText = "The AI commander reacts to what is in front of it: shield wall under missile fire, " +
                       "square against a cavalry charge, circle when threatened from three sides, and cavalry " +
                       "routed round the flank instead of straight down the throat of a braced line.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature01
        {
            get => OnOff(TwaSettings.EnableFormationIntelligence);
            set => Discard(value);
        }

        [SettingPropertyText("2. Melee skill by troop tier", Order = 2, RequireRestart = false,
            HintText = "Individual fighting ability scales with the troop's tier. Recruits flail and miss " +
                       "blocks; elites chamber-block, parry on the correct side, riposte and kick to break a " +
                       "guard. Combat Fatigue (5) works by lowering this same skill value.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature02
        {
            get => OnOff(TwaSettings.EnableMeleeSkillScaling);
            set => Discard(value);
        }

        [SettingPropertyText("3. Target prioritisation", Order = 3, RequireRestart = false,
            HintText = "Cavalry rides down archers rather than impaling itself on a spear wall. Archers stop " +
                       "feeding arrows into a shield that is pointed at them and shoot the exposed men and the " +
                       "charging horses instead.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature03
        {
            get => OnOff(TwaSettings.EnableTargetPrioritization);
            set => Discard(value);
        }

        [SettingPropertyText("4. Spacing and anti-blob", Order = 4, RequireRestart = false,
            HintText = "Engagement distance follows the reach of the weapon actually in hand, so a pikeman " +
                       "holds the point out and a swordsman steps inside. Men packed shoulder to shoulder " +
                       "work sideways instead of shoving forward.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature04
        {
            get => OnOff(TwaSettings.EnableSpacingControl);
            set => Discard(value);
        }

        [SettingPropertyText("5. Combat fatigue", Order = 5, RequireRestart = false,
            HintText = "Every man has stamina from 0 to 100. Swinging, blocking and taking hits drain it; " +
                       "resting brings it back. A tired man's blocks and attacks degrade, so an exhausted " +
                       "elite fights like a recruit. There is no stamina bar: the effect is in the behaviour.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature05
        {
            get => OnOff(TwaSettings.EnableCombatFatigue);
            set => Discard(value);
        }

        [SettingPropertyText("6. Positioning and terrain", Order = 6, RequireRestart = false,
            HintText = "Archers claim nearby high ground while the enemy is still far, and run behind their " +
                       "own infantry when melee closes on them — each formation falling back through its own " +
                       "lane rather than all onto one point. Defending infantry anchors itself on the best " +
                       "local elevation. Field battles only.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature06
        {
            get => OnOff(TwaSettings.EnablePositioning);
            set => Discard(value);
        }

        [SettingPropertyText("26. The formation decides for itself", Order = 26, RequireRestart = false,
            HintText = "The architecture change. Instead of seizing a formation's orders after the game " +
                       "has already decided, the mod now votes inside the game's own decision layer: a " +
                       "formation judges the odds where it stands and either presses, holds, goes round " +
                       "the end of a line that is busy elsewhere, closes up on friends, or gives ground " +
                       "in order. Because nothing is taken from the engine, nothing can be left stranded " +
                       "by it. Siege behaviour is deliberately untouched. Switch it in the config file.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature26
        {
            get => OnOff(TwaSettings.EnableFormationMindset);
            set => Discard(value);
        }

        [SettingPropertyText("25. Composure", Order = 25, RequireRestart = false,
            HintText = "Balance inside a single exchange, as distinct from feature 5's stamina, which is " +
                       "endurance across a battle. Blocking heavy blows costs composure; a man who has lost " +
                       "his presses less and covers more, and everyone nearby preferentially attacks him. " +
                       "It recovers slowly while somebody is on him and far faster once he steps clear, so " +
                       "giving ground is worth something. Switch it in the config file.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature25
        {
            get => OnOff(TwaSettings.EnableComposure);
            set => Discard(value);
        }

        [SettingPropertyText("24. Throw first, then close", Order = 24, RequireRestart = false,
            HintText = "Skirmishers hold at throwing distance and empty their javelins before going in, " +
                       "instead of charging with a bundle of them still on their back. The hold lapses the " +
                       "moment they run out or the enemy closes anyway.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature24
        {
            get => OnOff(TwaSettings.EnableSkirmishHold);
            set => Discard(value);
        }

        [SettingPropertyText("23. Not with its back to the wall", Order = 23, RequireRestart = false,
            HintText = "The defensive tactic refuses ground too close to the edge of the battlefield. Its " +
                       "own scoring is blind to the boundary, and a line anchored there has nowhere to " +
                       "fall back to and a wing pinned against an invisible wall.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature23
        {
            get => OnOff(TwaSettings.EnableBoundaryAwarePositions);
            set => Discard(value);
        }

        [SettingPropertyText("22. The shield goes where the danger is", Order = 22, RequireRestart = false,
            HintText = "In a shield wall the front rank covers forward, the men on the open ends of the " +
                       "line cover that flank because nobody else can, and the interior ranks lift their " +
                       "shields overhead when arrows are falling. The engine gives every man the same " +
                       "posture, which is why a shield wall never looks like one.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature22
        {
            get => OnOff(TwaSettings.EnableShieldStance);
            set => Discard(value);
        }

        [SettingPropertyText("21. The line is aimed", Order = 21, RequireRestart = false,
            HintText = "Infantry charges an enemy formation chosen on merit — the weaker wing, one already " +
                       "engaged, one whose flank is open — instead of whichever happens to be nearest. " +
                       "Until now only the cavalry ever picked its target.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature21
        {
            get => OnOff(TwaSettings.EnableDirectedCharge);
            set => Discard(value);
        }

        [SettingPropertyText("20. The formation follows the weapon", Order = 20, RequireRestart = false,
            HintText = "A formation mostly carrying two-handed weapons stands in open order instead of " +
                       "packed shoulder to shoulder. Great axes and polearms need a full arc to swing, and " +
                       "men who cannot swing without fouling each other are spectators.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature20
        {
            get => OnOff(TwaSettings.EnableWeaponAwareArrangement);
            set => Discard(value);
        }

        [SettingPropertyText("19. Stand and receive it", Order = 19, RequireRestart = false,
            HintText = "Infantry threatened by a charge stops walking and faces the horses, instead of " +
                       "forming square and continuing to advance into them. Every account of foot beating " +
                       "horse has the line stationary, with the spear butt set against the ground.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature19
        {
            get => OnOff(TwaSettings.EnableBraceAgainstCavalry);
            set => Discard(value);
        }

        [SettingPropertyText("17. Tiredness in the body", Order = 17, RequireRestart = false,
            HintText = "Feature 5 makes an exhausted man decide worse. This makes him move worse too — " +
                       "slower swings, heavier weapon handling, a longer wait to steady a shot. Without it, " +
                       "fatigue feels like the game cheating rather than like a tired man.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature17
        {
            get => OnOff(TwaSettings.EnablePhysicalFatigue);
            set => Discard(value);
        }

        [SettingPropertyText("18. Marksmanship by skill", Order = 18, RequireRestart = false,
            HintText = "A levy and a royal huntsman no longer shoot alike: aim error, lead, and how badly " +
                       "moving spoils the shot all scale with the man's skill. Before this the mod wrote no " +
                       "ranged properties at all and every archer aimed identically.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature18
        {
            get => OnOff(TwaSettings.EnableRangedSkill);
            set => Discard(value);
        }

        [SettingPropertyText("16. Elbow room", Order = 16, RequireRestart = false,
            HintText = "A man crushed shoulder to shoulder cannot use his weapon, so he shoulders his own " +
                       "neighbours aside to make space. Only his own side counts — pushing a soldier away " +
                       "from the enemy would not be making room, it would be retreating.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature16
        {
            get => OnOff(TwaSettings.EnableCrowdRelief);
            set => Discard(value);
        }

        [SettingPropertyText("6c. Archers stand loose and wide", Order = 61, RequireRestart = false,
            HintText = "Missile troops spread out and form a wide line instead of the packed block the native " +
                       "commander gives them, which is both what they actually did and what stops a formation " +
                       "reading as a blob.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature06c
        {
            get => OnOff(TwaSettings.EnableArcherSpread);
            set => Discard(value);
        }

        [SettingPropertyText("6d. Archers step forward when silent", Order = 62, RequireRestart = false,
            HintText = "A formation that has gone quiet for too long walks a short way towards the enemy, and " +
                       "keeps doing so until it starts loosing again. It never works out why the shot was " +
                       "blocked — a hill, its own front rank — only that no arrows are leaving.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature06d
        {
            get => OnOff(TwaSettings.EnableArcherUnblock);
            set => Discard(value);
        }

        [SettingPropertyText("7. Fire discipline", Order = 7, RequireRestart = false,
            HintText = "Archers hold their fire until the enemy is inside effective range instead of emptying " +
                       "the quiver at maximum distance, concentrate the whole line's volleys on one formation, " +
                       "and refuse to shoot through their own men unless they are high enough to clear them.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature07
        {
            get => OnOff(TwaSettings.EnableFireDiscipline);
            set => Discard(value);
        }

        [SettingPropertyText("8. The right weapon for the moment", Order = 8, RequireRestart = false,
            HintText = "A spear is the best weapon on the field until the enemy is inside the point, at which " +
                       "moment it is a stick. Soldiers draw the sidearm they were always carrying, and keep " +
                       "the point out while there is still distance and they are standing in a braced line.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature08
        {
            get => OnOff(TwaSettings.EnableWeaponChoice);
            set => Discard(value);
        }

        [SettingPropertyText("9. Fear, and the gap between lines", Order = 9, RequireRestart = false,
            HintText = "Lines did not simply collide. They closed to weapon distance and stopped, and the " +
                       "fighting happened in short violent surges by a minority. Driven by the game's own " +
                       "morale value, corrected for tier, local odds and fatigue.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature09
        {
            get => OnOff(TwaSettings.EnableCombatHesitation);
            set => Discard(value);
        }

        [SettingPropertyText("10. Reading the opponent", Order = 10, RequireRestart = false,
            HintText = "Guard and counter-readiness adapt to the weapon in front of you: cover against a " +
                       "spear, work the angle against a shield, press an unshielded two-hander. Sets the " +
                       "disposition — the per-swing timing stays the engine's.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature10
        {
            get => OnOff(TwaSettings.EnableOpponentReading);
            set => Discard(value);
        }

        [SettingPropertyText("11. Morale and breaking lines", Order = 11, RequireRestart = false,
            HintText = "Battles were decided when one side ran, not when it died. Deaths at your elbow, a " +
                       "fallen captain and enemies appearing on the flank drain morale; a living captain " +
                       "nearby steadies his men. Feeds the game's own panic and rout system.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature11
        {
            get => OnOff(TwaSettings.EnableMoraleShock);
            set => Discard(value);
        }

        [SettingPropertyText("12. Cavalry that does not stand and die", Order = 12, RequireRestart = false,
            HintText = "A horseman's weapon is the horse's momentum. Charge, ride clear once the momentum is " +
                       "gone, re-form, charge again — instead of pulling up in a press of infantry and being " +
                       "dragged off the saddle. A pursuit is never interrupted.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature12
        {
            get => OnOff(TwaSettings.EnableCavalryCycle);
            set => Discard(value);
        }

        [SettingPropertyText("13. The spear against the horse", Order = 13, RequireRestart = false,
            HintText = "Against a rider the spear is the answer at every distance, so a spearman keeps it out " +
                       "and plants himself instead of advancing. The engine decides on its own whether to " +
                       "brace — this makes sure the man is holding the right weapon and standing still when " +
                       "the charge arrives, which the mod used to actively prevent.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature13
        {
            get => OnOff(TwaSettings.EnableAntiCavalrySpear);
            set => Discard(value);
        }

        [SettingPropertyText("14. Engagement pairing", Order = 14, RequireRestart = false,
            HintText = "Ten men fighting do not form a ball. Each one claims an opponent and squares up, an " +
                       "enemy can only be taken on by so many at once, and a man who finds nobody free holds " +
                       "his place in the line instead of shouldering into someone else's fight.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature14
        {
            get => OnOff(TwaSettings.EnableEngagementPairing);
            set => Discard(value);
        }

        [SettingPropertyText("15. Cavalry routes around its own men", Order = 15, RequireRestart = false,
            HintText = "Movement orders point in a straight line and nothing checks what is in between. When " +
                       "the answer is your own shield wall, the charge ends in the backs of your own men. " +
                       "Blocked destinations slide sideways, and cavalry re-forms on the wing rather than " +
                       "behind the centre — which is why armies deployed it there.")]
        [SettingPropertyGroup("Features", GroupOrder = 1)]
        public string Feature15
        {
            get => OnOff(TwaSettings.EnableCavalryRouting);
            set => Discard(value);
        }

        // ------------------------------------------------------------ performance
        [SettingPropertyText("CPU cost is constant", Order = 0, RequireRestart = false,
            HintText = "A pass examines a fixed number of men and issues a fixed number of expensive stat " +
                       "refreshes, no matter how large the battle is. A 2000-man battle costs the same as a " +
                       "200-man one; each man is simply revisited less often. Raise the numbers in the text " +
                       "file for snappier AI on a strong machine.")]
        [SettingPropertyGroup("Performance", GroupOrder = 2)]
        public string PerformanceModel
        {
            get => "Constant cost, independent of battle size.";
            set => Discard(value);
        }

        [SettingPropertyText("Agent pass", Order = 1, RequireRestart = false,
            HintText = "Seconds between agent passes, and how many men each pass examines.")]
        [SettingPropertyGroup("Performance", GroupOrder = 2)]
        public string AgentPassSummary
        {
            get => TwaSettings.AgentPassInterval.ToString("0.00") + "s, "
                 + TwaSettings.AgentsPerPass + " men";
            set => Discard(value);
        }

        [SettingPropertyText("Commander pass", Order = 2, RequireRestart = false,
            HintText = "Seconds between formation-level re-decisions, and the per-pass budget of stat " +
                       "refreshes — the single most expensive call the mod makes.")]
        [SettingPropertyGroup("Performance", GroupOrder = 2)]
        public string FormationPassSummary
        {
            get => TwaSettings.FormationPassInterval.ToString("0.00") + "s, "
                 + TwaSettings.StatRefreshesPerPass + " stat refreshes";
            set => Discard(value);
        }

        [SettingPropertyText("Verbose logging", Order = 3, RequireRestart = false,
            HintText = "Whether per-decision DEBUG lines are being written to the log file.")]
        [SettingPropertyGroup("Performance", GroupOrder = 2)]
        public string VerboseLoggingState
        {
            get => OnOff(TwaSettings.VerboseLogging);
            set => Discard(value);
        }
    }
}
