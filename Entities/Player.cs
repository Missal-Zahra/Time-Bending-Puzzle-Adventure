using System.Drawing;

namespace GameFrameWork
{
    public class Player : GameObject
    {
        public bool IsOnGround { get; set; } = false;
        public int Health { get; set; } = 100;
        public int Score { get; set; } = 0;

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }

        public override void OnCollision(GameObject other)
        {
            if (other is Enemy)
            {
                Health -= 10;
                GameForm.Instance.TriggerDamageEffects();
            }
        }
    }
}