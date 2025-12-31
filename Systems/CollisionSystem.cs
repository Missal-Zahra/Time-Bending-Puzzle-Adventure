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
                        // 🔴 YAHAN overlap rectangle BANAYA
                        RectangleF overlap = RectangleF.Intersect(a.Bounds, b.Bounds);

                        if (overlap.Width > 0 && overlap.Height > 0)
                        {
                            // a = ground, b = player
                            if (a.IsRigidBody && b is Player player)
                            {
                                player.Position = new PointF(
                                    player.Position.X,
                                    a.Bounds.Top - player.Size.Height
                                );

                                player.Velocity = new PointF(player.Velocity.X, 0);
                                player.IsOnGround = true;
                            }

                            // b = ground, a = player
                            if (b.IsRigidBody && a is Player player2)
                            {
                                player2.Position = new PointF(
                                    player2.Position.X,
                                    b.Bounds.Top - player2.Size.Height
                                );

                                player2.Velocity = new PointF(player2.Velocity.X, 0);
                                player2.IsOnGround = true;
                            }
                        }

                        a.OnCollision((GameObject)b);
                        b.OnCollision((GameObject)a);
                    }
                }
            }
        }
    }
}




