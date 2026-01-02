using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GameFrameWork
{
    public class PhysicsSystem
    {
        public float Gravity { get; set; } = 0.5f;

        public void Apply(List<GameObject> objects)
        {
            foreach (var obj in objects.Where(o => o.HasPhysics))
            {
                obj.Velocity = new PointF(obj.Velocity.X, obj.Velocity.Y + Gravity);
                obj.Position = new PointF(obj.Position.X + obj.Velocity.X, obj.Position.Y + obj.Velocity.Y);
            }
        }
    }
}
