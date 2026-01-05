using System.Drawing;

namespace GameFrameWork
{
    public class JumpingMovement : IMovement
    {
        private float groundY;
        private float velocityY = 0;
        private float gravity = 0.6f;
        private float jumpPower = -10f;
        private int jumpCooldown = 0;
        private int jumpInterval = 60; // Jump every 60 frames (~1 second at 60fps)
        private bool isOnGround = true;

        public JumpingMovement(float groundY, float jumpPower = -10f, int jumpInterval = 60)
        {
            this.groundY = groundY;
            this.jumpPower = jumpPower;
            this.jumpInterval = jumpInterval;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            // Apply gravity
            velocityY += gravity;
            obj.Position = new PointF(obj.Position.X, obj.Position.Y + velocityY);

            // Ground check
            if (obj.Position.Y + obj.Size.Height >= groundY)
            {
                obj.Position = new PointF(obj.Position.X, groundY - obj.Size.Height);
                velocityY = 0;
                isOnGround = true;
            }
            else
            {
                isOnGround = false;
            }

            // Jump logic
            if (isOnGround)
            {
                jumpCooldown++;
                if (jumpCooldown >= jumpInterval)
                {
                    velocityY = jumpPower;
                    jumpCooldown = 0;
                }
            }
        }
    }
}
