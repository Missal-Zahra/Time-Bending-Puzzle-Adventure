using EZInput;
using FirstDesktopApp.Properties;
using GameFrameWork;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;


namespace GameFrameWork
{
    public partial class GameForm : Form
    {
        private Game game = new Game();
        private PhysicsSystem physics = new PhysicsSystem();
        private CollisionSystem collisions = new CollisionSystem();
        private TimeAgent player;

        private System.Windows.Forms.Timer timer; // ✅ WinForms Timer

        public GameForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Width = 1024;
            this.Height = 600;
            this.Text = "Time-Bending Puzzle Adventure";

            CreateLevel();

            // ✅ Timer setup
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 16; // ~60 FPS
            timer.Tick += timer1_Tick;
            timer.Start();
        }

        private void CreateLevel()
        {
            game.Objects.Clear();

            // 🔹 Player
            player = new TimeAgent
            {
                Position = new PointF(100, 300),
                Size = new SizeF(70, 70),
                Movement = new KeyboardMovement(),
                HasPhysics = true
            };
            game.AddObject(player);

            // 🔹 Enemy
            game.AddObject(new GameEnemy(new PatrolMovement(400, 700))
            {
                Position = new PointF(500, 300),
                Size = new SizeF(50, 50)
            });

            // 🔹 Platforms
            game.AddObject(new Platform(0, 400, 400, 20));
            game.AddObject(new Platform(450, 300, 300, 20));
            game.AddObject(new Platform(800, 350, 200, 20));

            // 🔹 Gems
            game.AddObject(new Gem(200, 350));
            game.AddObject(new Gem(500, 250));
            game.AddObject(new Gem(850, 300));

            // 🔹 Spikes
            game.AddObject(new Spike(350, 380, 50, 20));
            game.AddObject(new Spike(750, 330, 50, 20));
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // 🔹 Time powers slow-motion
            if (Keyboard.IsKeyPressed(Key.Z) && player.TimeEnergy > 0)
            {
                physics.Gravity = 0.1f;
                player.TimeEnergy -= 1; // reduce energy
            }
            else
            {
                physics.Gravity = 0.5f;
                if (player.TimeEnergy < 100)
                    player.TimeEnergy += 0.5f; // recharge
            }

            // 🔹 Update game objects
            game.Update(new GameTime());

            // 🔹 Apply physics
            physics.Apply(game.Objects.ToList());

            // 🔹 Check collisions
            collisions.Check(game.Objects.ToList());

            // 🔹 Cleanup inactive objects
            game.Cleanup();

            // 🔹 Redraw
            Invalidate();
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            // Health
            g.FillRectangle(Brushes.DarkRed, 20, 20, 200, 18);
            g.FillRectangle(Brushes.LimeGreen, 20, 20, Math.Max(0, player.Health) * 2, 18);

            // Time Energy
            g.FillRectangle(Brushes.DarkGray, 20, 45, 200, 12);
            g.FillRectangle(Brushes.Cyan, 20, 45, player.TimeEnergy * 2, 12);

            // Score
            g.DrawString($"Score: {player.Score}", new Font("Segoe UI", 11), Brushes.White, 20, 65);

            // 🔹 Background (premium)
            g.Clear(Color.FromArgb(18, 18, 30));

            // 🔹 Grid (optional)
            using (Pen p = new Pen(Color.FromArgb(30, 255, 255, 255)))
            {
                for (int x = 0; x < Width; x += 60)
                    g.DrawLine(p, x, 0, x, Height);
                for (int y = 0; y < Height; y += 60)
                    g.DrawLine(p, 0, y, Width, y);
            }

            // 🔹 Draw all objects
            game.Draw(g);

            // 🔹 Health Bar
            g.FillRectangle(Brushes.DarkRed, 20, 20, 200, 18);
            g.FillRectangle(Brushes.LimeGreen, 20, 20, Math.Max(0, player.Health) * 2, 18);

            // 🔹 Time Energy Bar
            g.FillRectangle(Brushes.DarkGray, 20, 45, 200, 12);
            g.FillRectangle(Brushes.Cyan, 20, 45, player.TimeEnergy * 2, 12);

            // 🔹 Score
            g.DrawString($"Score: {player.Score}", new Font("Segoe UI", 11), Brushes.White, 20, 65);
            if (Keyboard.IsKeyPressed(Key.Z) && player.TimeEnergy > 0)
                g.FillRectangle(new SolidBrush(Color.FromArgb(50, 0, 150, 255)), 0, 0, Width, Height); // blue tint

        }
    }
}






























