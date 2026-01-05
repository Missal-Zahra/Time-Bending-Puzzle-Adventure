using System;

namespace GameFrameWork.Core
{
    public static class AbilitySettings
    {
        public static bool IsTimeStopped { get; set; } = false;
        public static float Energy { get; set; } = 100f;
        public static float MaxEnergy { get; } = 100f;

        public static void Reset()
        {
            IsTimeStopped = false;
        }
    }
}
