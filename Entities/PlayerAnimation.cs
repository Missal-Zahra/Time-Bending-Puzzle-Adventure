using System.Drawing;

namespace GameFrameWork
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