//using EZInput;
//using FirstDesktopApp.Entities;
//using FirstDesktopApp.Properties;
//using GameFrameWork;
//using Microsoft.VisualBasic.Devices;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Drawing.Drawing2D;
//using System.Linq;
//using System.Numerics;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace GameFrameWork
//{
//    public partial class GameForm : Form
//    {
//        float timeEnergy = 100f; // time bending bar
//        TimeAgent player;

//        Game game = new Game();
//        PhysicsSystem physics = new PhysicsSystem();
//        CollisionSystem collisions = new CollisionSystem();
//        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

//        public GameForm()
//        {
//            InitializeComponent();
//            DoubleBuffered = true;
//            CreateLevel();
//        }

//        private void CreateLevel()
//        {
//            game.Objects.Clear();

//            player = new TimeAgent
//            {
//                Position = new PointF(100, 300),
//                Size = new Size(70, 70),
//                Sprite = Resources.timeagent,
//                Movement = new KeyboardMovement(),
//                HasPhysics = true
//            };
//            game.AddObject(player);

//            //enemy
//            game.AddObject(new Enemy
//            {
//                Position = new PointF(500, 300),
//                Size = new Size(50, 50),
//                Movement = new PatrolMovement(400, 700)
//            });




//            // A physics enabled rigid player — will stop on collision and gravity will be disabled
//            game.AddObject(new Player
//            {
//                Position = new PointF(250, 350),
//                Size = new Size(40, 40),
//                IsRigidBody = true
//            });

//            game.AddObject(new Enemy
//            {
//                Position = new PointF(300, 100),
//                Size = new Size(50, 50),
//                HasPhysics = false // Enable physics with default gravity
//            });
//        }

//        protected override void OnPaint(PaintEventArgs e)
//        {
//            Graphics g = e.Graphics;

//            // 1️⃣ BACKGROUND (dark premium look)
//            g.Clear(Color.FromArgb(18, 18, 30));

//            // 2️⃣ LIGHT GRID (SUBTLE)
//            using (Pen gridPen = new Pen(Color.FromArgb(40, 255, 255, 255)))
//            {
//                int gridSize = 50;

//                // Vertical lines
//                for (int x = 0; x < Width; x += gridSize)
//                    g.DrawLine(gridPen, x, 0, x, Height);

//                // Horizontal lines
//                for (int y = 0; y < Height; y += gridSize)
//                    g.DrawLine(gridPen, 0, y, Width, y);
//            }

//            // 3️⃣ DRAW GAME OBJECTS
//            game.Draw(g);
//            // Health background
//            g.FillRectangle(Brushes.DarkRed, 20, 15, 200, 20);

//            // Health value
//            g.FillRectangle(
//                Brushes.LimeGreen,
//                20, 15,
//                Math.Max(0, player.Health) * 2, 20);
//        }

//        private void timer1_Tick(object sender, EventArgs e)
//        {
//            // Update all game objects
//            game.Update(new GameTime());

//            // Apply physics to all objects
//            physics.Apply(game.Objects.ToList());

//            // Check for collisions between objects
//            collisions.Check(game.Objects.ToList());

//            // Cleanup objects marked for removal
//            game.Cleanup();

//            // Redraw the game
//            Invalidate();
//        }
//    }
//}