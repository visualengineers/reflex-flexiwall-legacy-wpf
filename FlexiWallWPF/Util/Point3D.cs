namespace FlexiWallWPF.Util
{
    public class Point3D
    {
        public Point3D(double x, double y, double z, int index)
        {
            Z = z;
            Y = y;
            X = x;
            Index = index;
        }

        public double X { get; private set; }
        public double Y { get; private set; }
        public double Z { get; private set; }
        public int Index { get; private set; }
    }
}
