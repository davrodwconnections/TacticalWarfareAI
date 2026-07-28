using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Core
{
    /// <summary>
    /// Maps a troop to a normalised "how good is this fighter" factor in [0, 1].
    ///
    /// We use <see cref="BasicCharacterObject.Level"/> rather than CharacterObject.Tier so the
    /// mod also works in Custom Battle and in total conversions that define their own troop
    /// trees (ROT, TAOM, ...) without taking a dependency on TaleWorlds.CampaignSystem.
    /// </summary>
    internal static class TroopTier
    {
        /// <summary>0 = raw recruit, 1 = elite/hero. Never throws; unknown troops get the floor.</summary>
        public static float SkillFactorOf(Agent agent)
        {
            if (agent == null) return TwaSettings.MinSkillFactor;

            BasicCharacterObject character = agent.Character;
            if (character == null) return TwaSettings.MinSkillFactor;

            // Named lords / companions fight at the top of the curve.
            if (character.IsHero) return 1f;

            int recruit = TwaSettings.RecruitLevel;
            int elite = TwaSettings.EliteLevel;
            if (elite <= recruit) return 1f; // misconfigured; fail towards "skilled" rather than dividing by zero

            float t = (character.Level - recruit) / (float)(elite - recruit);
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;

            float floor = TwaSettings.MinSkillFactor;
            return floor + (1f - floor) * t;
        }

        /// <summary>Coarse tier bucket 0..6, handy for logging and for step-wise behaviour.</summary>
        public static int TierOf(Agent agent)
        {
            float f = SkillFactorOf(agent);
            int tier = (int)(f * 6f + 0.001f);
            return tier < 0 ? 0 : (tier > 6 ? 6 : tier);
        }
    }
}
