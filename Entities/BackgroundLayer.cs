using System.Drawing;

namespace GameFrameWork
{
    public class BackgroundLayer
    {
        private Image? image;
        private TextureBrush? brush;
        public Image Image 
        { 
            get => image!; 
            set 
            { 
                 image = value; 
                 if (image != null)
                 {
                     brush = new TextureBrush(image);
                     brush.WrapMode = System.Drawing.Drawing2D.WrapMode.Tile;
                 }
            } 
        }
        public float ScrollSpeed { get; set; } = 0.5f;

        public void Draw(Graphics g, float cameraOffset, int screenWidth, int screenHeight)
        {
            if (brush == null) return;

            float x = -(cameraOffset * ScrollSpeed) % image!.Width;
            
            brush.ResetTransform();
            brush.TranslateTransform(x, 0);
            g.FillRectangle(brush, 0, 0, screenWidth, screenHeight);
        }
    }
}
