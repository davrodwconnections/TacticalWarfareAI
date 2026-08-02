using System;
using System.Collections.Generic;
using TacticalWarfareAI.Core;
using TacticalWarfareAI.Tactics;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Patches
{
    /// <summary>
    /// FEATURE 26, second half — the formation's decision, expressed on the engine's own scale.
    ///
    /// PATCHED: <c>BehaviorComponent.GetAiWeight()</c> on every loaded non-abstract subclass.
    /// Postfix only. It scales a score the engine already computed; it never invents one, never
    /// skips the original, and never touches a behaviour the mod has no opinion about.
    ///
    /// HOW THE ENGINE'S DECISION LAYER ACTUALLY WORKS. Each formation holds a set of
    /// BehaviorComponents. FormationAI.FindBestBehavior asks each for a weight and activates the
    /// winner. That is where "charge or hold or fall back" is really decided, and until v3 this
    /// mod had no vote in it at all — it waited for the engine to decide, then overrode the
    /// result by seizing the formation's MovementOrder. Two systems steering, which is how a mod
    /// produces men who walk in place.
    ///
    /// Now the mod votes. FormationMindset decides what the formation should be doing; this turns
    /// that into a multiplier; FindBestBehavior still picks. If the engine has an overwhelming
    /// reason to do something else, it wins — and it should, because it can see things this mod
    /// does not, like a siege ladder or a broken wall.
    ///
    /// WHY MULTIPLY AND NOT SET. A multiplier keeps every relative judgement the engine made
    /// inside a category. Charging a formation that is already routed still outweighs charging one
    /// that is fresh, because the engine scored those differently and we scaled both. Setting a
    /// flat weight would throw all of that away and replace the engine's tactical reading with a
    /// constant — which is the mistake of reimplementing the layer rather than steering it.
    ///
    /// WHY THE FACTORS ARE NOT SAVAGE. AttackOnDecide was copied straight from RBM at RBM's own
    /// value and made the armies stare at each other across the field: "se estan mirando de lejos".
    /// That is what happens when a mod's opinion overwhelms the engine's. The defaults here move
    /// the odds; they do not decide the vote alone. A behaviour the engine scored near zero stays
    /// near zero however hard we favour it.
    ///
    /// SIEGE BEHAVIOURS ARE DELIBERATELY UNTOUCHED. Assaulting walls, using ladders, manning
    /// machines and holding a keep are decisions about geometry this mod cannot see, and TWA has
    /// never been tested in a siege. They classify as Neutral and pass straight through.
    /// </summary>
    internal static class BehaviorWeightPatch
    {
        /// <summary>What a behaviour is FOR, from the point of view of a tactical decision.</summary>
        private enum Kind
        {
            /// <summary>No opinion — passed through untouched.</summary>
            Neutral = 0,
            /// <summary>Closing with the enemy and hitting them.</summary>
            Aggressive,
            /// <summary>Standing on ground and receiving.</summary>
            Holding,
            /// <summary>Giving ground, in order.</summary>
            Withdrawing,
            /// <summary>Going round rather than through.</summary>
            Flanking,
            /// <summary>Closing up on friends.</summary>
            Rallying,
        }

        /// <summary>
        /// Classification cache. GetAiWeight is called by FindBestBehavior for every behaviour of
        /// every formation, so the hot path must be a dictionary hit and nothing else — no string
        /// comparison, no reflection, no allocation. Types are stable for the process, so this is
        /// populated once and never invalidated.
        /// </summary>
        private static readonly Dictionary<Type, Kind> KindOfType = new Dictionary<Type, Kind>();

        private static int _scaled;
        private static bool _disarmed;
        private static int _failures;
        private const int MaxFailures = 10;

        public static void Reset()
        {
            _scaled = 0;
            _failures = 0;
            _disarmed = false;
            // KindOfType is intentionally NOT cleared: it is keyed by Type, which does not change
            // between missions, and rebuilding it every battle would be pure waste.
        }

        public static int TakeScaled()
        {
            int n = _scaled;
            _scaled = 0;
            return n;
        }

        public static void GetAiWeightPostfix(BehaviorComponent __instance, ref float __result)
        {
            if (_disarmed) return;
            if (!TwaSettings.EnableFormationMindset) return;
            if (__instance == null) return;

            // A behaviour the engine has already ruled out stays ruled out. Scaling zero is zero,
            // but scaling a negative weight would flip its sign and promote it.
            if (__result <= 0f) return;

            try
            {
                Formation f = __instance.Formation;
                if (f == null) return;

                Mindset mindset = FormationMindset.Of(f);
                if (mindset == Mindset.None) return;

                Kind kind = KindOf(__instance.GetType());
                if (kind == Kind.Neutral) return;

                float factor = FactorFor(mindset, kind);
                if (factor == 1f) return;

                __result *= factor;
                _scaled++;
            }
            catch (Exception e)
            {
                _failures++;
                TwaLog.Error("GetAiWeight postfix failed (" + _failures + "/" + MaxFailures + ")", e);
                if (_failures >= MaxFailures)
                {
                    _disarmed = true;
                    TwaLog.Error("Disarming BehaviorWeightPatch for the rest of this session.");
                }
            }
        }

        /// <summary>
        /// The table. Read it as: "a formation that has decided X should be more inclined to do Y".
        ///
        /// The favour and the discouragement are separate settings on purpose. Making a formation
        /// keener to fall back is a different decision from making it unwilling to charge, and
        /// tuning them together is how a mod ends up with armies that will not engage.
        /// </summary>
        private static float FactorFor(Mindset mindset, Kind kind)
        {
            float up = TwaSettings.MindsetFavour;
            float down = TwaSettings.MindsetDiscourage;

            switch (mindset)
            {
                case Mindset.Engage:
                    if (kind == Kind.Aggressive) return up;
                    if (kind == Kind.Withdrawing) return down;
                    return 1f;

                case Mindset.Hold:
                    if (kind == Kind.Holding) return up;
                    if (kind == Kind.Aggressive) return down;
                    return 1f;

                case Mindset.FallBack:
                    if (kind == Kind.Withdrawing) return up;
                    if (kind == Kind.Aggressive) return down;
                    return 1f;

                case Mindset.FlankLeft:
                case Mindset.FlankRight:
                    if (kind == Kind.Flanking) return up;
                    // NOT discouraged. If the engine cannot find a way round — no room, no
                    // navmesh, an enemy already there — the formation must still be willing to go
                    // straight in. A flank that cannot happen must not become a formation standing
                    // still, which is exactly the failure mode this whole rewrite exists to end.
                    return 1f;

                case Mindset.Rally:
                    if (kind == Kind.Rallying) return up;
                    if (kind == Kind.Aggressive) return down;
                    return 1f;

                default:
                    return 1f;
            }
        }

        /// <summary>
        /// Classifies a behaviour by type name, once, then caches it.
        ///
        /// BY NAME AND NOT BY TYPE REFERENCE, deliberately. Half of these classes are internal to
        /// TaleWorlds.MountAndBlade and cannot be named from here without reflection, and another
        /// mod's custom behaviour — RBM's, for instance — will not be in any list this mod could
        /// have written in advance. An unrecognised behaviour classifies as Neutral and is left
        /// exactly alone, which is the right answer for something we know nothing about.
        /// </summary>
        private static Kind KindOf(Type t)
        {
            Kind known;
            if (KindOfType.TryGetValue(t, out known)) return known;

            Kind kind = Classify(t.Name);
            KindOfType[t] = kind;
            return kind;
        }

        private static Kind Classify(string name)
        {
            // Siege and multiplayer first: these must never be caught by the broader matches below.
            if (name.Contains("Siege") || name.Contains("Wall") || name.Contains("Castle") ||
                name.Contains("Keep") || name.Contains("Ladder") || name.Contains("MurderHole") ||
                name.Contains("SergeantMP") || name.Contains("SallyOut"))
            {
                return Kind.Neutral;
            }

            switch (name)
            {
                case "BehaviorCharge":
                case "BehaviorTacticalCharge":
                case "BehaviorAdvance":
                    return Kind.Aggressive;

                case "BehaviorDefend":
                case "BehaviorDefensiveRing":
                case "BehaviorHoldHighGround":
                case "BehaviorStop":
                case "BehaviorShootFromCliff":
                case "BehaviorFireFromInfantryCover":
                    return Kind.Holding;

                case "BehaviorPullBack":
                case "BehaviorRetreat":
                    return Kind.Withdrawing;

                case "BehaviorFlank":
                case "BehaviorVanguard":
                case "BehaviorProtectFlank":
                    return Kind.Flanking;

                case "BehaviorRegroup":
                case "BehaviorReserve":
                case "BehaviorProtectGeneral":
                case "BehaviorCavalryScreen":
                    return Kind.Rallying;

                default:
                    return Kind.Neutral;
            }
        }
    }
}
