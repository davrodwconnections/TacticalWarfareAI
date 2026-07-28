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
            // Touching Instance is what makes MCM create, register and hydrate the settings
            // object from its saved JSON — each property setter writes into TwaSettings, so
            // by the time this line returns the menu's values are live.
            var settings = McmSettings.Instance;
            Active = settings != null;

            TwaLog.Info(Active
                ? "MCM detected: settings registered in the Mod Options menu (saved menu values now override the text file)."
                : "MCM assemblies are present but no settings instance was returned; using the text file.");
        }
    }
}
