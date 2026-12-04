using System;
using System.Collections.Generic;
using System.IO;

namespace SeaBattle
{
    /// <summary>
    /// Per-user settings stored in %APPDATA%\SeaBattle\settings.ini.
    /// Missing file means English UI and the dark theme.
    /// </summary>
    internal static class AppSettings
    {
        public static string Language = "en";
        public static string Theme = "dark";

        private static string SettingsPath()
        {
            string root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if (root == null || root.Length == 0)
                root = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(Path.Combine(root, "SeaBattle"), "settings.ini");
        }

        public static void Load()
        {
            Language = "en";
            Theme = "dark";
            try
            {
                string path = SettingsPath();
                if (!File.Exists(path))
                {
                    Save();
                    return;
                }
                string[] lines = File.ReadAllLines(path);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";"))
                        continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0)
                        continue;
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string value = line.Substring(eq + 1).Trim().ToLowerInvariant();
                    if (key == "language" && (value == "en" || value == "ru"))
                        Language = value;
                    else if (key == "theme" && (value == "dark" || value == "light"))
                        Theme = value;
                }
            }
            catch
            {
                Language = "en";
                Theme = "dark";
            }
        }

        public static void Save()
        {
            try
            {
                string path = SettingsPath();
                string directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);
                File.WriteAllText(path,
                    "language=" + Language + Environment.NewLine +
                    "theme=" + Theme + Environment.NewLine);
            }
            catch
            {
            }
        }
    }
}
