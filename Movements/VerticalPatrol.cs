using System.Drawing;

namespace GameFrameWork
{
    public class VerticalPatrol : IMovement
    {
        private float topBound, bottomBound;
        private float speed = 2f;
        private int direction = 1; // 1 = down, -1 = up

        public VerticalPatrol(float top, float bottom, float speed = 2f)
        {
            topBound = top;
            bottomBound = bottom;
            this.speed = speed;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            obj.Position = new PointF(obj.Position.X, obj.Position.Y + speed * direction);
            
            if (obj.Position.Y <= topBound) 
                direction = 1;
            if (obj.Position.Y + obj.Size.Height >= bottomBound) 
                direction = -1;
        }
    }
}
