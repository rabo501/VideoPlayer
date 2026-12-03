using System;
using System.Diagnostics;
using System.IO;

namespace VideoPlayer
{
    /// <summary>
    /// Minimal local diagnostics for failures that must not interrupt cleanup or startup.
    /// Log entries contain operation names and exception types, never exception messages
    /// or device credentials.
    /// </summary>
    internal static class ApplicationDiagnostics
    {
        private static readonly object Sync = new();

        public static void WriteFailure(string operation, Exception? exception = null)
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {operation}; exception={exception?.GetType().FullName ?? "none"}{Environment.NewLine}";
            try
            {
                string directory = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "VideoPlayer", "logs");
                Directory.CreateDirectory(directory);
                lock (Sync)
                    File.AppendAllText(Path.Combine(directory, "application.log"), entry);
            }
            catch (Exception logException)
            {
                Debug.WriteLine($"{entry}Diagnostic write failed: {logException.GetType().FullName}");
            }
        }
    }
}
