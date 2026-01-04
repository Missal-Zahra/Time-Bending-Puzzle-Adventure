using System;
using System.Drawing;
using System.Collections.Generic;

namespace GameFrameWork
{
    public class AnimationComponent
    {
        private Image[] frames;
        private int currentIndex = 0;
        private int frameDelay;
        private int counter = 0;

        public AnimationComponent(Image[] frames, int frameDelay = 6)
        {
            this.frames = frames;
            this.frameDelay = frameDelay;
        }

        public void Update()
        {
            counter++;
            if (counter >= frameDelay)
            {
                counter = 0;
                currentIndex++;
                if (currentIndex >= frames.Length)
                    currentIndex = 0;
            }
        }

        public Image CurrentFrame
        {
            get { return frames[currentIndex]; }
        }
    }
}

