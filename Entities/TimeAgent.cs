using EZInput;
using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameFrameWork
{
    public class TimeAgent : Player
    {
        // 🔹 Time energy bar, max 100
        public float TimeEnergy { get; set; } = 100;

        // 🔹 Player ke last positions store karne ke liye (rewind ke liye)
        private Queue<PointF> positionHistory = new Queue<PointF>();
        private int maxHistory = 5; // last 5 positions store karenge

        // 🔹 Player rewind mode mein hai ya nahi
        public bool IsRewinding { get; private set; } = false;

        // 🔹 Update method har frame call hota hai
        public override void Update(GameTime gameTime)
        {
            // ⚡ Agar player rewind nahi kar raha
            if (!IsRewinding)
            {
                // Current position ko history mein store karo
                positionHistory.Enqueue(Position);

                // Agar history ka size 5 se zyada ho gaya toh oldest remove karo
                if (positionHistory.Count > maxHistory)
                    positionHistory.Dequeue();
            }

            // ⏪ Agar player T press karta hai aur time energy hai aur history available hai
            if (Keyboard.IsKeyPressed(Key.T) && TimeEnergy > 0 && positionHistory.Count > 0)
            {
                IsRewinding = true;

                // Rewind: player ko last stored position pe le jao
                Position = positionHistory.Dequeue();

                // Rewind karne se time energy kam hoti hai
                TimeEnergy -= 0.7f;
            }
            else
            {
                IsRewinding = false;
            }

            // 🏃 Normal movement (left/right/jump)
            Movement?.Move(this, gameTime);

            // 🔹 Base class update bhi call karo (ye velocity apply karta hai)
            base.Update(gameTime);
        }

        // 🔹 Draw method: player ka visual
        public override void Draw(Graphics g)
        {
            // 🔸 Agar rewind mode hai → orange glow
            if (IsRewinding)
            {
                using (Brush b = new SolidBrush(Color.Orange))
                    g.FillRectangle(b, Bounds);
            }
            // 🔸 Agar slow-motion ready hai → cyan glow
            else if (TimeEnergy < 100 && TimeEnergy > 0)
            {
                using (Brush b = new SolidBrush(Color.Cyan))
                    g.FillRectangle(b, Bounds);
            }
            // 🔸 Normal player
            else
            {
                base.Draw(g);
            }
        }
    }
}
