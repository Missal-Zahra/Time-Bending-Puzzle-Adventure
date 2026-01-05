using System.Drawing;

namespace GameFrameWork.Entities
{
    public class GameEnemy : Enemy
    {
        public GameEnemy(IMovement move) { Movement = move; }
        public override void Draw(Graphics g) { g.FillRectangle(Brushes.Red, Bounds); }
        public override void OnCollision(GameObject other)
        {
            if (other is TimeAgent p) p.Health -= 10;
        }
    }
}
