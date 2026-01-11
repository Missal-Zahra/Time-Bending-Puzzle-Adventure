using System.Drawing;

namespace GameFrameWork
{
    public interface ICollidable
    {
        RectangleF Bounds { get; }
        void OnCollision(GameObject other);

        // ✅ Add these to avoid errors
        PointF Position { get; }
        bool IsRigidBody { get; }
    }
    
}