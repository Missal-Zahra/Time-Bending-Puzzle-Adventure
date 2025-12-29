using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameFrameWork
{
    public class GameEnemy : Enemy
    {
        // Constructor: movement strategy inject karna
        public GameEnemy(IMovement movementStrategy)
        {
            Movement = movementStrategy;
        }

        // Draw method: Enemy ka visual
        public override void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.Red, Bounds); // simple red rectangle
        }

        // Optional: on collision reaction
        public override void OnCollision(GameObject other)
        {
            if (other is Bullet) // Agar bullet hit kare
                IsActive = false;

            if (other is TimeAgent player) // Player se collide
                player.Health -= 10;
        }
    }
}
