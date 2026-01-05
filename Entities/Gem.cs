using EZInput;
using GameFrameWork.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace GameFrameWork
{
    public class Gem : GameObject
    {
        public bool IsExitGem { get; set; } = false; // True = triggers level completion

        public Gem(float x, float y, bool isExitGem = false)
        {
            Position = new PointF(x, y);
            Size = new SizeF(60, 60);
            IsExitGem = isExitGem;
            Sprite = AssetManager.GetImage("gem.png");
        }

        public override void OnCollision(GameObject other)
        {
            if (other is TimeAgent player)
            {
                player.Score += 10; // Increased from 5 to 10
                IsActive = false;

                // Trigger Sound
                SoundManager.PlayGem();
                GameForm.Instance.AddGem(); // Track total gems

                // Trigger Particle Effect
                Color sparkColor = IsExitGem ? Color.Cyan : Color.Gold;
                GameForm.Instance.Particles.CreateExplosion(
                    new PointF(Position.X + Size.Width / 2, Position.Y + Size.Height / 2),
                    sparkColor,
                    15
                );

                if (IsExitGem)
                {
                    GameForm.Instance.LoadNextLevel();
                }
            }
        }


    }
}
