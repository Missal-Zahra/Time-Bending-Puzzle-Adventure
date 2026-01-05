using EZInput;
using GameFrameWork.Entities;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Collections.Generic;

namespace GameFrameWork
{
    public partial class GameForm : Form
    {
        private Game game = new Game();
        private PhysicsSystem physics = new PhysicsSystem();
        private CollisionSystem collisions = new CollisionSystem();
        private Entities.TimeAgent player = null!;
        private System.Windows.Forms.Timer gameTimer;
        private Camera camera = new Camera();
        private Image? background;
        private int currentLevel = 1;
        private const int maxLevel = 3;
        private int maxLevelReached = 1;
        private int totalGems = 0;
        private bool isRunningSoundPlaying = false;
        private List<BackgroundLayer> backgroundLayers = new List<BackgroundLayer>();
        public ParticleSystem Particles { get; private set; } = new ParticleSystem();
        public static GameForm Instance { get; private set; } = null!;
        float fadeAlpha = 0f;
        float damageFlashAlpha = 0f;
        float shakeAmount = 0f;
        Random random = new Random();
        bool isTransitioning = false;
        bool fadeOut = true;
        bool isGameOver = false;
        bool isVictory = false;
        float victoryTimer = 0f;
        private string levelNotificationText = "";
        private int levelNotificationTimer = 0;
        private bool isPaused = false;
        private bool wasEscPressed = false;
        private bool isMainMenu = true;
        private bool wasEnterPressed = false;
        
        // Cache UI Assets to avoid per frame allocations , means haar frame pay allocations different
        private Font uiFont = new Font("Segoe UI", 9, FontStyle.Bold);
        private Font scoreFont = new Font("Segoe UI", 18, FontStyle.Bold);
        private Font largeFont = new Font("Segoe UI", 48, FontStyle.Bold);
        private LinearGradientBrush? healthBrush;
        private SolidBrush flashBrush = new SolidBrush(Color.Red);
        private SolidBrush fadeBrush = new SolidBrush(Color.Black);
        private SolidBrush gameOverBrush = new SolidBrush(Color.FromArgb(200, 20, 0, 0));
        private SolidBrush energyBrush = new SolidBrush(Color.FromArgb(180, 0, 180, 255));
        
        private Rectangle exitButtonRect;
        private void InitializePlayer()
        {
            if (player == null) player = new GameFrameWork.Entities.TimeAgent();

            Image[] runFrames =
            {
                AssetManager.GetImage("player_run1.png"),
                AssetManager.GetImage("player_run2.png"),
                AssetManager.GetImage("player_run3.png"),
                AssetManager.GetImage("player_run4.png"),
                AssetManager.GetImage("player_run5.png"),
                AssetManager.GetImage("player_run6.png"),
                AssetManager.GetImage("player_run7.png")
            };

            player.Animation = new AnimationComponent(runFrames, 6);
            player.Animation.IsImmune = true;
            player.Sprite = runFrames[0];
            player.Position = new PointF(100, 100);
            player.Size = new SizeF(140, 140);
            player.IsRigidBody = true;
            player.HasPhysics = true;
            player.Health = 100;
            player.Velocity = new PointF(0, 0);
            player.IsActive = true;

            if (!game.Objects.Contains(player))
                game.Objects.Add(player);
        }



        public GameForm(bool isNewGame = true)
        {
            if (isNewGame)
            {
                currentLevel = 1;
            }
            else
            {
                GameDataManager.LoadData(out int savedScore, out int savedLevel, out int savedMax, out int savedGems);
                currentLevel = savedLevel;
                player = new Entities.TimeAgent { Score = savedScore };
                maxLevelReached = savedMax;
                totalGems = savedGems;
            }

            if (currentLevel < 1 || currentLevel > maxLevel)
            {
                currentLevel = 1;
            }

            Instance = this;
            DoubleBuffered = true;

            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            Width = 1280;
            Height = 720;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Time-Bending Adventure";

            SoundManager.Initialize();
            LoadAssets();

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            SoundManager.PlayMenu();
        }

        private TextureBrush? backgroundBrush;

