using EZInput;
using GameFrameWork;
using GameFrameWork.Entities;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;


namespace GameFrameWork
{
    public partial class GameForm : Form
    {
        private Game game = new Game();
        private PhysicsSystem physics = new PhysicsSystem();
        private CollisionSystem collisions = new CollisionSystem();
        private TimeAgent player;
        private System.Windows.Forms.Timer gameTimer;
        private Camera camera = new Camera();


        public GameForm()
        {
            DoubleBuffered = true;
            Width = 1024; Height = 600; Text = "Time Game";

            CreateLevel();

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }

        private void CreateLevel()
        {
            game.Objects.Clear();
            player = new TimeAgent
            {
                Position = new PointF(100, 200),
                Size = new SizeF(40, 40),
                HasPhysics = true,
                Movement = new KeyboardMovement()
            };
            game.AddObject(player);

            // Ground
            game.AddObject(new GameObject
            {
                Position = new PointF(0, 350),
                Size = new SizeF(1200, 40),
                IsRigidBody = true
            });

            // Enemy
            game.AddObject(
         new GameEnemy(
             new PatrolMovement(400, 700) // 👈 YAHI LINE
         )
         {
             Position = new PointF(500, 310),
             Size = new SizeF(50, 50),
             HasPhysics = false,
             IsRigidBody = true
         }
     );

            // Gem
            game.AddObject(new Gem(600, 300));
        }

        private void GameLoop(object sender, EventArgs e)
        { 

            player.IsOnGround = false;
            HandlePlayerInput();

            if (Keyboard.IsKeyPressed(Key.Z) && player.TimeEnergy > 0) { physics.Gravity = 0.1f; player.TimeEnergy -= 0.5f; }
            else { physics.Gravity = 0.5f; if (player.TimeEnergy < 100) player.TimeEnergy += 0.2f; }

            game.Update(new GameTime());
            physics.Apply(game.Objects.ToList());
            collisions.Check(game.Objects.ToList());
            camera.Follow(player, Width);

            game.Cleanup();

            Invalidate();
        }

        private void HandlePlayerInput()
        {
            float speed = 5f;
            if (Keyboard.IsKeyPressed(Key.UpArrow) && player.IsOnGround)
            {
                player.Velocity = new PointF(player.Velocity.X, -12);
            }
            if (Keyboard.IsKeyPressed(Key.LeftArrow)) player.Velocity = new PointF(-speed, player.Velocity.Y);
            if (Keyboard.IsKeyPressed(Key.RightArrow)) player.Velocity = new PointF(speed, player.Velocity.Y);
            if (Keyboard.IsKeyPressed(Key.UpArrow) && player.IsOnGround) player.Velocity = new PointF(player.Velocity.X, -10);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.Black);
            foreach (var obj in game.Objects)
            {
                var drawPos = camera.Apply(obj.Position);
                g.FillRectangle(
                    Brushes.Gray,
                    drawPos.X,
                    drawPos.Y,
                    obj.Size.Width,
                    obj.Size.Height
                );
            }

            g.FillRectangle(Brushes.DarkGray, 20, 20, 200, 10);
            g.FillRectangle(Brushes.Cyan, 20, 20, player.TimeEnergy * 2, 10);

            g.FillRectangle(Brushes.DarkRed, 20, 40, 200, 10);
            g.FillRectangle(Brushes.LimeGreen, 20, 40, player.Health * 2, 10);

            g.DrawString($"Score: {player.Score}", new Font("Segoe UI", 12), Brushes.White, 20, 60);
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