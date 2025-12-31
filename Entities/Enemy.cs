using System.Drawing;
namespace GameFrameWork
{
    public class Enemy : GameObject
    {
        public IMovement? Movement { get; set; }

        public override void Update(GameTime gameTime)
        {
            // movement strategy decides movement
            Movement?.Move(this, gameTime);

            // base update ONLY applies physics if any
            base.Update(gameTime);
        }

        public override void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.Red, Bounds);
        }

        public override void OnCollision(GameObject other)
        {
            if (other is Bullet)
                IsActive = false;
        }
    }
}
