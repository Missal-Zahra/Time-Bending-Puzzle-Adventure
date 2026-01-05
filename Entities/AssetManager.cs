using System;
using System.Drawing;
using System.IO;
using System.Collections.Generic;

namespace GameFrameWork
{
    public static class AssetManager
    {
        private static Dictionary<string, Image> images = new Dictionary<string, Image>();

        public static string GetAssetPath(string fileName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            
            // Try 1: Local Assets folder
            string path = Path.Combine(baseDir, "Assets", fileName);
            if (File.Exists(path)) return path;

            // Try 2: In bin/Assets (common output)
            path = Path.Combine(baseDir, "bin", "Assets", fileName);
            if (File.Exists(path)) return path;

            // Try 3: Climb up to find Assets in project root (for dev)
            DirectoryInfo? dir = new DirectoryInfo(baseDir);
            while (dir != null)
            {
                path = Path.Combine(dir.FullName, "Assets", fileName);
                if (File.Exists(path)) return path;
                dir = dir.Parent;
            }

            return Path.Combine(baseDir, "Assets", fileName); // Default fallback
        }

        public static Image GetImage(string fileName)
        {
            if (images.ContainsKey(fileName))
                return images[fileName];

            string path = GetAssetPath(fileName);
            if (File.Exists(path))
            {
                Image img = Image.FromFile(path);
                images[fileName] = img;
                return img;
            }
            return null!;
        }

        public static void Preload()
        {
            GetImage("player.png");
            GetImage("enemy.png");
            GetImage("gem.png");
            GetImage("sky_layer.png");
            GetImage("mountain_layer.png");
            GetImage("forest_layer.png");
            GetImage("player_run1.png");
            GetImage("player_run2.png");
            GetImage("player_run3.png");
            GetImage("player_run4.png");
            GetImage("player_run5.png");
            GetImage("player_run6.png");
            GetImage("player_run7.png");
        }
    }
}
