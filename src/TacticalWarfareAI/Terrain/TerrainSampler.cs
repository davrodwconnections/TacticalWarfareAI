using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TacticalWarfareAI.Terrain
{
    /// <summary>
    /// FEATURE 6 helper: cheap heightmap queries for "is there better ground near here?".
    ///
    /// Everything goes through <c>Scene.GetTerrainHeight(Vec2)</c>, which reads the scene's
    /// terrain heightmap — no physics, no raycasts. One candidate search costs ~30 height
    /// lookups and runs at the formation-pass cadence (default 0.75 s) for a handful of
    /// formations, so it never shows up in a profile.
    ///
    /// Deliberate simplification: height advantage is used as a proxy for line of sight.
    /// On heightmap terrain, standing above the enemy almost always means seeing them, and
    /// the alternative (raycasting every candidate) costs orders of magnitude more.
    /// </summary>
    internal static class TerrainSampler
    {
        /// <summary>Candidates whose immediate surroundings drop more than this are cliff edges — rejected.</summary>
        private const float MaxCliffDrop = 6f;

        /// <summary>Neighbour distance (m) used by the cliff check.</summary>
        private const float CliffProbeStep = 4f;

        private const int Bearings = 8;

        /// <summary>
        /// Scans two rings (radius/2 and radius, 8 bearings each) around <paramref name="center"/>
        /// and returns the highest spot that
        ///   * is at least <paramref name="minAdvantage"/> metres above the centre,
        ///   * is not below <paramref name="floorHeight"/> (pass the enemy's ground height so
        ///     archers never trade down to ground the enemy already overlooks; float.MinValue to skip),
        ///   * is not a cliff edge.
        /// Returns false when the local terrain is effectively flat — the common case.
        /// </summary>
        public static bool TryFindHighGround(Scene scene, Vec2 center, float radius, float minAdvantage,
                                             float floorHeight, out Vec2 result, out float resultHeight)
        {
            result = center;
            float centerHeight = scene.GetTerrainHeight(center);
            resultHeight = centerHeight;

            float bestHeight = centerHeight + minAdvantage;
            bool found = false;

            for (int ring = 1; ring <= 2; ring++)
            {
                float r = radius * (ring / 2f);

                for (int b = 0; b < Bearings; b++)
                {
                    float angle = b * (6.2831853f / Bearings);
                    Vec2 candidate = new Vec2(center.x + r * MathF.Cos(angle),
                                              center.y + r * MathF.Sin(angle));

                    float h = scene.GetTerrainHeight(candidate);
                    if (h < bestHeight || h < floorHeight) continue;
                    if (IsCliffEdge(scene, candidate, h)) continue;

                    bestHeight = h;
                    result = candidate;
                    resultHeight = h;
                    found = true;
                }
            }

            return found;
        }

        /// <summary>Height of the terrain under a formation position.</summary>
        public static float HeightAt(Scene scene, Vec2 position)
        {
            return scene.GetTerrainHeight(position);
        }

        /// <summary>
        /// True when any 4-neighbour of the candidate sits far enough below it to suggest the
        /// spot is the lip of a cliff or a steep crag. Formations ordered onto those either
        /// string out along the edge or fail to path there at all.
        /// </summary>
        private static bool IsCliffEdge(Scene scene, Vec2 point, float pointHeight)
        {
            for (int i = 0; i < 4; i++)
            {
                Vec2 probe = point;
                switch (i)
                {
                    case 0: probe.x += CliffProbeStep; break;
                    case 1: probe.x -= CliffProbeStep; break;
                    case 2: probe.y += CliffProbeStep; break;
                    default: probe.y -= CliffProbeStep; break;
                }

                if (pointHeight - scene.GetTerrainHeight(probe) > MaxCliffDrop) return true;
            }

            return false;
        }
    }
}
