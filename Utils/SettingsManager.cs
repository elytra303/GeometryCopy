using System;
using System.IO;
using System.Text.Json;
using GeometryCopy.Models;

namespace GeometryCopy.Utils
{
    public static class SettingsManager
    {
        private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "settings.json");

        public static PlayerSettings Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var json = File.ReadAllText(FilePath);
                    var settings = JsonSerializer.Deserialize<PlayerSettings>(json);
                    if (settings != null) return settings;
                }
            }
            catch
            {
                // ignore, fall back to defaults
            }
            return new PlayerSettings();
        }

        public static void Save(PlayerSettings settings)
        {
            try
            {
                var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch
            {
                // ignore write errors
            }
        }
    }
}
