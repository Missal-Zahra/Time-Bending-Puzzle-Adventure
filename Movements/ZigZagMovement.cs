using System.Drawing;

namespace GameFrameWork
{
    public class ZigZagMovement : IMovement
    {
        private float leftBound, rightBound, topBound, bottomBound;
        private float speedX = 2f;
        private float speedY = 1.5f;
        private int directionX = 1;
        private int directionY = 1;

        public ZigZagMovement(float left, float right, float top, float bottom, float speedX = 2f, float speedY = 1.5f)
        {
            leftBound = left;
            rightBound = right;
            topBound = top;
            bottomBound = bottom;
            this.speedX = speedX;
            this.speedY = speedY;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            obj.Position = new PointF(
                obj.Position.X + speedX * directionX, 
                obj.Position.Y + speedY * directionY
            );
            
            // Bounce off horizontal bounds
            if (obj.Position.X <= leftBound) 
                directionX = 1;
            if (obj.Position.X + obj.Size.Width >= rightBound) 
                directionX = -1;
            
            // Bounce off vertical bounds
            if (obj.Position.Y <= topBound) 
                directionY = 1;
            if (obj.Position.Y + obj.Size.Height >= bottomBound) 
                directionY = -1;
        }
    }
}
