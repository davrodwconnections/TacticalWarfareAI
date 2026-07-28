using TacticalWarfareAI.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Spacing
{
    /// <summary>
    /// FEATURE 4 — spatial awareness, agent half. (The formation half lives in
    /// <see cref="Tactics.FormationReactionController"/>, which widens unit spacing on contact.)
    ///
    /// HOOKED API
    ///   Mission.GetNearbyAllyAgentsCount(Vec2, float, Team)  - native broad-phase count
    ///   Mission.GetNearbyEnemyAgents(Vec2, float, Team, MBList&lt;Agent&gt;)
    ///   Agent.ImmediateEnemy                                 - free "am I actually fighting?" test
    ///   Agent.UpdateAgentProperties()                        - re-runs the stat model
    ///
    /// HOW THE VALUE ACTUALLY LANDS
    ///   We cannot write AgentDrivenProperties from here: UpdateAgentProperties() re-runs the
    ///   stat model and would clobber it. So this class writes an INTENT into
    ///   <see cref="AgentTuningStore"/> and then asks the agent to refresh; the postfix in
    ///   Patches.AgentStatCalculateModelPatch reads that intent and applies it after the model
    ///   has finished. UpdateAgentProperties() is the expensive part, which is why the caller
    ///   budgets how many of these may happen per pass.
    ///
    /// The two knobs being biased:
    ///   AiMoveEnemySideTimeValue            - how much the bot works around its enemy instead
    ///                                         of shoving straight at him. This is the anti-blob
    ///                                         and the surround-the-isolated-man behaviour.
    ///   AiMinimumDistanceToContinueFactor   - how close it insists on getting. Combined with
    ///                                         the weapon-reach term in the postfix, spearmen
    ///                                         hold the point out and swordsmen step inside.
    /// </summary>
    internal sealed class SpacingController
    {
        private const float ContactRadius = 6f;

        private readonly MBList<Agent> _scratch = new MBList<Agent>();

        /// <summary>Read-only link to feature 14, so a settled duel can suppress the circling bias.</summary>
        private readonly Combat.EngagementController _engagement;

        public SpacingController(Combat.EngagementController engagement)
        {
            _engagement = engagement;
        }

        /// <returns>true if an (expensive) stat refresh was issued for this agent.</returns>
        public bool Evaluate(Mission mission, Agent agent)
        {
            // Cheap gate first: an agent with no immediate enemy is marching, not fighting.
            Agent immediate = agent.ImmediateEnemy;
            if (immediate == null || !immediate.IsActive())
            {
                return ClearIfNeeded(agent);
            }

            Team team = agent.Team;
            if (team == null) return ClearIfNeeded(agent);

            Vec2 pos = agent.Position.AsVec2;

            // GetNearbyAllyAgentsCount counts the agent itself, hence the -1.
            int packedAllies = mission.GetNearbyAllyAgentsCount(pos, TwaSettings.BlobRadius, team) - 1;
            bool blobbed = packedAllies >= TwaSettings.BlobAllyThreshold;

            int localAllies = mission.GetNearbyAllyAgentsCount(pos, ContactRadius, team) - 1;

            _scratch.Clear();
            mission.GetNearbyEnemyAgents(pos, ContactRadius, team, _scratch);
            int localEnemies = CountLiveHumans(_scratch);

            bool surrounding = localEnemies > 0 &&
                               (localAllies - localEnemies) >= TwaSettings.SurroundAdvantage;

            // Only the SPACING group is touched here. Other controllers own the weapon and
            // intent groups for this same agent, and a whole-struct write would wipe them.
            float sideStep = 1f;
            float standoff = 1f;

            // FEATURE 14 interaction. A man settled into a duel should face his opponent, not
            // circle him. Side-stepping was added here as an anti-blob measure, but circling IS
            // part of what makes a melee look like a whirlpool — so once the engagement
            // controller has paired this man off, the swirl-inducing half of this feature stands
            // down and only the standoff distance is kept.
            bool duelling = _engagement != null && _engagement.IsInSettledDuel(agent.Index);

            if (blobbed)
            {
                // Too many friends in arm's reach: stop pushing forward, work sideways instead.
                if (!duelling) sideStep *= 1.80f;
                standoff *= 1.15f;
            }

            if (surrounding && !duelling)
            {
                // We outnumber him locally: spread around him rather than queueing up in front.
                // Suppressed while duelling — feature 14's claim cap is the better answer to
                // "several men on one", and the two would otherwise pull in opposite directions.
                sideStep *= 1.60f;
                standoff *= 0.95f;
            }

            if (!blobbed && !surrounding) return ClearIfNeeded(agent);
            if (AgentTuningStore.SpacingMatches(agent.Index, sideStep, standoff)) return false;

            AgentTuningStore.SetSpacing(agent.Index, sideStep, standoff);
            agent.UpdateAgentProperties(); // stat model runs, then our postfix applies the bias
            return true;
        }

        private static bool ClearIfNeeded(Agent agent)
        {
            if (!AgentTuningStore.IsSpacingSet(agent.Index)) return false;

            AgentTuningStore.ClearSpacing(agent.Index);
            if (agent.IsActive()) agent.UpdateAgentProperties();
            return true;
        }

        private static int CountLiveHumans(MBList<Agent> agents)
        {
            int n = 0;
            for (int i = 0; i < agents.Count; i++)
            {
                Agent a = agents[i];
                if (a != null && a.IsHuman && a.IsActive()) n++;
            }
            return n;
        }
    }
}
