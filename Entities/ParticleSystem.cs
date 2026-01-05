using System;
using System.Collections.Generic;
using System.Drawing;

namespace GameFrameWork.Entities
{
    public class Particle
    {
        public PointF Position;
        public PointF Velocity;
        public Color Color;
        public float Lifetime; // in frames or ms
        public float MaxLifetime;
        public float Size;

        public void Update()
        {
            Position.X += Velocity.X;
            Position.Y += Velocity.Y;
            Lifetime -= 1;
        }

        public void Draw(Graphics g, Camera camera, SolidBrush sharedBrush)
        {
            var drawPos = camera.Apply(Position);
            float alpha = (Lifetime / MaxLifetime);
            if (alpha < 0) alpha = 0;
            if (alpha > 1) alpha = 1;

            sharedBrush.Color = Color.FromArgb((int)(alpha * 255), Color);
            g.FillEllipse(sharedBrush, drawPos.X, drawPos.Y, Size, Size);
        }
    }

    public class ParticleSystem
    {
        private List<Particle> particles = new List<Particle>();
        private Random random = new Random();
        private SolidBrush particleBrush = new SolidBrush(Color.White);

        public void CreateExplosion(PointF position, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                particles.Add(new Particle
                {
                    Position = position,
                    Velocity = new PointF(
                        (float)(random.NextDouble() * 8 - 4),
                        (float)(random.NextDouble() * 8 - 4)
                    ),
                    Color = color,
                    MaxLifetime = random.Next(20, 40),
                    Lifetime = 40,
                    Size = (float)(random.NextDouble() * 5 + 2)
                });
            }
        }

        public void Update()
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                particles[i].Update();
                if (particles[i].Lifetime <= 0)
                {
                    particles.RemoveAt(i);
                }
            }
        }

        public void Draw(Graphics g, Camera camera)
        {
            foreach (var p in particles)
            {
                p.Draw(g, camera, particleBrush);
            }
        }
    }
}