        private void LoadAssets()
        {
            AssetManager.Preload();
            background = AssetManager.GetImage("background.png");
            if (background != null)
            {
                backgroundBrush = new TextureBrush(background);
                backgroundBrush.WrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
            }

            backgroundLayers.Clear();
        }

        private void CreateLevel()
        {
            game.Objects.Clear();
            InitializePlayer();
            GameFrameWork.Core.AbilitySettings.Reset();

            if (currentLevel == 1) CreateLevel1();
            else if (currentLevel == 2) CreateLevel2();
            else if (currentLevel == 3) CreateLevel3();
            else CreateLevel1();

            levelNotificationText = "LEVEL " + currentLevel;
            levelNotificationTimer = 120; // ~2 seconds at 60fps
            
            // TRANSITION RESET: Start every level with a fade-in from black
            fadeAlpha = 1f;
            isTransitioning = true;
            fadeOut = false;
            
            // Re-initialize cached brushes for the current UI size if needed
            healthBrush?.Dispose();
            healthBrush = new LinearGradientBrush(new Rectangle(20, 22, 200, 14), Color.DarkRed, Color.LimeGreen, 0f);

            // Play level music once the level is actually ready
            SoundManager.PlayLevelMusic(currentLevel);
        }

        private void CreateLevel1()
        {
            float groundY = ClientSize.Height - 60;
            player.Position = new PointF(100, groundY - 150);
            game.AddObject(player);

            game.AddObject(new GameObject { Position = new PointF(-1000, groundY), Size = new SizeF(5000, 120), IsRigidBody = true });

            AddPlatform(300, groundY - 160, 250, 60);
            AddPlatform(600, groundY - 320, 250, 60);
            AddPlatform(900, groundY - 480, 250, 60);
            AddPlatform(1200, groundY - 640, 280, 60);

            game.AddObject(new Gem(250, groundY - 80));
            game.AddObject(new Gem(400, groundY - 240));
            game.AddObject(new Gem(1000, groundY - 560));
            game.AddObject(new Gem(1320, groundY - 720, true));

            game.AddObject(new Enemy { Size = new SizeF(210, 210), Position = new PointF(500, groundY - 210), Sprite = AssetManager.GetImage("enemy.png"), Movement = new HorizontalPatrol(450, 800, 1.5f) });
            game.AddObject(new Enemy { Size = new SizeF(210, 210), Position = new PointF(850, groundY - 370), Sprite = AssetManager.GetImage("enemy.png"), Movement = new HorizontalPatrol(750, 1100, 1.5f) });
        }

        private void CreateLevel2()
        {
            float groundY = ClientSize.Height - 60;
            player.Position = new PointF(50, groundY - 150);
            game.AddObject(player);
            AddPlatform(-1000, groundY, 5000, 120);

            AddPlatform(250, groundY - 160, 200, 60);
            AddPlatform(550, groundY - 320, 200, 60);
            AddPlatform(850, groundY - 480, 200, 60);
            AddPlatform(1150, groundY - 640, 220, 60);
            AddPlatform(1400, groundY - 300, 120, 40);

            game.AddObject(new Gem(200, groundY - 80));
            game.AddObject(new Gem(600, groundY - 400));
            game.AddObject(new Gem(900, groundY - 560));
            game.AddObject(new Gem(1415, groundY - 360));
            game.AddObject(new Gem(1230, groundY - 720, true));

            game.AddObject(new Enemy { Position = new PointF(400, groundY - 180), Size = new SizeF(180, 180), Sprite = AssetManager.GetImage("enemy.png"), Movement = new HorizontalPatrol(350, 700, 2f) });
            
            // TIME HUNTER (Immune Enemy)
            var hunter = new Enemy { 
                Position = new PointF(750, groundY - 400), 
                Size = new SizeF(180, 180), 
                Sprite = AssetManager.GetImage("enemy.png"), 
                Movement = new JumpingMovement(groundY - 10, -11f, 70),
                IsTimeImmune = true 
            };
            if (hunter.Animation != null) hunter.Animation.IsImmune = true;
            game.AddObject(hunter);

            game.AddObject(new Enemy { Position = new PointF(1050, groundY - 450), Size = new SizeF(180, 180), Sprite = AssetManager.GetImage("enemy.png"), Movement = new VerticalPatrol(groundY - 600, groundY - 200, 1.8f) });
            game.AddObject(new Enemy { Position = new PointF(1350, groundY - 550), Size = new SizeF(170, 170), Sprite = AssetManager.GetImage("enemy.png"), Movement = new ZigZagMovement(1100, 1500, groundY - 750, groundY - 350, 2.2f, 1.8f) });
        }

