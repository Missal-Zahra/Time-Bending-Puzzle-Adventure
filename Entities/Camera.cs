using System.Drawing;

namespace GameFrameWork
{
    public class Camera
    {
        public float OffsetX { get; private set; }
   

        public void Follow(GameObject target, int screenWidth)
        {
             // Direct assignment like original
             OffsetX = target.Position.X - screenWidth / 3;
             if (OffsetX < 0) OffsetX = 0;
        }

        public PointF Apply(PointF worldPosition)
        {
            return new PointF(worldPosition.X - OffsetX, worldPosition.Y);
        }
    }
}
