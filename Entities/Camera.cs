using System.Drawing;

namespace GameFrameWork
{
    public class Camera
    {
        public float OffsetX { get; private set; }

        public void Follow(GameObject target, int screenWidth)
        {
            OffsetX = target.Position.X - screenWidth / 2;
            if (OffsetX < 0) OffsetX = 0;
        }

        public PointF Apply(PointF worldPosition)
        {
            return new PointF(worldPosition.X - OffsetX, worldPosition.Y);
        }
    }
}
