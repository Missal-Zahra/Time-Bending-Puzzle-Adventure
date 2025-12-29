using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstDesktopApp.Entities
{
    public class PlayerAnimation
    {
        private int currentFrame = 0;
        private int totalFrames;
        private Image[] frames;

        public PlayerAnimation(Image[] frames)
        {
            this.frames = frames;
            totalFrames = frames.Length;
        }

        public void Draw(Graphics g, RectangleF bounds)
        {
            g.DrawImage(frames[currentFrame], bounds);
            currentFrame = (currentFrame + 1) % totalFrames;
        }
    }
}
