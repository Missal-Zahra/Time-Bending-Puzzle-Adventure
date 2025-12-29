using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameFrameWork
{
    // ✅ Collectible / PowerUp
    public class Gem : PowerUp
    {
        public Gem(float x, float y)
        {
            Position = new PointF(x, y);
            Size = new SizeF(30, 30);
        }

        public override void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.DeepSkyBlue, Bounds); // blue glowing gem
        }

        public override void OnCollision(GameObject other)
        {
            if (other is TimeAgent player)
            {
                player.Score += 10;      // score increase
                player.Health += 5;      // health bonus
                IsActive = false;        // remove gem from scene
            }
        }
    }
}
