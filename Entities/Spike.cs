using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameFrameWork.Entities
{

    // ✅ Trap (damage object)
    public class Spike : GameObject
    {
        public Spike(float x, float y, float w, float h) { Position = new PointF(x, y); Size = new SizeF(w, h); IsRigidBody = true; }
        public override void Draw(Graphics g)
        {
            g.FillPolygon(Brushes.DarkRed, new PointF[]
            {
                new PointF(Position.X, Position.Y + Size.Height),
                new PointF(Position.X + Size.Width/2, Position.Y),
                new PointF(Position.X + Size.Width, Position.Y + Size.Height)
            });
        }
        public override void OnCollision(GameObject other) { if (other is TimeAgent p) p.Health -= 20; }
    }
}
