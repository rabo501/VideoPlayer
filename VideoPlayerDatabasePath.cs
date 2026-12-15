using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace VideoPlayer
{
    /// <summary>
    /// Keeps the portable database beside the application when possible. Installed
    /// applications in protected folders use the per-user data directory instead.
    /// Existing databases are copied with SQLite's backup API and the source is retained.
    /// </summary>
    internal static class VideoPlayerDatabasePath
    {
        public static string Resolve(string? preferredDirectory = null)
        {
            if (preferredDirectory != null)
            {
                string explicitDatabase = Path.Combine(Path.GetFullPath(preferredDirectory), "VideoPlayer.db");
                Directory.CreateDirectory(Path.GetDirectoryName(explicitDatabase)!);
                return explicitDatabase;
            }

            string installDirectory = Path.GetFullPath(AppContext.BaseDirectory);
            string installDatabase = Path.Combine(installDirectory, "VideoPlayer.db");
            string userDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VideoPlayer");
            string userDatabase = Path.Combine(userDirectory, "VideoPlayer.db");
            string fallbackMarker = Path.Combine(userDirectory, "database-location-fallback");

            // Once this application instance fell back, keep using that database if
            // folder permissions later change. Explicit paths (used by isolated callers
            // and tests) retain their original semantics above.
            if (File.Exists(fallbackMarker))
                return userDatabase;

            try
            {
                Directory.CreateDirectory(installDirectory);
                string probe = Path.Combine(installDirectory, $".videoplayer-write-{Guid.NewGuid():N}.tmp");
                using (new FileStream(probe, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { }
                File.Delete(probe);
                return installDatabase;
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
                Directory.CreateDirectory(userDirectory);
                if (File.Exists(installDatabase))
                    BackupExistingDatabase(installDatabase, userDatabase);
                File.WriteAllText(fallbackMarker, "1");
                ApplicationDiagnostics.WriteFailure("Application database uses the per-user data folder because the install folder is not writable", ex);
                return userDatabase;
            }
        }

        private static void BackupExistingDatabase(string sourcePath, string destinationPath)
        {
            if (File.Exists(destinationPath))
                return;

            using var source = new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = sourcePath,
                Mode = SqliteOpenMode.ReadOnly
            }.ToString());
            source.Open();

            using var destination = new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = destinationPath,
                Mode = SqliteOpenMode.ReadWriteCreate
            }.ToString());
            destination.Open();
            source.BackupDatabase(destination);
        }
    }
}
