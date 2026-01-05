using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GameFrameWork
{
    public class PhysicsSystem
    {
        public float Gravity { get; set; } = 1.2f; // Extreme snappiness

        public void Apply(List<GameObject> objects, CollisionSystem collisions)
        {
            const int steps = 4; // Sub-stepping for smoothness
            
            // OPTIMIZATION: Use for-loop instead of LINQ for zero allocations per frame
            for (int i = 0; i < objects.Count; i++)
            {
                var obj = objects[i];
                if (!obj.IsActive || !obj.HasPhysics) continue;

                // TIME STOP LOGIC: Skip all objects except the player and designated time-immune agents
                bool isPlayer = obj is GameFrameWork.Entities.TimeAgent;
                if (GameFrameWork.Core.AbilitySettings.IsTimeStopped && !isPlayer && !obj.IsTimeImmune)
                    continue;

                for (int s = 0; s < steps; s++)
                {
                    float effectiveGravity = Gravity;
                    if (isPlayer && Math.Abs(obj.Velocity.Y) < 3.0f && !((GameFrameWork.Entities.TimeAgent)obj).IsOnGround)
                        effectiveGravity *= 0.4f;

                    obj.Velocity = new PointF(
                        obj.Velocity.X,
                        obj.Velocity.Y + (effectiveGravity / steps)
                    );

                    obj.Position = new PointF(
                        obj.Position.X + (obj.Velocity.X / steps),
                        obj.Position.Y + (obj.Velocity.Y / steps)
                    );

                    collisions.CheckSingleAgainstAll(obj, objects); 
                }
            }
        }
    }

}