        private void CreateLevel3()
        {
            float groundY = ClientSize.Height - 60;
            player.Position = new PointF(50, groundY - 100);
            game.AddObject(player);
            AddPlatform(-1000, groundY, 6000, 120);

            AddPlatform(250, groundY - 160, 200, 60);
            AddPlatform(600, groundY - 320, 180, 60);
            AddPlatform(950, groundY - 480, 160, 60);
            AddPlatform(1300, groundY - 640, 200, 60);
            AddPlatform(1600, groundY - 250, 120, 45);
            AddPlatform(1800, groundY - 450, 120, 45);

            game.AddObject(new Gem(120, groundY - 80));
            game.AddObject(new Gem(350, groundY - 240));
            game.AddObject(new Gem(1050, groundY - 560));
            game.AddObject(new Gem(1820, groundY - 550));
            game.AddObject(new Gem(1400, groundY - 720, true));

            game.AddObject(new Enemy { Position = new PointF(450, groundY - 150), Size = new SizeF(150, 150), Sprite = AssetManager.GetImage("enemy.png"), Movement = new HorizontalPatrol(350, 800, 2.5f) });
            game.AddObject(new Enemy { Position = new PointF(700, groundY - 400), Size = new SizeF(150, 150), Sprite = AssetManager.GetImage("enemy.png"), Movement = new VerticalPatrol(groundY - 600, groundY - 200, 2.2f) });
            game.AddObject(new Enemy { Position = new PointF(1500, groundY - 150), Size = new SizeF(160, 160), Sprite = AssetManager.GetImage("enemy.png"), Movement = new ChasingMovement(player, 2.0f) });
            
            // TIME HUNTER (Immune Enemy)
            var hunter3 = new Enemy { 
                Position = new PointF(1000, groundY - 400), 
                Size = new SizeF(140, 140), 
                Sprite = AssetManager.GetImage("enemy.png"), 
                Movement = new ZigZagMovement(850, 1300, groundY - 600, groundY - 300, 2.5f, 2f),
                IsTimeImmune = true 
            };
            if (hunter3.Animation != null) hunter3.Animation.IsImmune = true;
            game.AddObject(hunter3);

            game.AddObject(new Enemy { Position = new PointF(600, groundY - 500), Size = new SizeF(140, 140), Sprite = AssetManager.GetImage("enemy.png"), Movement = new RandomPatrol(400, 1600, groundY - 700, groundY - 350, 2.2f) });

            game.AddObject(new Gem(1300, groundY - 360));
        }

        public void LoadNextLevel()
        {
            if (isTransitioning) return;
            GameDataManager.SaveData(player.Score, currentLevel);
            isTransitioning = true;
            fadeOut = true;
            fadeAlpha = 0f;
        }

        public void AddGem()
        {
            totalGems++;
        }

