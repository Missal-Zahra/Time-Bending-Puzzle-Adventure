using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GameFrameWork
{
    public class CollisionSystem
    {
        public void Check(List<GameObject> objects)
        {
            var collidables = objects.OfType<ICollidable>().ToList();

            foreach (var a in collidables)
            {
                foreach (var b in collidables)
                {
                    if (a == b) continue;

                    if (a.Bounds.IntersectsWith(b.Bounds))
                    {
                        // Vertical collision
                        if (a.IsRigidBody && b is Player playerB)
                        {
                            playerB.Position = new PointF(playerB.Position.X, a.Position.Y - playerB.Size.Height);
                            playerB.Velocity = new PointF(playerB.Velocity.X, 0);
                            playerB.IsOnGround = true;
                        }

                        if (b.IsRigidBody && a is Player playerA)
                        {
                            playerA.Position = new PointF(playerA.Position.X, b.Position.Y - playerA.Size.Height);
                            playerA.Velocity = new PointF(playerA.Velocity.X, 0);
                            playerA.IsOnGround = true;
                        }

                        a.OnCollision((GameObject)b);
                        b.OnCollision((GameObject)a);
                    }
                }
            }
        }
    }
}



