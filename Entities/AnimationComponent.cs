using System;
using System.Drawing;
using System.Collections.Generic;

namespace GameFrameWork
{
    public class AnimationComponent
    {
        private Image[] frames;
        private int currentIndex = 0;
        public int FrameDelay { get; set; } = 6;
        public bool IsImmune { get; set; } = false;
        private int counter = 0;

        public AnimationComponent(Image[] frames, int frameDelay = 6)
        {
            this.frames = frames;
            this.FrameDelay = frameDelay;
        }

        public void Update()
        {
            if (GameFrameWork.Core.AbilitySettings.IsTimeStopped && !IsImmune)
                return;

            counter++;
            if (counter >= FrameDelay)
            {
                counter = 0;
                currentIndex++;
                if (currentIndex >= frames.Length)
                    currentIndex = 0;
            }
        }

        public void Reset()
        {
            currentIndex = 0;
            counter = 0;
        }

        public Image CurrentFrame
        {
            get { return frames[currentIndex]; }
        }
    }
}

