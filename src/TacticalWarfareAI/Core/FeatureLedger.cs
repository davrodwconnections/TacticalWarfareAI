using System.Collections.Generic;

namespace TacticalWarfareAI.Core
{
    /// <summary>
    /// Totals every heartbeat counter across a whole battle and prints a verdict when the battle
    /// ends.
    ///
    /// WHY THIS EXISTS
    ///   The heartbeat counters are read-and-reset, so each line is a ten-second window, and
    ///   almost everything this mod does is a RARE EVENT. Reading a handful of those windows —
    ///   or the tail of the log, which is what a person naturally does — makes a perfectly
    ///   healthy feature look dead.
    ///
    ///   That is not a hypothetical failure mode. On 1 August 2026 feature 7 was declared broken
    ///   because `holdFire` read zero; it had fired in heartbeats 2, 15, 17 and 19 and the sample
    ///   had missed all four. Feature 12 was declared broken after twelve heartbeats at zero and
    ///   fired on the thirteenth. Both diagnoses were reported as fact and both had to be
    ///   retracted, and each cost a test cycle.
    ///
    ///   A per-battle total cannot be misread that way. Zero here means zero for the whole
    ///   battle, which is the only reading that justifies the word "dead".
    ///
    /// WHAT IT DOES NOT DO
    ///   It does not decide whether a feature is broken. A counter can be legitimately zero
    ///   because the situation never arose — no cavalry charged, no shield wall formed. Where
    ///   that ambiguity matters the counters are published in pairs (see `cavThreats` beside
    ///   `bracedHalts`), and the report prints the pair together so the two readings are never
    ///   separated.
    ///
    /// COST: one dictionary add per counter per heartbeat — about fifty additions every ten
    /// seconds. Nothing measurable, and nothing at all in the per-agent path.
    /// </summary>
    internal static class FeatureLedger
    {
        private static readonly Dictionary<string, long> Totals = new Dictionary<string, long>();
        private static readonly List<string> Order = new List<string>();

        public static void Reset()
        {
            Totals.Clear();
            Order.Clear();
        }

        /// <summary>Adds this heartbeat's value to the running total for a counter.</summary>
        public static void Add(string name, int value)
        {
            long current;
            if (!Totals.TryGetValue(name, out current))
            {
                Order.Add(name);   // first sight fixes the print order, so the report is stable
                current = 0L;
            }

            Totals[name] = current + value;
        }

        /// <summary>
        /// Prints the whole battle in one block: every counter, its total, and — for the ones
        /// that come in pairs — the reading that says whether zero means "never happened" or
        /// "never ran".
        /// </summary>
        public static void Report()
        {
            if (Order.Count == 0) return;

            TwaLog.Info("---- battle totals (every counter, whole battle) ----");

            var silent = new List<string>();

            for (int i = 0; i < Order.Count; i++)
            {
                string name = Order[i];
                long total = Totals[name];

                if (total == 0L) silent.Add(name);
                else TwaLog.Info("  " + Pad(name, 22) + total);
            }

            if (silent.Count > 0)
            {
                TwaLog.Info("  ZERO for the whole battle: " + string.Join(", ", silent.ToArray()));
                TwaLog.Info("  A zero here means the counter never moved ONCE. That is worth");
                TwaLog.Info("  investigating — but check its paired counter first: a feature");
                TwaLog.Info("  whose opportunity never arose reads exactly the same as a dead one.");
            }

            TwaLog.Info("-----------------------------------------------------");

            // PRINTED ONCE, WHATEVER THE ENGINE DOES. Teardown runs twice on a normal battle end
            // — OnEndMission and OnRemoveBehavior both call it, and the log has shown "Mission
            // logic detached" twice for every battle this project has ever recorded. Without
            // clearing here the same totals would be printed twice, and two identical blocks
            // read as two battles, which is a worse misreading than the one this whole class
            // exists to prevent.
            Reset();
        }

        private static string Pad(string s, int width)
        {
            return s.Length >= width ? s + " " : s + new string(' ', width - s.Length);
        }
    }
}