        private void AddPlatform(float x, float y, float w, float h)
        {
            game.AddObject(new GameObject { Position = new PointF(x, y), Size = new SizeF(w, h), IsRigidBody = true });
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            if (isMainMenu)
            {
                if (Keyboard.IsKeyPressed(Key.Enter))
                {
                    if (!wasEnterPressed)
                    {
                        isMainMenu = false;
                        CreateLevel(); // This music trigger is handled inside CreateLevel -> LoadAssets
                    }
                    wasEnterPressed = true;
                }
                else wasEnterPressed = false;

                Invalidate();
                return;
            }

            bool escPressed = Keyboard.IsKeyPressed(Key.Escape);
            if (escPressed && !wasEscPressed)
            {
                isPaused = !isPaused;
                if (isPaused) SoundManager.StopRun(); // Stop sounds on pause
            }
            wasEscPressed = escPressed;

            UpdateTimeStop();

            if (isPaused)
            {
                if (Keyboard.IsKeyPressed(Key.R)) { isPaused = false; CreateLevel(); }
                if (Keyboard.IsKeyPressed(Key.Q)) this.Close();
                Invalidate();
                return;
            }

            if (isGameOver)
            {
                if (Keyboard.IsKeyPressed(Key.Enter))
                {
                    currentLevel = 1; 
                    CreateLevel(); 
                    isGameOver = false;
                    gameTimer.Start();
                }
                else if (Keyboard.IsKeyPressed(Key.Escape)) this.Close();
                Invalidate();
                return;
            }

            if (isVictory)
            {
                victoryTimer += 0.05f;
                // Particle Fireworks!
                if (random.Next(10) == 0)
                {
                    Color fireworkColor = Color.FromArgb(random.Next(100, 255), random.Next(100, 255), random.Next(100, 255));
                    Particles.CreateExplosion(new PointF(random.Next(Width), random.Next(Height / 2)), fireworkColor, 20);
                }
                Particles.Update();

                if (Keyboard.IsKeyPressed(Key.Enter))
                {
                    currentLevel = 1;
                    player.Score = 0;
                    totalGems = 0;
                    isVictory = false;
                    fadeAlpha = 1f; // Restart with black overlay
                    CreateLevel();
                }
                if (Keyboard.IsKeyPressed(Key.Escape)) this.Close();

                Invalidate();
                return;
            }

            HandlePlayerInput();
            
            if (player.Animation != null && Math.Abs(player.Velocity.X) > 0.5f) // Threshold slightly higher for stability
            {
                // Smooth Animation Scaling
                float speed = Math.Abs(player.Velocity.X);
                int speedFactor = (int)Math.Clamp(10 - (speed / 1.5f), 1, 10);
                player.Animation.FrameDelay = speedFactor;
                player.Sprite = player.Animation.CurrentFrame;
            }
            else if (player.Animation != null)
            {
                player.Animation.Reset();
                player.Sprite = player.Animation.CurrentFrame; // Reset to frame 0
            }

            game.Update(new GameTime());
            
            // OPTIMIZATION: Use the game's internal list directly to avoid .ToList() allocations
            var currentObjects = game.Objects;
            physics.Apply(currentObjects, collisions);
            // collisions.Check is now handled internally by physics.Apply for physics objects
            if (!GameFrameWork.Core.AbilitySettings.IsTimeStopped)
                Particles.Update();
            
            if (shakeAmount > 0.01f) shakeAmount *= 0.85f; // Faster decay for stability
            else shakeAmount = 0;

            if (damageFlashAlpha > 0.01f) damageFlashAlpha -= 0.05f;
            else damageFlashAlpha = 0;

            camera.Follow(player, Width);

            // Update Level Notification
            if (levelNotificationTimer > 0)
                levelNotificationTimer--;

            // Landing Impact (Kinetic Feedback)
            if (player.IsOnGround && !player.WasOnGround)
            {
                // Removed shakeAmount = 8f because it caused screen glitching
            }
            player.WasOnGround = player.IsOnGround;

            if (player.Health <= 0)
            {
                if (!isGameOver) SoundManager.PlayLose();
                isGameOver = true;
                GameDataManager.LogSession(player.Score, currentLevel);
            }
            if (Math.Abs(player.Velocity.X) > 0.1f && player.IsOnGround)
            {
                if (!isRunningSoundPlaying)
                {
                    SoundManager.PlayRun();
                    isRunningSoundPlaying = true;
                }
            }
            else
            {
                // OPTIMIZATION: Only stop if it's actually playing!
                if (isRunningSoundPlaying)
                {
                    SoundManager.StopRun();
                    isRunningSoundPlaying = false;
                }
            }

            game.Cleanup();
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
                            SoundManager.PlayVictory();
                            isVictory = true;
                            isTransitioning = false; // Transition complete
                            return;
                        }
                        
