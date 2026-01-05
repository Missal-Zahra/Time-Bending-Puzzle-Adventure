using System.Drawing;

namespace GameFrameWork
{
    public class HorizontalPatrol : IMovement
    {
        private float leftBound, rightBound;
        private float speed = 2f;
        private int direction = 1;

        public HorizontalPatrol(float left, float right, float speed = 2f)
        {
            leftBound = left;
            rightBound = right;
            this.speed = speed;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            obj.Position = new PointF(obj.Position.X + speed * direction, obj.Position.Y);
            
            if (obj.Position.X <= leftBound) 
                direction = 1;
            if (obj.Position.X + obj.Size.Width >= rightBound) 
                direction = -1;
        }
    }
}
