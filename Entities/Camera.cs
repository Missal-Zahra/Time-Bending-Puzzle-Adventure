using System.Drawing;

namespace GameFrameWork
{
    public class Camera
    {
        public float OffsetX { get; private set; }

        public void Follow(GameObject target, int screenWidth)
        {
            // player ko screen ke center me rakhna
            OffsetX = target.Position.X - screenWidth / 2;
        }

        public PointF Apply(PointF worldPosition)
        {
            return new PointF(
                worldPosition.X - OffsetX,
                worldPosition.Y
            );
        }
    }
}
