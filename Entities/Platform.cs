using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameFrameWork
{
    // ✅ Platform: Static object jahan player ya enemy stand kar sakte
    public class Platform : GameObject
    {
        public Platform(float x, float y, float width, float height)
        {
            Position = new PointF(x, y);
            Size = new SizeF(width, height);
            IsRigidBody = true;   // Rigid body → player iske andar fall nahi karega
        }

        public override void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.SaddleBrown, Bounds); // brown platform
        }
    }
}
