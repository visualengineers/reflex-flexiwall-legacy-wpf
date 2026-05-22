namespace CommonClassesLib.Util
{
    public class Vector4D
    {
        public float X { get; set; }

        public float Y { get; set; }

        public float Depth { get; set; }

        public int Confidence { get; set; }

        public Vector4D(float x, float y, float depth, int confidence)
        {
            X = x;
            Y = y;
            Depth = depth;
            Confidence = confidence;
        }

    }
}
