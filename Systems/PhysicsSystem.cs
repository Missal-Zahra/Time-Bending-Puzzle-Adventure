using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GameFrameWork
{
    // 🔹 Physics System (gravity)
    public class PhysicsSystem
    {
        public float Gravity { get; set; } = 0.5f;
        public void Apply(List<GameObject> objects)
        {
            foreach (var obj in objects.OfType<IPhysicsObject>().Where(o => o.HasPhysics))
            {
                if (obj is IMovable movable)
                {
                    float appliedGravity = obj.CustomGravity ?? Gravity;
                    movable.Velocity = new PointF(movable.Velocity.X, movable.Velocity.Y + appliedGravity);

                    if (obj is GameObject gObj)
                        gObj.Position = new PointF(gObj.Position.X + movable.Velocity.X, gObj.Position.Y + movable.Velocity.Y);
                }
            }
        }
    }
}