using System;
using CommonClassesLib.Model;

namespace DepthSensorModule.Summary.Models
{
    public class FrameDataProcessingProperties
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

        public string GetExtendedString()
        {

            var thresholds = "";
            var i = 0;
            if (LayerThresholds != null)
            {
                foreach (var thresh in LayerThresholds)
                {
                    thresholds += $"[{i}]: {thresh}";

                    if (i < LayerThresholds.Length)
                        thresholds += Environment.NewLine;

                    i++;
                }
            }

            return 
                $"{GetType().FullName}: {Environment.NewLine}"+
                $"{nameof(MinDepth)}: {MinDepth}{Environment.NewLine}" +
                $"{nameof(MaxDepth)}: {MaxDepth}{Environment.NewLine}" +
                $"{nameof(ScaleValues)}: {ScaleValues}{Environment.NewLine}" +
                $"{nameof(LayerThresholds)}: {thresholds}{Environment.NewLine}" +
                $"{nameof(ThumbNailScale)}: {ThumbNailScale}{Environment.NewLine}" +
                $"{nameof(PositionThreshold)}: {PositionThreshold}{Environment.NewLine}" +
                $"{nameof(MaxMinDifferenceThreshold)}: {MaxMinDifferenceThreshold}{Environment.NewLine}" +
                $"{nameof(VectorField)}: {VectorField.SizeX} x {VectorField.SizeY}";
        }
    }
}
