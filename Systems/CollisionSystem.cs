using System.Collections.Generic;
using System.Drawing;
using System.Linq;
namespace GameFrameWork
{
    // 🔹 Collision System
    public class CollisionSystem
    {
        public void Check(List<GameObject> objects)
        {
            var collidables = objects.OfType<ICollidable>().ToList();

            for (int i = 0; i < collidables.Count; i++)
            {
                for (int j = i + 1; j < collidables.Count; j++)
                {
                    if (collidables[i].Bounds.IntersectsWith(collidables[j].Bounds))
                    {
                        var a = (GameObject)collidables[i];
                        var b = (GameObject)collidables[j];

                        // 🔹 Simple overlap resolution
                        var overlap = RectangleF.Intersect(a.Bounds, b.Bounds);
                        if (overlap.Width > 0 && overlap.Height > 0)
                        {
                            if (a.IsRigidBody && !b.IsRigidBody)
                            {
                                // push b
                                if (overlap.Width < overlap.Height)
                                    b.Position = new PointF(b.Position.X + overlap.Width, b.Position.Y);
                                else
                                    b.Position = new PointF(b.Position.X, b.Position.Y + overlap.Height);
                                b.Velocity = PointF.Empty;
                            }
                            else if (b.IsRigidBody && !a.IsRigidBody)
                            {
                                if (overlap.Width < overlap.Height)
                                    a.Position = new PointF(a.Position.X + overlap.Width, a.Position.Y);
                                else
                                    a.Position = new PointF(a.Position.X, a.Position.Y + overlap.Height);
                                a.Velocity = PointF.Empty;
                            }
                        }

                        // 🔹 Notify objects about collision
                        collidables[i].OnCollision((GameObject)collidables[j]);
                        collidables[j].OnCollision((GameObject)collidables[i]);
                    }
                }
            }
        }
    }
}