using System.Drawing;

namespace GameFrameWork
{
    public class Camera
    {
        public float OffsetX { get; private set; }
   

        public void Follow(GameObject target, int screenWidth)
        {
             // Smooth Lerp for fluid movement
             float targetX = target.Position.X - screenWidth / 3;
             if (targetX < 0) targetX = 0;
             
             OffsetX += (targetX - OffsetX) * 0.1f;
        }

        public PointF Apply(PointF worldPosition)
        {
            return new PointF(worldPosition.X - OffsetX, worldPosition.Y);
        }
    }
}