                        // Persistent Save
                        if (currentLevel > maxLevelReached) maxLevelReached = currentLevel;
                        GameDataManager.SaveData(player.Score, currentLevel, maxLevelReached, totalGems);
                        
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

        private void UpdateTimeStop()
        {
            if (Keyboard.IsKeyPressed(Key.T))
            {
                if (!wasTPressed) ToggleTimeStop();
                wasTPressed = true;
            }
            else wasTPressed = false;

            if (GameFrameWork.Core.AbilitySettings.IsTimeStopped)
            {
                GameFrameWork.Core.AbilitySettings.Energy -= 0.6f; // Slightly slower depletion
                if (GameFrameWork.Core.AbilitySettings.Energy <= 0)
                {
                    GameFrameWork.Core.AbilitySettings.Energy = 0;
                    GameFrameWork.Core.AbilitySettings.IsTimeStopped = false;
                }
            }
            else
            {
                if (GameFrameWork.Core.AbilitySettings.Energy < GameFrameWork.Core.AbilitySettings.MaxEnergy)
                    GameFrameWork.Core.AbilitySettings.Energy += 0.4f; // Slightly faster recharge
            }
        }

        private bool wasTPressed = false;

        private void ToggleTimeStop()
        {
            if (!GameFrameWork.Core.AbilitySettings.IsTimeStopped && GameFrameWork.Core.AbilitySettings.Energy < 25) return; 
            GameFrameWork.Core.AbilitySettings.IsTimeStopped = !GameFrameWork.Core.AbilitySettings.IsTimeStopped;
            if (GameFrameWork.Core.AbilitySettings.IsTimeStopped) SoundManager.PlayJump(); 
        }

        private bool wasJumpKeyPressed = false;
        private float horizontalAcceleration = 1.8f; // Smoother acceleration
        private float horizontalFriction = 0.85f;   // More controlled stop

        private void HandlePlayerInput()
        {
            float maxMoveSpeed = 9f; // Normal, smooth speed
            float jumpForce = 19f;  // Balanced jump height
            float vx = player.Velocity.X;
            float vy = player.Velocity.Y;

            bool isLeft = Keyboard.IsKeyPressed(Key.LeftArrow);
            bool isRight = Keyboard.IsKeyPressed(Key.RightArrow);

            if (isLeft) vx -= horizontalAcceleration;
            else if (isRight) vx += horizontalAcceleration;
            else vx *= horizontalFriction; // Smooth deceleration

            // Clamp horizontal speed
            if (vx > maxMoveSpeed) vx = maxMoveSpeed;
            if (vx < -maxMoveSpeed) vx = -maxMoveSpeed;
            if (Math.Abs(vx) > 0.5f && player.IsOnGround) 
            {
                if (!isRunningSoundPlaying) 
                {
                    SoundManager.PlayRun();
                    isRunningSoundPlaying = true;
                }
            }
            else 
            {
                if (isRunningSoundPlaying) 
                {
                    SoundManager.StopRun();
                    isRunningSoundPlaying = false;
                }
            }
            if (Math.Abs(vx) < 0.2f) vx = 0;

            bool isJumpPressed = Keyboard.IsKeyPressed(Key.UpArrow);
            
            // 1. Jump Buffering
            if (isJumpPressed && !wasJumpKeyPressed) 
                player.JumpBufferCounter = 6; // Buffering for 6 frames (0.1s)

            // 2. Coyote Time Logic
            if (player.IsOnGround) player.CoyoteCounter = 6;
            else player.CoyoteCounter--;

            // 3. Process Jumps (Buffering + Coyote)
            if (player.JumpBufferCounter > 0)
            {
                if (player.CoyoteCounter > 0 || player.JumpsRemaining > 0)
                {
                    vy = -jumpForce;
                    player.IsOnGround = false;
                    if (player.CoyoteCounter <= 0) player.JumpsRemaining--; // Only use extra jump if coyote expired
                    player.CoyoteCounter = 0; 
                    player.JumpBufferCounter = 0;
                    SoundManager.PlayJump();
                }
            }

            // 4. Variable Jump Height (Mini-hop if released early)
            if (!isJumpPressed && vy < -5f) 
            {
                vy *= 0.5f; // Apply upward drag if key is released
            }

            if (player.JumpBufferCounter > 0) player.JumpBufferCounter--;
            wasJumpKeyPressed = isJumpPressed;
            
            player.Velocity = new PointF(vx, vy);
        }

