using System.Drawing;

namespace GameFrameWork
{
    public class Enemy : GameObject
    {
        public IMovement? Movement { get; set; } = null;
        public int DeathTimer = 20;

        public override void Update(GameTime gameTime)
        {
            if (IsActive)
                Movement?.Move(this, gameTime);
            else
            {
                DeathTimer--;
                if (DeathTimer <= 0)
                    IsActive = false;
            }

            base.Update(gameTime);
        }

        public override void OnCollision(GameObject other) { }
    }
}

