using System.Collections.Generic;
using System.Drawing;
using EZInput;

namespace GameFrameWork.Entities
{
    public class TimeAgent : GameObject
    {

        public int JumpsRemaining { get; set; } = 2;
        public int MaxJumps { get; set; } = 2;
        public bool IsOnGround { get; set; } = false;
        public int Health { get; set; } = 100;
        public int Score { get; set; } = 0;

        // Kinetic Feel Properties
        public int CoyoteCounter { get; set; } = 0;
        public int JumpBufferCounter { get; set; } = 0;
        public bool WasOnGround { get; set; } = false;

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
    }
}
