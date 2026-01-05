using System;
using System.Drawing;

namespace GameFrameWork
{
    public class RandomPatrol : IMovement
    {
        private float leftBound, rightBound, topBound, bottomBound;
        private float speed = 1.5f;
        private float directionX = 0;
        private float directionY = 0;
        private Random random = new Random();
        private int changeDirectionCooldown = 0;
        private int changeInterval = 120; // Change direction every ~2 seconds

        public RandomPatrol(float left, float right, float top, float bottom, float speed = 1.5f)
        {
            leftBound = left;
            rightBound = right;
            topBound = top;
            bottomBound = bottom;
            this.speed = speed;
            PickRandomDirection();
        }

        private void PickRandomDirection()
        {
            // Random direction between -1 and 1 for both X and Y
            directionX = (float)(random.NextDouble() * 2 - 1);
            directionY = (float)(random.NextDouble() * 2 - 1);
            
            // Normalize to maintain consistent speed
            float magnitude = (float)Math.Sqrt(directionX * directionX + directionY * directionY);
            if (magnitude > 0)
            {
                directionX /= magnitude;
                directionY /= magnitude;
            }
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            // Move in current direction
            obj.Position = new PointF(
                obj.Position.X + directionX * speed,
                obj.Position.Y + directionY * speed
            );

            // Bounce off bounds
            if (obj.Position.X <= leftBound || obj.Position.X + obj.Size.Width >= rightBound)
                directionX *= -1;
            if (obj.Position.Y <= topBound || obj.Position.Y + obj.Size.Height >= bottomBound)
                directionY *= -1;

            // Clamp to bounds
            obj.Position = new PointF(
                Math.Max(leftBound, Math.Min(obj.Position.X, rightBound - obj.Size.Width)),
                Math.Max(topBound, Math.Min(obj.Position.Y, bottomBound - obj.Size.Height))
            );

            // Randomly change direction
            changeDirectionCooldown++;
            if (changeDirectionCooldown >= changeInterval)
            {
                PickRandomDirection();
                changeDirectionCooldown = 0;
            }
        }
    }
}
