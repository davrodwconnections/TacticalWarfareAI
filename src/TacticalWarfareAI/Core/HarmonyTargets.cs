using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace TacticalWarfareAI.Core
{
    /// <summary>
    /// Helper for patching VIRTUAL methods safely.
    ///
    /// Why this exists: Harmony rewrites one concrete method body. Patching
    /// <c>AgentStatCalculateModel.UpdateAgentStats</c> (the abstract-ish base declaration)
    /// does nothing for a call that virtually dispatches to
    /// <c>SandboxAgentStatCalculateModel.UpdateAgentStats</c>, because the override has
    /// its own body. The same applies to <c>TacticComponent.TickOccasionally</c>, which
    /// every concrete tactic (TacticCharge, TacticDefensiveLine, TacticFullScaleAttack, ...)
    /// overrides.
    ///
    /// So instead of guessing which subclass the game (or another mod) is using, we
    /// enumerate every loaded, non-abstract subclass that DECLARES the method and patch
    /// each body. Types that do not declare it inherit the base body, which we patch too.
    /// </summary>
    internal static class HarmonyTargets
    {
        /// <summary>
        /// Returns every concrete method body that could be executed for
        /// <paramref name="methodName"/> on <paramref name="baseType"/> or any of its
        /// currently-loaded subclasses.
        /// </summary>
        public static List<MethodInfo> AllImplementationsOf(Type baseType, string methodName, Type[] parameters)
        {
            var results = new List<MethodInfo>();
            var seen = new HashSet<MethodInfo>();

            void TryAdd(Type t)
            {
                MethodInfo m;
                try
                {
                    m = AccessTools.DeclaredMethod(t, methodName, parameters);
                }
                catch
                {
                    return; // malformed type from a broken third-party assembly
                }

                // Abstract declarations have no body, and extern/native methods cannot be patched.
                if (m == null || m.IsAbstract || m.GetMethodBody() == null) return;
                if (seen.Add(m)) results.Add(m);
            }

            TryAdd(baseType);

            foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                // Harmony's own generated assemblies throw on GetTypes(); skip them outright.
                if (asm.IsDynamic) continue;

                Type[] types;
                try
                {
                    types = asm.GetTypes();
                }
                catch (ReflectionTypeLoadException rtle)
                {
                    types = rtle.Types ?? new Type[0];
                }
                catch
                {
                    continue;
                }

                for (int i = 0; i < types.Length; i++)
                {
                    Type t = types[i];
                    if (t == null || t == baseType) continue;
                    if (t.IsAbstract || t.IsInterface || t.IsGenericTypeDefinition) continue;
                    if (!baseType.IsAssignableFrom(t)) continue;
                    TryAdd(t);
                }
            }

            return results;
        }

        /// <summary>
        /// Applies the given patches to every implementation found. Each patch is wrapped
        /// individually: one incompatible subclass (usually from another mod) must never
        /// prevent the rest from being patched.
        ///
        /// THE FINALIZER IS NOT OPTIONAL for our patches, even though Harmony treats it as
        /// such. Both of our re-entry counters are incremented in a prefix and decremented in
        /// the postfix — but Harmony SKIPS the postfix when the original method throws, so a
        /// single exception anywhere in the patched method (including one raised by a
        /// completely different mod's override) leaked the counter by one, permanently. The
        /// counter then sat at 1, every later call saw "I am a nested call" and returned
        /// without doing anything, and the feature was dead for the rest of the session. The
        /// guard that was supposed to catch this only fired above a depth of 8, which a
        /// stuck-at-one counter never reaches. A finalizer runs whether or not the original
        /// threw, so the decrement belongs there and nowhere else.
        /// </summary>
        /// <returns>Number of methods successfully patched.</returns>
        public static int PatchAllImplementations(
            Harmony harmony,
            Type baseType,
            string methodName,
            Type[] parameters,
            HarmonyMethod prefix,
            HarmonyMethod postfix,
            HarmonyMethod finalizer = null)
        {
            List<MethodInfo> targets = AllImplementationsOf(baseType, methodName, parameters);
            int patched = 0;

            foreach (MethodInfo target in targets)
            {
                try
                {
                    harmony.Patch(target, prefix, postfix, null, finalizer);
                    patched++;
                    TwaLog.Debug("Patched " + target.DeclaringType?.FullName + "." + target.Name);
                }
                catch (Exception e)
                {
                    TwaLog.Error("Could not patch " + target.DeclaringType?.FullName + "." + target.Name, e);
                }
            }

            if (patched == 0)
            {
                TwaLog.Error("No implementations of " + baseType.Name + "." + methodName +
                             " could be patched. That feature will be inactive.");
            }

            return patched;
        }
    }
}
