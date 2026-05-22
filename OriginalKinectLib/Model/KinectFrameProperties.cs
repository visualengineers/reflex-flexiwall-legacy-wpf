using System;
using CommonClassesLib.Model;
using Microsoft.Kinect;

namespace KinectLib.Model
{
    public class KinectFrameProperties
    {
        public DepthImagePixel[] SourcePixels { get; private set; }
        public Byte[] MappedColorPixels { get; private set; }

        public KinectImagePixelDepthPosition Minimum { get; private set; }

        public KinectImagePixelDepthPosition Maximum { get; private set; }

        public Double Diameter { get { return 2.0 * (Minimum.NormalizedPosition - Maximum.NormalizedPosition).Length; } }

        public bool IsPushingInto { get; set; }

        public bool IsPullingOut { get { return !IsPushingInto; } }

        public Byte[] ThumbMappedColorPixels { get; private set; }
        public bool CreatedThumb { get; private set; }

        public KinectDerivedVectorField VectorField { get; private set; }

        public int TimeStamp { get; private set; }

        public KinectFrameProperties(DepthImagePixel[] source, Byte[] mappedResult, Byte[] thumb, KinectImagePixelDepthPosition min, KinectImagePixelDepthPosition max, KinectDerivedVectorField vectorField, int frameNumber)
        {
            SourcePixels = source;
            MappedColorPixels = mappedResult;
            ThumbMappedColorPixels = thumb;
            Minimum = min;
            Maximum = max;
            CreatedThumb = ThumbMappedColorPixels != null;
            VectorField = vectorField;
            TimeStamp = frameNumber;

        }
    }
}
