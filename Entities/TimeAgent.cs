using System.Collections.Generic;
using System.Drawing;
using EZInput;

namespace GameFrameWork.Entities
{
    public class TimeAgent : GameObject
    {
        public float TimeEnergy { get; set; } = 100;
        public bool IsOnGround { get; set; } = false;
        public int Health { get; set; } = 100;
        public int Score { get; set; } = 0;

        private Queue<PointF> positionHistory = new Queue<PointF>();
        private int maxHistory = 5;
        public bool IsRewinding { get; private set; } = false;

        public IMovement? Movement { get; set; } = null;

        public override void Update(GameTime gameTime)
        {
            if (!IsRewinding)
            {
                positionHistory.Enqueue(Position);
                if (positionHistory.Count > maxHistory)
                    positionHistory.Dequeue();
            }

            // Rewind
            if (Keyboard.IsKeyPressed(Key.T) && TimeEnergy > 0 && positionHistory.Count > 0)
            {
                IsRewinding = true;
                Position = positionHistory.Dequeue();
                TimeEnergy -= 0.7f;
            }
            else
            {
                IsRewinding = false;
            }

            Movement?.Move(this, gameTime);
            base.Update(gameTime);
        }
    }
}

