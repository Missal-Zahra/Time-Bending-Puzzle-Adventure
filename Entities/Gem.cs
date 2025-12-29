using EZInput;
using GameFrameWork.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GameFrameWork.Entities
{
    // ✅ Collectible / PowerUp
    public class Gem : PowerUp
    {
        public Gem(float x, float y) { Position = new PointF(x, y); Size = new SizeF(30, 30); }
        public override void Draw(Graphics g) { g.FillEllipse(Brushes.DeepSkyBlue, Bounds); }
        public override void OnCollision(GameObject other)
        {
            if (other is TimeAgent player) { player.Score += 10; player.Health += 5; IsActive = false; }
        }
    }
}
