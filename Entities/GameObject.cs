using GameFrameWork.Entities;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GameFrameWork
{
    public class GameObject : IDrawable, IUpdatable, IMovable, ICollidable, IPhysicsObject
    {
        // Position of the object in the game world (encapsulated state)
        public PointF Position { get; set; }

        // Size of the object (width and height)
        // Used to compute the bounding box for collision detection (single responsibility: size responsibility)
        public SizeF Size { get; set; }
        public AnimationComponent? Animation;


        // Velocity of the object (speed and direction)
        // Part of the IMovable contract and used by physics systems to update positions
        public PointF Velocity { get; set; } = PointF.Empty;

        // Whether this object is active (used for cleanup)
        public bool IsActive { get; set; } = true;

        // Physics related properties (optional)
        public bool HasPhysics { get; set; } = false;

        // Custom gravity 
        public float? CustomGravity { get; set; } = null;

        // Mark this object as a rigid body. When a rigid body collides, it should stop
        // (velocity will be cleared and physics disabled to prevent gravity from moving it).
        public bool IsRigidBody { get; set; } = false;
        public bool IsTimeImmune { get; set; } = false;

        // Optional sprite for rendering
        public Image? Sprite { get; set; } = null;

        public RectangleF Bounds => new RectangleF(Position, Size);

        public virtual void Update(GameTime gameTime)
        {
            Animation?.Update();
            if (!HasPhysics)
            {
                Position = new PointF(Position.X + Velocity.X, Position.Y + Velocity.Y);
            }
        }

        public virtual void Draw(Graphics g)
        {
            if (Sprite != null)
                g.DrawImage(Sprite, Position.X, Position.Y, Size.Width, Size.Height);
            else
                g.FillRectangle(Brushes.Gray, Position.X, Position.Y, Size.Width, Size.Height);
        }

        // Called when this object collides with another. Default does nothing.
        // Override in derived classes to implement domain-specific reactions (damage, pickup, deactivate).
        // Demonstrates polymorphism and single responsibility: collision reaction is left to the object itself.
        public virtual void OnCollision(GameObject other)
        {
            // Default behavior: Do nothing
        }
    }
}