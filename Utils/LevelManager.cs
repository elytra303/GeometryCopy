using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using GeometryCopy.Models;

namespace GeometryCopy.Utils
{
    public static class LevelManager
    {
        public static string LevelsFolder => Path.Combine(AppContext.BaseDirectory, "Levels");

        public static List<string> GetLevelFiles()
        {
            Directory.CreateDirectory(LevelsFolder);
            return Directory.GetFiles(LevelsFolder, "*.json").OrderBy(f => f).ToList();
        }

        public static LevelData Load(string path)
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<LevelData>(json) ?? new LevelData();
        }

        public static void Save(LevelData level, string path)
        {
            Directory.CreateDirectory(LevelsFolder);
            var json = JsonSerializer.Serialize(level, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public static string SuggestNewPath(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var safe = string.Concat(name.Select(c => invalid.Contains(c) ? '_' : c)).Trim();
            if (string.IsNullOrWhiteSpace(safe)) safe = "level";
            var path = Path.Combine(LevelsFolder, safe + ".json");

            // avoid overwriting a different existing level with the same generated name
            int counter = 2;
            while (File.Exists(path))
            {
                path = Path.Combine(LevelsFolder, $"{safe}_{counter}.json");
                counter++;
            }
            return path;
        }
    }
}
