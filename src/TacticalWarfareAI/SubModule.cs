using System;
using System.IO;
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
            TwaLog.Info("Tactical Warfare AI v1.3.0 loading.");
            TwaSettings.Load(ResolveModuleDataDirectory());

            if (TwaSettings.EnableCombatFatigue && !TwaSettings.EnableMeleeSkillScaling)
            {
                TwaLog.Info("EnableCombatFatigue has no effect while EnableMeleeSkillScaling " +
                            "is false: fatigue works by lowering that feature's skill factor.");
            }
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
            // Its failure mode is "MCM is not installed", which is supported, not fatal —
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
                                                     nameof(AgentStatCalculateModelPatch.UpdateAgentStatsPostfix))));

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
                                                     nameof(TacticComponentPatch.TickOccasionallyPostfix))));

            TwaLog.Info("Harmony ready: " + statPatches + " stat-model implementation(s), " +
                        tacticPatches + " tactic implementation(s) patched.");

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
        /// Only real combat missions get it — conversations, the arena lobby, hideout intros and
        /// the character-creation scenes have nothing for it to do.
        /// </summary>
        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);

            if (mission == null) return;
            if (mission.CombatType != Mission.MissionCombatType.Combat) return;
            // EVERY feature that keeps per-mission state must be listed here, not just the
            // agent-level ones: the mission logic registered below is the only thing that
            // resets the controllers between battles. Miss one and its statics carry the
            // previous battle's clock into the next one, silently disabling it (the pass
            // gate sees a future timestamp) until that much time has elapsed again.
            if (!TwaSettings.EnableTargetPrioritization &&
                !TwaSettings.EnableSpacingControl &&
                !TwaSettings.EnableCombatFatigue &&
                !TwaSettings.EnableFormationIntelligence &&
                !TwaSettings.EnablePositioning &&
                !TwaSettings.EnableFireDiscipline &&
                !TwaSettings.EnableWeaponChoice &&
                !TwaSettings.EnableCombatHesitation &&
                !TwaSettings.EnableOpponentReading &&
                !TwaSettings.EnableAntiCavalrySpear &&
                !TwaSettings.EnableMoraleShock &&
                !TwaSettings.EnableCavalryCycle) return;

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
