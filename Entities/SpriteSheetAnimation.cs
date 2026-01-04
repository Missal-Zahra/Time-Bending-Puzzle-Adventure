using System.Drawing;

public class SpriteSheetAnimation
{
    private Image spriteSheet;
    private int frameWidth;
    private int frameHeight;
    private int totalFrames;
    private int currentFrame;
    private float frameTime;
    private float timer;

    public SpriteSheetAnimation(
        Image spriteSheet,
        int frameWidth,
        int frameHeight,
        int totalFrames,
        float frameTime)
    {
        this.spriteSheet = spriteSheet;
        this.frameWidth = frameWidth;
        this.frameHeight = frameHeight;
        this.totalFrames = totalFrames;
        this.frameTime = frameTime;
    }

    public void Update()
    {
        timer += 0.016f;
        if (timer >= frameTime)
        {
            currentFrame = (currentFrame + 1) % totalFrames;
            timer = 0f;
        }
    }

    public Image GetFrame()
    {
        Bitmap frame = new Bitmap(frameWidth, frameHeight);
        using (Graphics g = Graphics.FromImage(frame))
        {
            g.DrawImage(
                spriteSheet,
                new Rectangle(0, 0, frameWidth, frameHeight),
                new Rectangle(
                    currentFrame * frameWidth,
                    0,
                    frameWidth,
                    frameHeight),
                GraphicsUnit.Pixel);
        }
        return frame;
    }
}

