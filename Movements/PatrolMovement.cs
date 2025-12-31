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
        private int direction = 1; // 1 = right, -1 = left

        public PatrolMovement(float left, float right)
        {
            leftBound = left;
            rightBound = right;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            // move
            obj.Position = new PointF(
                obj.Position.X + speed * direction,
                obj.Position.Y
            );

            // 🔄 reverse direction on bounds
            if (obj.Position.X <= leftBound)
                direction = 1;

            if (obj.Position.X + obj.Size.Width >= rightBound)
                direction = -1;
        }
    }
}
