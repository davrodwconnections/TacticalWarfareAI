using System;
using System.IO;
using System.Text;

namespace TacticalWarfareAI.Core
{
    /// <summary>
    /// Minimal file logger. We deliberately do NOT use TaleWorlds' InformationManager here:
    /// this code runs inside Harmony patches and mission ticks, where popping UI messages
    /// (or throwing) would be worse than the bug being reported.
    ///
    /// Writes to: %USERPROFILE%\Documents\Mount and Blade II Bannerlord\Logs\TacticalWarfareAI.log
    /// </summary>
    public static class TwaLog
    {
        private const string Prefix = "[TacticalWarfareAI] ";
        private static readonly object Gate = new object();
        private static string _logPath;
        private static bool _disabled;

        public static void Initialize()
        {
            try
            {
                string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string dir = Path.Combine(docs, Path.Combine("Mount and Blade II Bannerlord", "Logs"));
                Directory.CreateDirectory(dir);
                _logPath = Path.Combine(dir, "TacticalWarfareAI.log");

                // Truncate on each game start so the file cannot grow without bound.
                File.WriteAllText(_logPath, Prefix + "session started " + DateTime.Now.ToString("u") + Environment.NewLine, Encoding.UTF8);
            }
            catch
            {
                _disabled = true; // no writable location: log silently becomes a no-op
            }
        }

        public static void Info(string message)
        {
            Write("INFO  ", message);
        }

        public static void Debug(string message)
        {
            if (!TwaSettings.VerboseLogging) return;
            Write("DEBUG ", message);
        }

        public static void Error(string message, Exception e = null)
        {
            Write("ERROR ", e == null ? message : message + " :: " + e);
        }

        private static void Write(string level, string message)
        {
            if (_disabled || _logPath == null) return;
            try
            {
                lock (Gate)
                {
                    File.AppendAllText(_logPath,
                        DateTime.Now.ToString("HH:mm:ss.fff") + " " + level + message + Environment.NewLine,
                        Encoding.UTF8);
                }
            }
            catch
            {
                _disabled = true;
            }
        }
    }
}
