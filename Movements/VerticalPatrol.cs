using EZInput;
using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstDesktopApp.Movements
{
    internal class VerticalPatrol : IMovement
    {

        private float topBound;
        private float bottomBound;
        private float speed;

        public VerticalPatrol(float top, float bottom, float speed = 2f)
        {
            topBound = top;
            bottomBound = bottom;
            this.speed = speed;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            obj.Position = new PointF(obj.Position.X, obj.Position.Y + speed);

            if (obj.Position.Y < topBound)
            {
                obj.Position = new PointF(obj.Position.X, topBound);
                speed = Math.Abs(speed); // Move down
            }
            else if (obj.Position.Y > bottomBound)
            {
                obj.Position = new PointF(obj.Position.X, bottomBound);
                speed = -Math.Abs(speed); // Move up
            }

        }
    }
}
