using System;
using System.IO;
using System.Collections.Generic;

namespace GameFrameWork
{
    public static class GameDataManager
    {
        private static string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "save.txt");
        private static string historyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "history.txt");

        public static void SaveData(int score, int level, int maxLevel = 1, int gems = 0)
        {
            try
            {
                // Current progress save (overwrites)
                string content = $"{score},{level},{maxLevel},{gems}";
                File.WriteAllText(savePath, content);
            }
            catch { }
        }

        public static void LogSession(int score, int level)
        {
            try
            {
                // Detailed history log (appends)
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | Score: {score} | Level: {level}";
                File.AppendAllLines(historyPath, new[] { logEntry });
            }
            catch { }
        }

        public static void LoadData(out int score, out int level, out int maxLevel, out int gems)
        {
            score = 0;
            level = 1;
            maxLevel = 1;
            gems = 0;

            if (!File.Exists(savePath)) return;

            try
            {
                string[] parts = File.ReadAllText(savePath).Split(',');
                if (parts.Length >= 2)
                {
                    score = int.Parse(parts[0]);
                    level = int.Parse(parts[1]);
                    if (parts.Length >= 3) maxLevel = int.Parse(parts[2]);
                    if (parts.Length >= 4) gems = int.Parse(parts[3]);
                }
            }
            catch { }
        }

        public static List<string> GetHistory()
        {
            if (!File.Exists(historyPath)) return new List<string>();
            try
            {
                return new List<string>(File.ReadAllLines(historyPath));
            }
            catch { return new List<string>(); }
        }
    }
}
