using EZInput;
using GameFrameWork.Entities;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace GameFrameWork
{
    public partial class GameForm : Form
    {
        private Game game = new Game();
        private PhysicsSystem physics = new PhysicsSystem();
        private CollisionSystem collisions = new CollisionSystem();
        private TimeAgent player = null!;
        private System.Windows.Forms.Timer gameTimer;
        private Camera camera = new Camera();
        private Image? background;
        private int currentLevel = 1;
        private const int maxLevel = 3;
        SoundPlayer bgMusic;
        SoundPlayer runSound;
        bool isRunningSoundPlaying = false;
        public static GameForm Instance { get; private set; }
        float fadeAlpha = 0f;
        bool isTransitioning = false;
        bool fadeOut = true;


        SoundPlayer jumpSound = new SoundPlayer(
    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/jump.wav")
);


        public GameForm()
        {
            Instance = this;
            DoubleBuffered = true;
            Width = 1280;
            Height = 720;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Time-Bending Adventure";

            LoadAssets();
            CreateLevel();

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
            bgMusic = new SoundPlayer(
    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/bg.wav")
);
            bgMusic.PlayLooping();   // 🔁 loop forever
            runSound = new SoundPlayer(
    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/run.wav")
);


        }

        private void LoadAssets()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string bgPath = Path.Combine(basePath, "Assets/background.png");

            if (File.Exists(bgPath))
                background = Image.FromFile(bgPath);
        }
        private void CreateLevel()
        {
            game.Objects.Clear();

            if (currentLevel == 1)
                CreateLevel1();
            else if (currentLevel == 2)
                CreateLevel2();
        }

        private void CreateLevel1()
        {
            float groundY = ClientSize.Height - 60;
            player = new TimeAgent();

            Image[] runFrames =
            {
        Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/player_run1.png")),
        Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/player_run2.png")),
        Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/player_run3.png")),
        Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/player_run4.png")),
        Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/player_run5.png")),
        Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/player_run6.png")),
        Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/player_run7.png"))
    };

            player.Animation = new AnimationComponent(runFrames, 6);
            player.Sprite = runFrames[0];

            player.Position = new PointF(100, groundY - 100);
            player.Size = new SizeF(90, 90);
            player.IsRigidBody = true;
            player.HasPhysics = true;
            player.Health = 100;

            game.AddObject(player);

            // GROUND
            game.AddObject(new GameObject
            {
                Position = new PointF(-1000, groundY),
                Size = new SizeF(5000, 100),
                IsRigidBody = true
            });


            // PLATFORMS
            // Platform 1 (Low)
            game.AddObject(new GameObject
            {
                Position = new PointF(400, groundY - 160),
                Size = new SizeF(200, 30),
                IsRigidBody = true
            });

            // Platform 2 (Middle)
            game.AddObject(new GameObject
            {
                Position = new PointF(700, groundY - 320),
                Size = new SizeF(200, 30),
                IsRigidBody = true
            });

            // Platform 3 (High)
            game.AddObject(new GameObject
            {
                Position = new PointF(1000, groundY - 480),
                Size = new SizeF(200, 30),
                IsRigidBody = true
            });

            // ENEMY
            game.AddObject(new Enemy
            {
                Size = new SizeF(200, 200),
                Position = new PointF(900, groundY - 130),
                Sprite = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/enemy.png")),
                Movement = new PatrolMovement(700, 1200)
            });

            // GEM (LEVEL COMPLETE)
            game.AddObject(new Gem(1080, groundY - 530));
        }

        private void CreateLevel2()
        {
            float groundY = ClientSize.Height - 60;

            player.Position = new PointF(50, groundY - 100);
            game.AddObject(player);

            // Ground
            AddPlatform(-1000, groundY, 5000, 100);

            // More difficult platforms
            AddPlatform(300, groundY - 200, 150, 30);
            AddPlatform(550, groundY - 350, 120, 30);
            AddPlatform(800, groundY - 500, 100, 30);

            // MORE enemies
            game.AddObject(new Enemy
            {
                Position = new PointF(500, groundY - 130),
                Size = new SizeF(200, 200),
                Sprite = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/enemy.png")),
                Movement = new PatrolMovement(400, 700)
            });

            game.AddObject(new Enemy
            {
                Position = new PointF(900, groundY - 130),
                Size = new SizeF(200, 200),
                Sprite = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/enemy.png")),
                Movement = new PatrolMovement(850, 1200)
            });

            // FINAL GEM
            game.AddObject(new Gem(820, groundY - 560));
        }
        public void LoadNextLevel()
        {
            if (isTransitioning) return;

            isTransitioning = true;
            fadeOut = true;
        }


        // Helper to keep CreateLevel clean
        private void AddPlatform(float x, float y, float w, float h)
        {
            game.AddObject(new GameObject
            {
                Position = new PointF(x, y),
                Size = new SizeF(w, h),
                IsRigidBody = true
            });
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            HandlePlayerInput();

            physics.Gravity = 0.8f;
            player.Velocity = new PointF(
                player.Velocity.X,
                player.Velocity.Y + physics.Gravity
            );

            // ✅ ANIMATION FIRST
            if (player.Animation != null && Math.Abs(player.Velocity.X) > 0.1f)
            {
                player.Animation.Update();
                player.Sprite = player.Animation.CurrentFrame;
            }

            game.Update(new GameTime());
            physics.Apply(game.Objects.ToList());
            collisions.Check(game.Objects.ToList());
            camera.Follow(player, Width);

            if (player.Health <= 0)
            {
                gameTimer.Stop();
                MessageBox.Show("Game Over 😭");
            }
            if (Math.Abs(player.Velocity.X) > 0.1f && player.IsOnGround)
            {
                if (!isRunningSoundPlaying)
                {
                    runSound.PlayLooping();
                    isRunningSoundPlaying = true;
                }
            }
            else
            {
                runSound.Stop();
                isRunningSoundPlaying = false;
            }


            game.Cleanup();
            // LEVEL TRANSITION FADE LOGIC
            if (isTransitioning)
            {
                if (fadeOut)
                {
                    fadeAlpha += 0.05f;
                    if (fadeAlpha >= 1f)
                    {
                        fadeAlpha = 1f;
                        fadeOut = false;

                        currentLevel++;
                        if (currentLevel > 3)
                        {
                            gameTimer.Stop();
                            MessageBox.Show("🎉 YOU COMPLETED ALL LEVELS!");
                            return;
                        }

                        CreateLevel();
                    }
                }
                else
                {
                    fadeAlpha -= 0.05f;
                    if (fadeAlpha <= 0f)
                    {
                        fadeAlpha = 0f;
                        isTransitioning = false;
                    }
                }
            }

            Invalidate();
        }


        private void HandlePlayerInput()
        {
            float moveSpeed = 6f;
            float jumpForce = 15f;

            float vx = 0;
            float vy = player.Velocity.Y;

            // Left / Right
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
                vx = -moveSpeed;
            if (Keyboard.IsKeyPressed(Key.RightArrow))
                vx = moveSpeed;

            // ✅ JUMP (sound yahin)
            if (Keyboard.IsKeyPressed(Key.UpArrow) && player.IsOnGround)
            {
                vy = -jumpForce;
                player.IsOnGround = false;
                jumpSound.Play(); // 🔊 NOW IT WILL WORK
            }

            player.Velocity = new PointF(vx, vy);
        }




        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // 1. Background ko FULL STRETCH karna
            if (background != null)
            {
                // Rectangle use karke hum Windows ko batate hain ke image (0,0) se lekar 
                // puri ClientSize (width aur height) tak phel jaye.
                g.DrawImage(background, new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height));
            }
            else
            {
                g.Clear(Color.SkyBlue); // Agar image na mile toh kam az kam black na ho
            }

            // 2. Objects ko draw karna (In par Camera apply hoga)
            foreach (var obj in game.Objects)
            {
                // Camera apply karne se player movement feel hogi
                var drawPos = camera.Apply(obj.Position);

                if (obj.Sprite != null)
                {
                    g.DrawImage(obj.Sprite, drawPos.X, drawPos.Y, obj.Size.Width, obj.Size.Height);
                }
                else
                {
                    // Platforms ko behtar dikhane ke liye
                    g.FillRectangle(Brushes.Gray, drawPos.X, drawPos.Y, obj.Size.Width, obj.Size.Height);
                }
            }

            // 3. UI (Health bars) - Ye hamesha top par rahengi
            DrawUI(g);
        }



        // UI ko clean rakhne ke liye alag method
        private void DrawUI(Graphics g)
        {
            // Health Bar
            g.FillRectangle(Brushes.DimGray, 20, 20, 200, 14);
            g.FillRectangle(Brushes.LimeGreen, 20, 20, Math.Max(0, player.Health * 2), 14);

            // Energy Bar
            g.FillRectangle(Brushes.DarkSlateGray, 20, 42, 200, 10);
            g.FillRectangle(Brushes.Cyan, 20, 42, player.TimeEnergy * 2, 10);

            // Score with Shadow (For better visibility)
            Font scoreFont = new Font("Segoe UI", 14, FontStyle.Bold);
            g.DrawString(
     $"Score: {player.Score}",
     new Font("Segoe UI", 14, FontStyle.Bold),
     Brushes.White,
     20,
     60
 );

        }

    }
}
