namespace CommonClassesLib.Model
{
    public class KinectDepthSensorProperties
    {
        public float MinDepth { get; set; }
        public float MaxDepth { get; set; }
        public bool ScaleValues { get; set; }

        public int[] LayerThresholds { get; set; }

        public int ThumbNailScale { get; set; }

        public int PositionThreshold { get; set; }

        public int PushPullThreshold { get; set; }

        public int MaxMinDifferenceThreshold { get; set; }

        public KinectDerivedVectorField VectorField { get; set; }
    }
}
