using System.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EZInput;
namespace GameFrameWork.Entities

{
    public class GameEnemy : Enemy
    {
        public GameEnemy(IMovement move) { Movement = move; }
        public override void Draw(Graphics g) { g.FillRectangle(Brushes.Red, Bounds); }
        public override void OnCollision(GameObject other)
        {
            if (other is Bullet) IsActive = false;
            if (other is TimeAgent p) p.Health -= 10;
        }
    }
}

