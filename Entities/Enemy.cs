using System.Drawing;

namespace GameFrameWork
{
    public class Enemy : GameObject
    {
        public bool HasHitPlayer = false;



        public int DeathTimer = 20;

        public IMovement Movement { get; set; }

        public override void Update(GameTime gameTime)
        {
            if (Movement != null)
                Movement.Move(this, gameTime);

            if (!IsActive)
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

