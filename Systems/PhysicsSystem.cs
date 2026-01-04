using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GameFrameWork
{
    public class PhysicsSystem
    {
        public float Gravity { get; set; } = 0.6f;

        public void Apply(List<GameObject> objects)
        {
            foreach (var obj in objects.OfType<GameObject>().Where(o => o.HasPhysics))
            {
                obj.Velocity = new PointF(
                    obj.Velocity.X,
                    obj.Velocity.Y + Gravity
                );
            }
        }
    }

}