        public void TriggerDamageEffects()
        {
            damageFlashAlpha = 0.6f;
            shakeAmount = 15f;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            
            if (isMainMenu)
            {
                DrawMainMenu(g);
                return;
            }

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;

            if (isVictory)
            {
                DrawVictoryScreen(g);
                return;
            }

            if (GameFrameWork.Core.AbilitySettings.IsTimeStopped)
            {
                // A very lightweight tint that doesn't cause GPU lag
                // Instead of a full-screen semi-transparent rectangle, we just use a subtle color matrix or 
                // just draw a border. We'll go with a thin border for maximum performance.
                using (Pen p = new Pen(Color.Cyan, 10))
                {
                    g.DrawRectangle(p, this.ClientRectangle);
                }
            }

            if (shakeAmount > 0)
            {
                float sx = (float)((random.NextDouble() * 2 - 1) * shakeAmount);
                float sy = (float)((random.NextDouble() * 2 - 1) * shakeAmount);
                g.TranslateTransform(sx, sy);
            }

            if (backgroundLayers.Count > 0)
            {
                foreach (var layer in backgroundLayers)
                    layer.Draw(g, camera.OffsetX, this.ClientSize.Width, this.ClientSize.Height);
            }
            else if (backgroundBrush != null)
            {
                // Use TextureBrush for the static background too - much faster scaling
                backgroundBrush.ResetTransform();
                float scaleX = (float)this.ClientSize.Width / background!.Width;
                float scaleY = (float)this.ClientSize.Height / background!.Height;
                backgroundBrush.ScaleTransform(scaleX, scaleY);
                g.FillRectangle(backgroundBrush, this.ClientRectangle);
            }
            else
                g.Clear(Color.FromArgb(20, 30, 50));

            foreach (var obj in game.Objects)
            {
                var drawPos = camera.Apply(obj.Position);
                
                if (drawPos.X + obj.Size.Width < 0 || drawPos.X > this.ClientSize.Width ||
                    drawPos.Y + obj.Size.Height < 0 || drawPos.Y > this.ClientSize.Height)
                    continue;

                if (obj.IsTimeImmune)
                {
                    using (Pen glowPen = new Pen(Color.Gold, 4))
                    {
                        glowPen.DashStyle = DashStyle.Dash;
                        g.DrawEllipse(glowPen, drawPos.X - 5, drawPos.Y - 5, obj.Size.Width + 10, obj.Size.Height + 10);
                    }
                }

                if (obj.Sprite != null)
                    g.DrawImage(obj.Sprite, drawPos.X, drawPos.Y, obj.Size.Width, obj.Size.Height);
                else
                    g.FillRectangle(Brushes.Gray, drawPos.X, drawPos.Y, obj.Size.Width, obj.Size.Height);
            }

            if (fadeAlpha > 0)
            {
                fadeBrush.Color = Color.FromArgb((int)(fadeAlpha * 255), Color.Black);
                g.FillRectangle(fadeBrush, this.ClientRectangle);
            }
            
            if (isGameOver)
            {
                g.FillRectangle(gameOverBrush, this.ClientRectangle);
                
                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("GAME OVER", new Font("Segoe UI", 72, FontStyle.Bold), Brushes.White, this.ClientRectangle, sf);
                Rectangle restartRect = this.ClientRectangle;
                restartRect.Y += 100;
                g.DrawString("Press [ENTER] to Restart", new Font("Segoe UI", 24), Brushes.LightGray, restartRect, sf);
            }

            Particles.Draw(g, camera);
            
            g.ResetTransform();

            if (damageFlashAlpha > 0)
            {
                using (Brush b = new SolidBrush(Color.FromArgb((int)(damageFlashAlpha * 255), Color.Red)))
                    g.FillRectangle(b, this.ClientRectangle);
            }

            // 5. Level Start Notification
            if (levelNotificationTimer > 0)
            {
                float alpha = Math.Min(1.0f, levelNotificationTimer / 40f);
                using (Brush b = new SolidBrush(Color.FromArgb((int)(alpha * 255), Color.White)))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(levelNotificationText, largeFont, b, this.ClientRectangle, sf);
                }
            }

