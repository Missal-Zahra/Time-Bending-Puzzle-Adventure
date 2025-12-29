using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameFrameWork
{
    public class PatrolMovement : IMovement
    {
        private float leftBound;
        private float rightBound;
        private float speed = 2f;

        public PatrolMovement(float left, float right)
        {
            leftBound = left;
            rightBound = right;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            // Set horizontal velocity
            obj.Velocity = new PointF(speed, obj.Velocity.Y);

            // Check bounds
            if (obj.Position.X < leftBound)
                speed = Math.Abs(speed); // move right
            else if (obj.Position.X + obj.Size.Width > rightBound)
                speed = -Math.Abs(speed); // move left
        }
    }
}
