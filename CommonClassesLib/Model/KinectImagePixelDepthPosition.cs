using System.Windows;

namespace CommonClassesLib.Model
{
    public class KinectImagePixelDepthPosition
    {
        public Point Position { get; set; }

        public Point NormalizedPosition { get { return ComputeNormalizedPosition(); } } 

        public int DepthValue { get; set; }

        public int FrameWidth { get; private set; }

        public int FrameHeight { get; private set; }

        public int OriginalIndex { get; set; }

        public KinectImagePixelDepthPosition(int width, int height)
        {
            FrameWidth = width;
            FrameHeight = height;
        }

        private Point ComputeNormalizedPosition()
        {
            return ComputeNormalizedPosition(Position, FrameWidth, FrameHeight);
        }

        private static Point ComputeNormalizedPosition(Point absolutePos, int width, int height)
        {
            return new Point(absolutePos.X / width, absolutePos.Y / width);
        }
    }
}
