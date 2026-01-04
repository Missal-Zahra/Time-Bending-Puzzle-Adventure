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
        static SoundPlayer gemSound = new SoundPlayer(
    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/gem.wav")
);

        public Gem(float x, float y)
        {
            Position = new PointF(x, y);
            Size = new SizeF(40, 40);
            Sprite = Image.FromFile(
                System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Assets/gem.png"
                )
            );
        }

        public override void OnCollision(GameObject other)
        {
            if (other is TimeAgent player)
            {
                player.Score += 5;
                IsActive = false;

                GameForm.Instance.LoadNextLevel(); // 👈
            }
        }


    }
}
