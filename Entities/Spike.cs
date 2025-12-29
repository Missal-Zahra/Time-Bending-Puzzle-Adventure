using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameFrameWork
{

    // ✅ Trap (damage object)
    public class Spike : GameObject
    {
        public Spike(float x, float y, float width, float height)
        {
            Position = new PointF(x, y);
            Size = new SizeF(width, height);
            IsRigidBody = true; // Player can't fall through
        }

        public override void Draw(Graphics g)
        {
            g.FillPolygon(Brushes.DarkRed, new PointF[]
            {
                new PointF(Position.X, Position.Y + Size.Height),
                new PointF(Position.X + Size.Width/2, Position.Y),
                new PointF(Position.X + Size.Width, Position.Y + Size.Height)
            }); // simple triangle spike
        }

        public override void OnCollision(GameObject other)
        {
            if (other is TimeAgent player)
            {
                player.Health -= 20; // player lose health
            }
        }
    }
}