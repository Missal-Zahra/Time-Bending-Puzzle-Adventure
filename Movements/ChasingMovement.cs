using System;
using System.Drawing;

namespace GameFrameWork
{
    public class ChasingMovement : IMovement
    {
        private GameObject target;
        private float speed = 1.5f;

        public ChasingMovement(GameObject target, float speed = 1.5f)
        {
            this.target = target;
            this.speed = speed;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            if (target == null || !target.IsActive) return;

            // Calculate direction to target
            float deltaX = target.Position.X - obj.Position.X;
            float deltaY = target.Position.Y - obj.Position.Y;
            float distance = (float)Math.Sqrt(deltaX * deltaX + deltaY * deltaY);

            if (distance > 5) // Don't chase if very close
            {
                // Normalize and apply speed
                float dirX = deltaX / distance;
                float dirY = deltaY / distance;

                obj.Position = new PointF(
                    obj.Position.X + dirX * speed,
                    obj.Position.Y + dirY * speed
                );
            }
        }
    }
}