            if (isPaused)
            {
                g.FillRectangle(new SolidBrush(Color.FromArgb(150, 0, 0, 0)), this.ClientRectangle);
                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("PAUSED", new Font("Segoe UI", 48, FontStyle.Bold), Brushes.White, 
                    new Rectangle(0, 0, Width, Height - 100), sf);
                
                g.DrawString("Press ESC to Resume\nPress R to Restart\nPress Q to Quit", 
                    new Font("Segoe UI", 18, FontStyle.Bold), Brushes.LightGray, 
                    new Rectangle(0, 100, Width, Height), sf);
            }

            DrawUI(g);
            DrawExitButton(g);
            DrawTutorialHints(g);
        }

        private void DrawExitButton(Graphics g)
        {
            exitButtonRect = new Rectangle(Width - 50, 10, 40, 40);
            using (Brush b = new SolidBrush(Color.FromArgb(150, 200, 0, 0)))
            {
                g.FillEllipse(b, exitButtonRect);
            }
            using (Pen p = new Pen(Color.White, 3))
            {
                g.DrawLine(p, exitButtonRect.X + 12, exitButtonRect.Y + 12, exitButtonRect.Right - 12, exitButtonRect.Bottom - 12);
                g.DrawLine(p, exitButtonRect.Right - 12, exitButtonRect.Y + 12, exitButtonRect.X + 12, exitButtonRect.Bottom - 12);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (exitButtonRect.Contains(e.Location))
            {
                this.Close();
            }
        }

        private void DrawVictoryScreen(Graphics g)
        {
            // Shifting Background Gradient
            using (LinearGradientBrush lgb = new LinearGradientBrush(this.ClientRectangle, 
                Color.FromArgb(50, 0, 20, 40), 
                Color.FromArgb(150, 20, 0, 50), 
                victoryTimer * 50f))
            {
                g.FillRectangle(lgb, this.ClientRectangle);
            }

            Particles.Draw(g, camera);

            string title = "VICTORY!";
            float bounce = (float)Math.Abs(Math.Sin(victoryTimer)) * 20f;
            
            // Draw Glowing Text (using multiple offsets)
            for (int i = 5; i > 0; i--)
            {
                using (Font f = new Font("Segoe UI", 80 + i, FontStyle.Bold))
                using (Brush b = new SolidBrush(Color.FromArgb(50 / i, Color.Gold)))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(title, f, b, new RectangleF(0, Height / 2 - 200 - bounce, Width, 200), sf);
                }
            }

            using (Font f = new Font("Segoe UI", 80, FontStyle.Bold))
            {
                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(title, f, Brushes.Gold, new RectangleF(0, Height / 2 - 200 - bounce, Width, 200), sf);
            }

            string stats = $"FINAL SCORE: {player.Score}\nTOTAL GEMS: {totalGems}";
            using (Font statFont = new Font("Segoe UI", 24, FontStyle.Bold))
            {
                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };
                g.DrawString(stats, statFont, Brushes.White, new RectangleF(0, Height / 2, Width, 200), sf);
            }

