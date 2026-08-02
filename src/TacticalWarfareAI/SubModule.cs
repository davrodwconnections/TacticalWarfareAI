using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TacticalWarfareAI.Core;
using TacticalWarfareAI.Missions;
using TacticalWarfareAI.Patches;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI
{
    /// <summary>
    /// Module entry point. Declared in SubModule.xml as
    /// <c>&lt;SubModuleClassType value="TacticalWarfareAI.SubModule" /&gt;</c>.
    /// </summary>
    public class SubModule : MBSubModuleBase
    {
        private const string HarmonyId = "com.davro.tacticalwarfareai";

        private Harmony _harmony;
        private bool _patchesApplied;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            TwaLog.Initialize();
            TwaLog.Info("Tactical Warfare AI v2.5.1 loading.");
            TwaSettings.Load(ResolveModuleDataDirectory());

            if (TwaSettings.EnableCombatFatigue && !TwaSettings.EnableMeleeSkillScaling)
            {
                TwaLog.Info("EnableCombatFatigue has no effect while EnableMeleeSkillScaling " +
                            "is false: fatigue works by lowering that feature's skill factor.");
            }

            LogEnabledFeatures();
        }

        /// <summary>
        /// Writes which features are on at startup, so the log explains itself.
        ///
        /// Without this, anyone reading a log — including whoever wrote the mod, six months on —
        /// has to open the config file to know whether a zero counter means "switched off" or
        /// "switched on and never fired". Those are completely different problems and the log
        /// should not require a second document to tell them apart. Two settings in particular
        /// are OFF by default after failing in a real battle, and a reader who does not know that
        /// will waste time hunting for why they do nothing.
        /// </summary>
        private static void LogEnabledFeatures()
        {
            var on = new System.Text.StringBuilder();
            var off = new System.Text.StringBuilder();

            Append(on, off, TwaSettings.EnableFormationIntelligence, "1 formations");
            Append(on, off, TwaSettings.EnableMeleeSkillScaling, "2 skill");
            Append(on, off, TwaSettings.EnableTargetPrioritization, "3 targeting");
            Append(on, off, TwaSettings.EnableSpacingControl, "4 spacing");
            Append(on, off, TwaSettings.EnableCombatFatigue, "5 fatigue");
            Append(on, off, TwaSettings.EnablePositioning, "6 positioning");
            Append(on, off, TwaSettings.EnableArcherSpread, "6c archers-loose");
            Append(on, off, TwaSettings.EnableArcherUnblock, "6d archers-nudge");
            Append(on, off, TwaSettings.EnableFireDiscipline, "7 fire-discipline");
            Append(on, off, TwaSettings.EnableSiegeFireDiscipline, "7s sieges");
            Append(on, off, TwaSettings.EnableWeaponChoice, "8 weapon-choice");
            Append(on, off, TwaSettings.EnableCombatHesitation, "9 hesitation");
            Append(on, off, TwaSettings.EnableOpponentReading, "10 opponent-reading");
            Append(on, off, TwaSettings.EnableMoraleShock, "11 morale");
            Append(on, off, TwaSettings.EnableCavalryCycle, "12 cavalry-cycle");
            Append(on, off, TwaSettings.EnableAntiCavalrySpear, "13 spear-vs-horse");
            Append(on, off, TwaSettings.EnableEngagementPairing, "14 pairing");
            Append(on, off, TwaSettings.EnableCavalryRouting, "15 cav-routing");
            Append(on, off, TwaSettings.EnableCrowdRelief, "16 elbow-room");
            Append(on, off, TwaSettings.EnablePhysicalFatigue, "17 tired-body");
            Append(on, off, TwaSettings.EnableRangedSkill, "18 marksmanship");
            Append(on, off, TwaSettings.EnableBraceAgainstCavalry, "19 brace");
            Append(on, off, TwaSettings.EnableWeaponAwareArrangement, "20 weapon-arrangement");
            Append(on, off, TwaSettings.EnableDirectedCharge, "21 aimed-line");
            Append(on, off, TwaSettings.EnableShieldStance, "22 shield-stance");
            Append(on, off, TwaSettings.EnableBoundaryAwarePositions, "23 map-edge");
            Append(on, off, TwaSettings.EnableSkirmishHold, "24 throw-first");
            Append(on, off, TwaSettings.EnableComposure, "25 composure");
            Append(on, off, TwaSettings.EnableAttackOnDecide, "attack-on-decide");
            Append(on, off, TwaSettings.EnableDifficultyScaling, "difficulty-scaling");

            TwaLog.Info("Features ON:  " + on);
            if (off.Length > 0) TwaLog.Info("Features OFF: " + off);
        }

        private static void Append(System.Text.StringBuilder on, System.Text.StringBuilder off,
                                   bool enabled, string label)
        {
            System.Text.StringBuilder target = enabled ? on : off;
            if (target.Length > 0) target.Append(", ");
            target.Append(label);
        }

        /// <summary>
        /// Patches are applied HERE and not in OnSubModuleLoad on purpose.
        ///
        /// OnSubModuleLoad runs module-by-module in load order, so at that point a combat mod
        /// further down the list has not been loaded yet and its AgentStatCalculateModel /
        /// TacticComponent subclasses would be invisible to the subclass scan in
        /// <see cref="HarmonyTargets"/>. OnBeforeInitialModuleScreenSetAsRoot runs after every
        /// module's OnSubModuleLoad has completed, so by then everything is in the AppDomain.
        /// </summary>
        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();
            if (_patchesApplied) return; // this callback can fire again when returning to the main menu
            _patchesApplied = true;

            // MCM registration goes first so menu values are live before anything reads them.
            // Its failure mode is "MCM is not installed", which is supported, not fatal â€”
            // hence a separate try/catch from the patches.
            try
            {
                McmIntegration.Register();
            }
            catch (Exception e)
            {
                TwaLog.Info("MCM not detected (" + e.GetType().Name + "); using the text config file.");
            }

            try
            {
                ApplyPatches();
            }
            catch (Exception e)
            {
                TwaLog.Error("Fatal error while applying Harmony patches; the mod is inert.", e);
                SafeUnpatch();
            }
        }

        private void ApplyPatches()
        {
            _harmony = new Harmony(HarmonyId);

            // ------------------------------------------------------------------ FEATURE 2 + 4a
            // TaleWorlds.MountAndBlade.AgentStatCalculateModel.UpdateAgentStats(Agent, AgentDrivenProperties)
            //
            // Called from Agent.UpdateAgentProperties() immediately before the resulting
            // AgentDrivenProperties are pushed into the native engine. The postfix is the only
            // point where a value can be changed and still take effect.
            //
            // The prefix does nothing except count re-entry: a derived model that calls
            // base.UpdateAgentStats(...) would otherwise trigger our postfix twice per update,
            // and the spacing term is multiplicative, so it would be applied squared.
            int statPatches = HarmonyTargets.PatchAllImplementations(
                _harmony,
                typeof(AgentStatCalculateModel),
                "UpdateAgentStats",
                new[] { typeof(Agent), typeof(AgentDrivenProperties) },
                new HarmonyMethod(AccessTools.Method(typeof(AgentStatCalculateModelPatch),
                                                     nameof(AgentStatCalculateModelPatch.UpdateAgentStatsPrefix))),
                new HarmonyMethod(AccessTools.Method(typeof(AgentStatCalculateModelPatch),
                                                     nameof(AgentStatCalculateModelPatch.UpdateAgentStatsPostfix))),
                new HarmonyMethod(AccessTools.Method(typeof(AgentStatCalculateModelPatch),
                                                     nameof(AgentStatCalculateModelPatch.UpdateAgentStatsFinalizer))));

            // ------------------------------------------------------------------ FEATURE 1
            // TaleWorlds.MountAndBlade.TacticComponent.TickOccasionally()
            //
            // TeamAIComponent.Tick() forwards to the selected tactic's TickOccasionally(). Our
            // postfix therefore runs right after the native commander has finished issuing its
            // orders for this beat, which is what lets our arrangement/pincer orders stick
            // without ever suppressing the original decision.
            int tacticPatches = HarmonyTargets.PatchAllImplementations(
                _harmony,
                typeof(TacticComponent),
                "TickOccasionally",
                Type.EmptyTypes,
                new HarmonyMethod(AccessTools.Method(typeof(TacticComponentPatch),
                                                     nameof(TacticComponentPatch.TickOccasionallyPrefix))),
                new HarmonyMethod(AccessTools.Method(typeof(TacticComponentPatch),
                                                     nameof(TacticComponentPatch.TickOccasionallyPostfix))),
                new HarmonyMethod(AccessTools.Method(typeof(TacticComponentPatch),
                                                     nameof(TacticComponentPatch.TickOccasionallyFinalizer))));

            // FEATURE 22 — shield posture by rank. A plain static method, so no subclass walk is
            // needed: there is exactly one body, and PatchAllImplementations would be ceremony.
            // Postfix only; it adjusts the engine's answer rather than replacing it.
            int shieldPatches = 0;
            try
            {
                MethodInfo shieldTarget = AccessTools.Method(
                    typeof(ArrangementOrder), "GetShieldDirectionOfUnit",
                    new[] { typeof(Formation), typeof(Agent), typeof(ArrangementOrder.ArrangementOrderEnum) });

                if (shieldTarget != null)
                {
                    _harmony.Patch(shieldTarget, null, new HarmonyMethod(
                        AccessTools.Method(typeof(ShieldStancePatch),
                                           nameof(ShieldStancePatch.GetShieldDirectionOfUnitPostfix))));
                    shieldPatches = 1;
                }
                else
                {
                    TwaLog.Error("ArrangementOrder.GetShieldDirectionOfUnit not found; feature 22 is inert.");
                }
            }
            catch (Exception e)
            {
                // Wrapped separately so a failure here cannot take the rest of the mod with it:
                // the two patches above are what features 1-21 depend on.
                TwaLog.Error("Could not patch GetShieldDirectionOfUnit; feature 22 is inert.", e);
            }

            // FEATURE 23 — refuse ground with its back to the map edge. Patched across every
            // implementation because TacticDefensiveLine is not the only tactic that picks
            // tactical positions, and a mod may add more.
            int positionPatches = 0;
            try
            {
                positionPatches = HarmonyTargets.PatchAllImplementations(
                    _harmony,
                    typeof(TacticComponent),
                    "IsTacticalPositionEligible",
                    new[] { typeof(TacticalPosition) },
                    null,
                    new HarmonyMethod(AccessTools.Method(typeof(TacticalPositionPatch),
                                                         nameof(TacticalPositionPatch.IsTacticalPositionEligiblePostfix))));
            }
            catch (Exception e)
            {
                TwaLog.Error("Could not patch IsTacticalPositionEligible; feature 23 is inert.", e);
            }

            TwaLog.Info("Harmony ready: " + statPatches + " stat-model implementation(s), " +
                        tacticPatches + " tactic implementation(s), " +
                        shieldPatches + " shield-stance patch(es), " +
                        positionPatches + " tactical-position patch(es).");

            LogForeignPatches();
        }

        /// <summary>
        /// Compatibility probe. For every method we patched, asks Harmony who ELSE patched it
        /// and logs the breakdown. This is the ground truth for "does mod X conflict with us":
        /// prefixes/postfixes coexist with our blend-on-top postfixes, but a foreign transpiler
        /// or a bool-prefix (skips the original) on the same method is worth knowing about.
        /// Runs once at startup; purely informational.
        /// </summary>
        private void LogForeignPatches()
        {
            try
            {
                foreach (System.Reflection.MethodBase method in _harmony.GetPatchedMethods())
                {
                    HarmonyLib.Patches info = Harmony.GetPatchInfo(method);
                    if (info == null) continue;

                    var owners = new System.Collections.Generic.List<string>();
                    CountForeign(info.Prefixes, "prefix", owners);
                    CountForeign(info.Postfixes, "postfix", owners);
                    CountForeign(info.Transpilers, "transpiler", owners);
                    CountForeign(info.Finalizers, "finalizer", owners);

                    if (owners.Count > 0)
                    {
                        TwaLog.Info("compat: " + method.DeclaringType?.Name + "." + method.Name +
                                    " is also patched by " + string.Join("; ", owners.ToArray()));
                    }
                }
            }
            catch (Exception e)
            {
                TwaLog.Error("Compatibility probe failed (harmless).", e);
            }
        }

        private void CountForeign(System.Collections.ObjectModel.ReadOnlyCollection<HarmonyLib.Patch> patches,
                                  string kind,
                                  System.Collections.Generic.List<string> owners)
        {
            if (patches == null) return;
            foreach (HarmonyLib.Patch p in patches)
            {
                if (p.owner != HarmonyId) owners.Add(p.owner + " (" + kind + ")");
            }
        }

        /// <summary>
        /// Registers the scheduler that drives FEATURE 3 (targeting) and FEATURE 4 (spacing).
        /// Only real combat missions get it â€” conversations, the arena lobby, hideout intros and
        /// the character-creation scenes have nothing for it to do.
        /// </summary>
        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);

            if (mission == null) return;
            if (mission.CombatType != Mission.MissionCombatType.Combat) return;
            // The mission logic registered below is the only thing that resets every controller
            // between battles, so this gate has to be the widest one in the codebase. It used
            // to be a hand-written list of flags and it was twice missing a newly added feature
            // â€” see TwaSettings.AnyFeatureEnabled for why that list no longer lives here.
            if (!TwaSettings.AnyFeatureEnabled) return;

            AgentStatCalculateModelPatch.ResetSession();
            TacticComponentPatch.ResetSession();

            mission.AddMissionBehavior(new TacticalWarfareMissionLogic());
        }

        protected override void OnSubModuleUnloaded()
        {
            SafeUnpatch();
            base.OnSubModuleUnloaded();
        }

        private void SafeUnpatch()
        {
            if (_harmony == null) return;
            try
            {
                // Removes only OUR patches; anything another mod applied to the same methods
                // stays exactly where it was.
                _harmony.UnpatchAll(HarmonyId);
                TwaLog.Info("Harmony patches removed.");
            }
            catch (Exception e)
            {
                TwaLog.Error("Failed to remove Harmony patches.", e);
            }
            finally
            {
                _harmony = null;
            }
        }

        /// <summary>
        /// Derives Modules/TacticalWarfareAI/ModuleData from this assembly's own location, so
        /// there is no dependency on TaleWorlds.ModuleManager and no hard-coded install path.
        /// </summary>
        private static string ResolveModuleDataDirectory()
        {
            try
            {
                string dll = typeof(SubModule).Assembly.Location;
                // .../Modules/TacticalWarfareAI/bin/Win64_Shipping_Client/TacticalWarfareAI.dll
                string binDir = Path.GetDirectoryName(dll);
                if (string.IsNullOrEmpty(binDir)) return string.Empty;

                string moduleRoot = Path.GetFullPath(Path.Combine(binDir, ".." + Path.DirectorySeparatorChar + ".."));
                return Path.Combine(moduleRoot, "ModuleData");
            }
            catch (Exception e)
            {
                TwaLog.Error("Could not resolve the ModuleData directory.", e);
                return string.Empty;
            }
        }
    }
}
