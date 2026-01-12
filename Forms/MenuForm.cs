using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GameFrameWork
{
    public class MenuForm : Form
    {
        private Panel mainPanel;
        private Panel settingsPanel;
        private Label titleLabel;
        
        // Main Menu Buttons
        private Button btnStart;
        private Button btnSettings;
        private Button btnExit;

        // Settings Controls
        private Button btnBack;
        private Label lblSettingsInfo;

        // Animation
        private System.Windows.Forms.Timer animationTimer;
        private List<Star> stars = new List<Star>();
        private Random random;
        private float titlePulse = 0;
        private bool pulsingUp = true;

        public MenuForm()
        {
            // Lavish Form Properties: "Big Screen" & "Black Theme"
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.Black; // Pitch Black
            this.Text = "Time-Bending Adventure";
            this.DoubleBuffered = true; // Essential for smooth animations

            InitializeLavishUI();
            InitializeAnimations();
        }

        private void InitializeAnimations()
        {
            random = new Random();
            stars = new List<Star>();
            
            // Generate initial stars
            for (int i = 0; i < 100; i++)
            {
                stars.Add(new Star(random.Next(Screen.PrimaryScreen.Bounds.Width), random.Next(Screen.PrimaryScreen.Bounds.Height), random));
            }

            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 16; // ~60 FPS
            animationTimer.Tick += (s, e) => 
            {
                UpdateStars();
                UpdateTitlePulse();
                this.Invalidate(); // Trigger OnPaint
            };
            animationTimer.Start();
        }

        private void UpdateStars()
        {
            foreach (var star in stars)
            {
                star.Y += star.Speed;
                if (star.Y > this.Height)
                {
                    star.Y = 0;
                    star.X = random.Next(this.Width);
                }
            }
        }

        private void UpdateTitlePulse()
        {
            float speed = 2f;
            if (pulsingUp)
            {
                titlePulse += speed;
                if (titlePulse >= 55) pulsingUp = false;
            }
            else
            {
                titlePulse -= speed;
                if (titlePulse <= 0) pulsingUp = true;
            }

            if (titleLabel != null)
            {
                // Pulse from Cyan (100, 200, 255) to White-ish
                int red = Math.Min(255, 100 + (int)titlePulse);
                int green = Math.Min(255, 200 + (int)titlePulse);
                int blue = 255;
                titleLabel.ForeColor = Color.FromArgb(red, green, blue);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Draw Stars
            if (stars != null)
            {
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    foreach (var star in stars)
                    {
                        // Dimmer stars for depth
                        int alpha = (int)(255 * (star.Speed / 5.0f)); 
                        alpha = Math.Max(50, Math.Min(255, alpha));
                        brush.Color = Color.FromArgb(alpha, 255, 255, 255);
                        
                        g.FillEllipse(brush, star.X, star.Y, star.Size, star.Size);
                    }
                }
            }
        }

        private void InitializeLavishUI()
        {
            // --- Title ---
            titleLabel = new Label();
            titleLabel.Text = "TIME BENDER"; 
            titleLabel.Font = new Font("Segoe UI", 72, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(100, 200, 255); 
            titleLabel.AutoSize = true;
            titleLabel.BackColor = Color.Transparent; // Important for bg visibility
            this.Controls.Add(titleLabel);

            // --- Main Panel ---
            mainPanel = new Panel();
            mainPanel.Size = new Size(400, 500); 
            mainPanel.BackColor = Color.Transparent;
            this.Controls.Add(mainPanel);

            // Translucent buttons for effect
            btnStart = CreateLavishButton("START GAME", Color.FromArgb(100, 46, 204, 113));
            btnSettings = CreateLavishButton("SETTINGS", Color.FromArgb(100, 52, 152, 219));
            btnExit = CreateLavishButton("EXIT", Color.FromArgb(100, 231, 76, 60));

            btnStart.Click += (s, e) => StartGame();
            btnSettings.Click += (s, e) => ToggleSettings(true);
            btnExit.Click += (s, e) => Application.Exit();

            mainPanel.Controls.Add(btnStart);
            mainPanel.Controls.Add(btnSettings);
            mainPanel.Controls.Add(btnExit);

            btnStart.Location = new Point(50, 50);
            btnSettings.Location = new Point(50, 150);
            btnExit.Location = new Point(50, 250);

            // --- Settings Panel --- 
            settingsPanel = new Panel();
            settingsPanel.Size = new Size(500, 600);
            settingsPanel.BackColor = Color.FromArgb(240, 40, 40, 50); // High opacity for readability
            settingsPanel.Visible = false; 
            this.Controls.Add(settingsPanel);

            Label lblSetHeader = new Label();
            lblSetHeader.Text = "SETTINGS";
            lblSetHeader.Font = new Font("Segoe UI", 36, FontStyle.Bold);
            lblSetHeader.ForeColor = Color.White;
            lblSetHeader.AutoSize = true;
            lblSetHeader.BackColor = Color.Transparent;
            lblSetHeader.Location = new Point(130, 30);
            settingsPanel.Controls.Add(lblSetHeader);

            lblSettingsInfo = new Label();
            lblSettingsInfo.Text = "Volume: 100%\nDifficulty: Normal\nGraphics: Ultra";
            lblSettingsInfo.Font = new Font("Segoe UI", 18);
            lblSettingsInfo.ForeColor = Color.LightGray;
            lblSettingsInfo.AutoSize = true;
            lblSettingsInfo.BackColor = Color.Transparent;
            lblSettingsInfo.Location = new Point(100, 150);
            settingsPanel.Controls.Add(lblSettingsInfo);

            btnBack = CreateLavishButton("BACK", Color.Gray);
            btnBack.Location = new Point(150, 450);
            btnBack.Click += (s, e) => ToggleSettings(false);
            settingsPanel.Controls.Add(btnBack);

            this.Resize += MenuForm_Resize;
            MenuForm_Resize(this, EventArgs.Empty);
        }

        private Button CreateLavishButton(string text, Color baseColor)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(300, 80);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Color.FromArgb(200, 255, 255, 255);
            btn.BackColor = baseColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            
            // Hover effects
            btn.MouseEnter += (s, e) => 
            {
                btn.BackColor = Color.FromArgb(255, baseColor.R, baseColor.G, baseColor.B); // Full opacity on hover
                btn.FlatAppearance.BorderColor = Color.Cyan;
            };
            btn.MouseLeave += (s, e) => 
            {
                btn.BackColor = baseColor;
                btn.FlatAppearance.BorderColor = Color.FromArgb(200, 255, 255, 255);
            };

            return btn;
        }

        private void MenuForm_Resize(object sender, EventArgs e)
        {
            if (titleLabel != null)
            {
                titleLabel.Left = (this.ClientSize.Width - titleLabel.Width) / 2;
                titleLabel.Top = (this.ClientSize.Height / 4) - (titleLabel.Height / 2);
            }
            if (mainPanel != null)
            {
                mainPanel.Left = (this.ClientSize.Width - mainPanel.Width) / 2;
                mainPanel.Top = (this.ClientSize.Height / 2) - 50; 
            }
            if (settingsPanel != null)
            {
                settingsPanel.Left = (this.ClientSize.Width - settingsPanel.Width) / 2;
                settingsPanel.Top = (this.ClientSize.Height - settingsPanel.Height) / 2;
            }
        }

        private void ToggleSettings(bool show)
        {
            settingsPanel.Visible = show;
            mainPanel.Visible = !show;
        }

        private void StartGame()
        {
            animationTimer.Stop(); // Stop animation to save resources
            this.Hide();
            using(var game = new GameForm(true))
            {
                game.ShowDialog();
            }
            this.Show(); 
            animationTimer.Start();
        }
    }

    public class Star
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Size { get; set; }
        public float Speed { get; set; }

        public Star(int maxX, int maxY, Random rand)
        {
            X = rand.Next(maxX);
            Y = rand.Next(maxY);
            Size = (float)(rand.NextDouble() * 3 + 1); // Size 1-4
            Speed = (float)(rand.NextDouble() * 4 + 1); // Speed 1-5
        }
    }
}


