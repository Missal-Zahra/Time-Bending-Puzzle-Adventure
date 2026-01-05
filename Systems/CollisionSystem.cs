using GameFrameWork.Entities;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;

namespace GameFrameWork
{
    public class CollisionSystem
    {
        public void Check(List<GameObject> objects)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                var a = objects[i];
                if (!a.IsActive) continue;

                for (int j = i + 1; j < objects.Count; j++)
                {
                    var b = objects[j];
                    if (!b.IsActive) continue;
                    
                    ProcessPair(a, b);
                }
            }
        }

        public void CheckSingleAgainstAll(GameObject obj, List<GameObject> sceneObjects)
        {
            if (!obj.IsActive) return;

            foreach (var other in sceneObjects)
            {
                if (obj == other || !other.IsActive) continue;
                ProcessPair(obj, other);
            }
        }

        private void ProcessPair(GameObject a, GameObject b)
        {
            if (!a.Bounds.IntersectsWith(b.Bounds)) return;

            RectangleF overlap = RectangleF.Intersect(a.Bounds, b.Bounds);

            // Player ↔ Ground
            if (a is TimeAgent player && b.IsRigidBody)
                ResolveGround(player, b, overlap);
            else if (b is TimeAgent player2 && a.IsRigidBody)
                ResolveGround(player2, a, overlap);

            // Player ↔ Enemy
            else if (a is TimeAgent p && b is Enemy e)
                ResolvePlayerEnemy(p, e, overlap);
            else if (b is TimeAgent p2 && a is Enemy e2)
                ResolvePlayerEnemy(p2, e2, overlap);

            a.OnCollision(b);
            b.OnCollision(a);
        }

        private void ResolveGround(TimeAgent player, GameObject ground, RectangleF overlap)
        {
            if (player.Velocity.Y >= 0 && overlap.Height < overlap.Width)
            {
                player.Position = new PointF(
                    player.Position.X,
                    ground.Position.Y - player.Size.Height
                );

                player.Velocity = new PointF(player.Velocity.X, 0);
                player.IsOnGround = true;
                player.JumpsRemaining = player.MaxJumps;
            }
        }





       private void ResolvePlayerEnemy(TimeAgent player, Enemy enemy, RectangleF overlap)
{
    if (!enemy.IsActive) return;

    float playerBottom = player.Position.Y + player.Size.Height;
    float enemyTop = enemy.Position.Y;

    // Player jumps ON enemy
    if (player.Velocity.Y > 0 && playerBottom <= enemyTop + 10)
    {
        enemy.IsActive = false;
        player.Score += 10;
        player.Velocity = new PointF(player.Velocity.X, -8);
    }
    else
    {
        if (!enemy.HasHitPlayer)   // ✅ SOUND ONLY ONCE
        {
            SoundManager.PlayHit();
            enemy.HasHitPlayer = true;
        }

        player.Health -= 5;
        player.Velocity = new PointF(
            player.Position.X < enemy.Position.X ? -5 : 5,
            -5
        );
    }
}


    }
}










