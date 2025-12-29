using System.Drawing;

namespace GameFrameWork
{
    public class BackgroundLayer
    {
        public Image Image { get; set; }
        public float ScrollSpeed { get; set; } = 0.5f;
        public float XOffset { get; set; } = 0;

        public void Update(float playerSpeed)
        {
            XOffset -= playerSpeed * ScrollSpeed;

            if (XOffset <= -Image.Width)
                XOffset += Image.Width;
        }

        public void Draw(Graphics g, int screenWidth, int screenHeight)
        {
            int count = screenWidth / Image.Width + 2;
            for (int i = 0; i < count; i++)
            {
                g.DrawImage(Image, XOffset + i * Image.Width, 0, Image.Width, screenHeight);
            }
        }
    }
}
