using System.Runtime.CompilerServices;

namespace TacticalWarfareAI.Core
{
    /// <summary>
    /// The airlock between this mod and MCM. MCM is an OPTIONAL dependency: with it, settings
    /// live in the in-game menu; without it, the text file keeps working and nothing breaks.
    ///
    /// The mechanism: JIT-compiling a method throws if the method's body mentions a type from
    /// a missing assembly. So <see cref="Register"/> is the only method anywhere that touches
    /// <see cref="McmSettings"/>, it is [NoInlining] so its body can never leak into a caller,
    /// and the caller wraps the CALL in try/catch — catching the type-load failure that the
    /// jitter raises at call time when MCMv5.dll is absent.
    /// </summary>
    internal static class McmIntegration
    {
        /// <summary>
        /// True when MCM picked up the settings page. Purely informational (logging).
        /// </summary>
        public static bool Active { get; private set; }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Register()
        {
            // Touching Instance is what makes MCM create and register the settings object.
            //
            // THE MENU IS READ-ONLY. Every setter in McmSettings discards its value, so MCM
            // hydrating from its saved JSON changes nothing: the text file is the only source
            // of truth, always. This used to be untrue, and the log line below still claimed
            // the menu overrode the file long after that stopped being the case — which is
            // exactly the kind of stale message that sends someone hunting a setting that was
            // never being ignored in the first place.
            var settings = McmSettings.Instance;
            Active = settings != null;

            TwaLog.Info(Active
                ? "MCM detected: features are listed in the Mod Options menu, read-only. The text file remains the only source of settings."
                : "MCM assemblies are present but no settings instance was returned; the text file is in use either way.");
        }
    }
}
