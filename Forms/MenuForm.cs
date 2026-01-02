using System;
using System.Drawing;
using System.Windows.Forms;

namespace GameFrameWork
{
    public class MenuForm : Form
    {
        private Button startButton;
        private Button exitButton;

        public MenuForm()
        {
            Width = 600;
            Height = 400;
            Text = "Time-Bending Adventure";
            StartPosition = FormStartPosition.CenterScreen;

            startButton = new Button() { Text = "Start Game", Width = 120, Height = 50, Left = 240, Top = 150 };
            exitButton = new Button() { Text = "Exit", Width = 120, Height = 50, Left = 240, Top = 220 };

            startButton.Click += (s, e) =>
            {
                this.Hide();
                GameForm gameForm = new GameForm();
                gameForm.ShowDialog();
                this.Close();
            };

            exitButton.Click += (s, e) => Application.Exit();

            Controls.Add(startButton);
            Controls.Add(exitButton);
        }
    }
}


