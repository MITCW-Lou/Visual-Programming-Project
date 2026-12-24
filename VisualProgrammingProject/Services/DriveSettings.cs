using System;
using System.IO;
using System.Text.Json;

namespace VisualProgrammingProject.Services
{
    public sealed class DriveSettings
    {
        public string CredentialsPath { get; init; } = "";
        public string FolderId { get; init; } = "";

        public static DriveSettings Load()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string? folderId = Environment.GetEnvironmentVariable("SMARTSTAY_DRIVE_FOLDER_ID");
            string? cred = Environment.GetEnvironmentVariable("SMARTSTAY_DRIVE_CREDENTIALS");

            string file = Path.Combine(baseDir, "drive.settings.json");
            if (File.Exists(file))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                if (string.IsNullOrWhiteSpace(folderId) &&
                    doc.RootElement.TryGetProperty("FolderId", out var f))
                    folderId = f.GetString();
                if (string.IsNullOrWhiteSpace(cred) &&
                    doc.RootElement.TryGetProperty("CredentialsPath", out var c))
                    cred = c.GetString();
            }

            if (string.IsNullOrWhiteSpace(cred)) cred = "credentials.json";

            return new DriveSettings
            {
                FolderId = folderId ?? "",
                CredentialsPath = Path.IsPathRooted(cred) ? cred : Path.Combine(baseDir, cred)
            };
        }
    }
}