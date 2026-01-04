using System;
using System.IO;
using System.Media;

namespace GameFrameWork
{
    public static class SoundManager
    {
        private static SoundPlayer bgPlayer;
        private static SoundPlayer jumpPlayer;
        private static SoundPlayer gemPlayer;
        private static SoundPlayer hitPlayer;
        private static SoundPlayer runPlayer;

        static SoundManager()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            bgPlayer = new SoundPlayer(Path.Combine(basePath, "Assets/bg.wav"));
            jumpPlayer = new SoundPlayer(Path.Combine(basePath, "Assets/jump.wav"));
            gemPlayer = new SoundPlayer(Path.Combine(basePath, "Assets/gem.wav"));
            hitPlayer = new SoundPlayer(Path.Combine(basePath, "Assets/hit.wav"));
            runPlayer = new SoundPlayer(Path.Combine(basePath, "Assets/run.wav"));
        }

        public static void PlayBg()
        {
            try { bgPlayer.PlayLooping(); } catch { }
        }
        public static void StopBg()
        {
            try { bgPlayer.Stop(); } catch { }
        }

        public static void PlayJump()
        {
            try { jumpPlayer.Play(); } catch { }
        }

        public static void PlayGem()
        {
            try { gemPlayer.Play(); } catch { }
        }

        public static void PlayHit()
        {
            try { hitPlayer.Play(); } catch { }
        }

        public static void PlayRun()
        {
            // SoundPlayer cannot loop run while playing BG concurrently
            try { runPlayer.PlayLooping(); } catch { }
        }
        public static void StopRun()
        {
            try { runPlayer.Stop(); } catch { }
        }
    }
}
