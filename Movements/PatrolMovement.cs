using System.Drawing;

namespace GameFrameWork
{
    public class PatrolMovement : IMovement
    {
        private float leftBound, rightBound;
        private float speed = 2f;
        private int direction = 1;

        public PatrolMovement(float left, float right)
        {
            leftBound = left;
            rightBound = right;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            obj.Position = new PointF(obj.Position.X + speed * direction, obj.Position.Y);
            if (obj.Position.X <= leftBound) direction = 1;
            if (obj.Position.X + obj.Size.Width >= rightBound) direction = -1;
        }
    }
}