            string prompt = "PRESS [ENTER] TO RESTART  |  [ESC] TO EXIT";
            float alpha = (float)Math.Abs(Math.Sin(victoryTimer * 2)) * 255;
            using (Font promptFont = new Font("Segoe UI", 16, FontStyle.Bold))
            using (Brush b = new SolidBrush(Color.FromArgb((int)alpha, Color.LightGray)))
            {
                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(prompt, promptFont, b, new RectangleF(0, Height - 150, Width, 100), sf);
            }
        }

        private void DrawMainMenu(Graphics g)
        {
            g.Clear(Color.FromArgb(20, 20, 30)); // Deep dark blue background
            
            // Draw a subtle moving gradient background or overlay if we have assets
            if (background != null)
                g.DrawImage(background, new Rectangle(0, 0, Width, Height));

            using (SolidBrush overlay = new SolidBrush(Color.FromArgb(180, 0, 0, 20)))
                g.FillRectangle(overlay, 0, 0, Width, Height);

            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            
            // Title
            using (Font titleFont = new Font("Segoe UI", 72, FontStyle.Bold))
            {
                g.DrawString("TIME-BENDING", titleFont, Brushes.Black, new RectangleF(2, 202, Width, 100), sf);
                g.DrawString("TIME-BENDING", titleFont, Brushes.Cyan, new RectangleF(0, 200, Width, 100), sf);
            }

            using (Font subTitleFont = new Font("Segoe UI", 48, FontStyle.Bold))
            {
                g.DrawString("ADVENTURE", subTitleFont, Brushes.Black, new RectangleF(2, 302, Width, 100), sf);
                g.DrawString("ADVENTURE", subTitleFont, Brushes.White, new RectangleF(0, 300, Width, 100), sf);
            }

            // Press Enter to Start (Animated intensity)
            float intensity = (float)(Math.Sin(DateTime.Now.Ticks / 2000000.0) + 1) / 2f;
            int alpha = (int)(150 + (105 * intensity));
            using (Font promptFont = new Font("Segoe UI", 24, FontStyle.Bold))
            using (SolidBrush promptBrush = new SolidBrush(Color.FromArgb(alpha, Color.White)))
            {
                g.DrawString("PRESS [ENTER] TO START", promptFont, promptBrush, new RectangleF(0, Height - 250, Width, 100), sf);
            }

            // Credits/Hints
            using (Font smallFont = new Font("Segoe UI", 12, FontStyle.Italic))
            {
                g.DrawString("Use Arrow Keys to Move • [T] for Time Stop", smallFont, Brushes.Gray, new RectangleF(0, Height - 100, Width, 50), sf);
            }
        }

        private void DrawTutorialHints(Graphics g)
        {
            if (currentLevel != 1) return;
            
            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center };
            using (Font hintFont = new Font("Segoe UI", 14, FontStyle.Italic | FontStyle.Bold))
            {
                if (player.Position.X < 300)
                    g.DrawString("Arrow Keys to Move & Jump", hintFont, Brushes.White, Width / 2, Height - 120, sf);
                else if (player.Position.X > 500 && player.Position.X < 900)
                    g.DrawString("Jump again in mid-air to DOUBLE JUMP!", hintFont, Brushes.Cyan, Width / 2, Height - 120, sf);
            }
        }

        private void DrawUI(Graphics g)
        {
            g.DrawString("HEALTH", uiFont, Brushes.White, 20, 5);
            g.FillRectangle(Brushes.DimGray, 20, 22, 200, 14);
            if (player.Health > 0 && healthBrush != null)
            {
                RectangleF healthRect = new RectangleF(20, 22, (player.Health / 100f) * 200, 14);
                g.FillRectangle(healthBrush, healthRect);
            }

            string scoreText = $"Score: {player.Score}";
            g.DrawString(scoreText, scoreFont, Brushes.Black, 22, 77);
            g.DrawString(scoreText, scoreFont, Brushes.Gold, 20, 75);

            // Time Stop UI
            g.DrawString("TIME STOP ENERGY", uiFont, Brushes.White, 20, 40);
            g.FillRectangle(Brushes.DimGray, 20, 57, 200, 10);
            float energyPct = GameFrameWork.Core.AbilitySettings.Energy / GameFrameWork.Core.AbilitySettings.MaxEnergy;
            g.FillRectangle(energyBrush, 20, 57, 200 * energyPct, 10);
            
            if (!GameFrameWork.Core.AbilitySettings.IsTimeStopped && GameFrameWork.Core.AbilitySettings.Energy < 30)
                g.DrawString("RECHARGING...", uiFont, Brushes.Red, 20, 68);
            else
                g.DrawString("READY [T]", uiFont, Brushes.Lime, 20, 68);
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SoundManager.Cleanup();
            base.OnFormClosing(e);
        }
    }
}

