using SharpDX;

namespace FlexiWallWPF.Util
{
    public class VectorPoint
    {
        public float StartX { get; set; }
        public float StartY { get; set; }
        public float EndX { get; set; }
        public float EndY { get; set; }

        public VectorPoint(int x, int y, Vector2 direction)
        {
            var vec = new Vector2(x, y);
            StartX = vec.X;
            StartY = vec.Y;
            //direction.Normalize();
            EndX = StartX + 1 * direction.X;
            EndY = StartY + 1 * direction.Y;
         }
    }
}
