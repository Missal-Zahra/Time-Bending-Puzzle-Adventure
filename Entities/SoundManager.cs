using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace GameFrameWork
{
    public static class SoundManager
    {
        [DllImport("winmm.dll")]
        private static extern long mciSendString(string command, StringBuilder? returnValue, int returnLength, IntPtr winHandle);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern int GetShortPathName(string lpszLongPath, StringBuilder lpszShortPath, int cchBuffer);

        private static string bgAlias = "bg";
        private static string runAlias = "run";
        private static string menuAlias = "menu";
        private static string victoryAlias = "victory";
        private static string loseAlias = "lose";

        static SoundManager()
        {
            Initialize(); // Keep static for safety, but allow explicit call
        }

        public static string GetAssetPath(string fileName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string path = Path.Combine(baseDir, "Assets", fileName);
            if (File.Exists(path)) return path;

            DirectoryInfo? dir = new DirectoryInfo(baseDir);
            while (dir != null)
            {
                path = Path.Combine(dir.FullName, "Assets", fileName);
                if (File.Exists(path)) return path;
                dir = dir.Parent;
            }
            return path;
        }

        public static void Initialize()
        {
            mciSendString("close all", null, 0, IntPtr.Zero);

            Open(GetAssetPath("bg.wav"), bgAlias);
            Open(GetAssetPath("jump.wav"), "jump");
            Open(GetAssetPath("gem.wav"), "gem");
            Open(GetAssetPath("hit.wav"), "hit");
            Open(GetAssetPath("run.wav"), runAlias);
            Open(GetAssetPath("menusound.wav"), menuAlias);
            Open(GetAssetPath("victorysound.wav"), victoryAlias);
            Open(GetAssetPath("losesound.wav"), loseAlias);
        }

        private static void Open(string path, string alias)
        {
            if (!File.Exists(path)) return;

            // Get Short Path to avoid any issues with spaces or special characters
            StringBuilder shortPath = new StringBuilder(260);
            GetShortPathName(path, shortPath, shortPath.Capacity);
            string sp = shortPath.ToString();

            // Ensure the alias is closed before opening
            mciSendString($"close {alias}", null, 0, IntPtr.Zero);
            
            // Using "mpegvideo" type is often more robust for looping background sounds in MCI
            string type = (alias == bgAlias || alias == menuAlias) ? "type mpegvideo" : "type waveaudio";
            mciSendString($"open \"{sp}\" {type} alias {alias}", null, 0, IntPtr.Zero);
        }

        public static void PlayLevelMusic(int level)
        {
            mciSendString($"stop {bgAlias}", null, 0, IntPtr.Zero);
            mciSendString($"play {bgAlias} from 0 repeat", null, 0, IntPtr.Zero);
        }

        public static void PlayBg() => PlayLevelMusic(1);
        public static void StopBg() => mciSendString($"stop {bgAlias}", null, 0, IntPtr.Zero);

        public static void PlayJump() => PlaySfx("jump");
        public static void PlayGem() => PlaySfx("gem");
        public static void PlayHit() => PlaySfx("hit");

        private static void PlaySfx(string alias)
        {
            mciSendString($"stop {alias}", null, 0, IntPtr.Zero);
            mciSendString($"play {alias} from 0", null, 0, IntPtr.Zero);
        }

        public static void PlayRun()
        {
            mciSendString($"play {runAlias} from 0 repeat", null, 0, IntPtr.Zero);
        }

        public static void StopRun()
        {
            mciSendString($"stop {runAlias}", null, 0, IntPtr.Zero);
        }

        public static void PlayMenu()
        {
            mciSendString("stop all", null, 0, IntPtr.Zero);
            mciSendString($"play {menuAlias} from 0 repeat", null, 0, IntPtr.Zero);
        }

        public static void PlayVictory()
        {
            mciSendString("stop all", null, 0, IntPtr.Zero);
            mciSendString($"play {victoryAlias} from 0", null, 0, IntPtr.Zero);
        }

        public static void PlayLose()
        {
            mciSendString("stop all", null, 0, IntPtr.Zero);
            mciSendString($"play {loseAlias} from 0", null, 0, IntPtr.Zero);
        }

        public static void Cleanup()
        {
            mciSendString("close all", null, 0, IntPtr.Zero);
        }
    }
}
