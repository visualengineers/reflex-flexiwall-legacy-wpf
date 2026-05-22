using System;
using CommonClassesLib.Model;
using CommonClassesLib.Util;
using Microsoft.Kinect;
using SharpDX;
using Point = System.Windows.Point;

namespace KinectLib.Model
{
    public class DelFlexKinectFrameDataProcessor : IKinectFrameDataProcessor
    {
        private byte[] _depthPixels;
        private FrameDescription _depthFrameDescription;

        private readonly int _vectorFieldWidth;
        private readonly int _vectorFieldHeight;
        public DelFlexKinectFrameDataProcessor(int width, int height)
        {
            _vectorFieldWidth = width;
            _vectorFieldHeight = height;
        }


        public KinectFrameProperties ProcessDepthImage(DepthFrameArrivedEventArgs e, KinectDepthSensorProperties properties)
        {
            KinectFrameProperties result = null;

            using (var depthFrame = e.FrameReference.AcquireFrame())
            {
                if (depthFrame != null)
                {

                    if (_depthPixels == null)
                        _depthPixels = new byte[depthFrame.FrameDescription.Width * depthFrame.FrameDescription.Height];

                    if (_depthFrameDescription == null)
                        _depthFrameDescription = depthFrame.FrameDescription;

                    using (var buffer = depthFrame.LockImageBuffer())
                    {
                        // verify data and write the color data to the display bitmap
                        if ((_depthFrameDescription.Width * _depthFrameDescription.Height) ==
                            (buffer.Size / _depthFrameDescription.BytesPerPixel))
                        {
                            var depthBuffer = buffer.UnderlyingBuffer;

                            result = ProcessDepthFrameData(depthBuffer, buffer.Size, depthFrame.DepthMinReliableDistance,
                                depthFrame.DepthMaxReliableDistance, properties, depthFrame.RelativeTime.Milliseconds);

                        }
                    }
                }
            }


            return result;
        }

        private unsafe KinectFrameProperties ProcessDepthFrameData(IntPtr depthFrameData, uint depthFrameDataSize,
            ushort minDepth, ushort maxDepth, KinectDepthSensorProperties properties, long key)
        {


            //int posThreshold = depthFrame.Width / (properties.ThumbNailScale * properties.PositionThreshold);
            var depthPixelPointer = (ushort*)depthFrameData;

            var depthPixels = new ushort[_depthFrameDescription.LengthInPixels * sizeof(int)];
            var colorPixels =
                new byte[
                    _depthFrameDescription.LengthInPixels * sizeof(int)];
            var smoothedPixels = new byte[_vectorFieldWidth * _vectorFieldHeight * sizeof(int)];
            var derivedVectorField = properties.VectorField;


            var width = _depthFrameDescription.Width;
            var skip = derivedVectorField.Skip;

            // Copy the pixel data from the image to a temporary array
            // depthFrame.CopyFrameDataToArray(depthPixels);

            // Get the min and max reliable depth for the current frame
            var range = maxDepth - minDepth;

            float minDepthScaled = minDepth;
            float maxDepthScaled = maxDepth;

            var gaussFilter = new[] { 0.006f, 0.61f, 0.242f, 0.383f, 0.242f, 0.61f, 0.006f };
            var gaussSteps = (gaussFilter.Length - 1) / 2;

            //if (properties.ScaleValues)
            //{
            //    minDepthScaled = minDepth + properties.MinDepth * range;
            //    maxDepthScaled = minDepth + properties.MaxDepth * range;
            //}

            var minDepthValueInImg =
                new KinectImagePixelDepthPosition(
                    _depthFrameDescription.Width / properties.ThumbNailScale,
                    _depthFrameDescription.Height / properties.ThumbNailScale)
                {
                    Position = new Point(100, 100),
                    DepthValue = 255
                };
            var maxDepthValueInImg =
                new KinectImagePixelDepthPosition(
                    _depthFrameDescription.Width / properties.ThumbNailScale,
                    _depthFrameDescription.Height / properties.ThumbNailScale)
                {
                    Position = new Point(100, 100),
                    DepthValue = 0
                };
            var rangeScaled = maxDepthScaled - minDepthScaled;

            var d = rangeScaled / 256.0f;
            var oneDivSkip = 1.0 / derivedVectorField.Skip;

            var listIdx = new Vector2[derivedVectorField.SizeX * derivedVectorField.SizeY];
            // Convert the depth to RGB 



#if DEBUG
            for (var i = 0; i < (int)depthFrameDataSize / _depthFrameDescription.BytesPerPixel; i++)
            {
#else
            System.Threading.Tasks.Parallel.For(0, (int)(depthFrameDataSize / _depthFrameDescription.BytesPerPixel), i =>
        {
#endif
                var px = depthPixelPointer[i];
                depthPixels[i] = px;
                var colorPixelIndex = i * 4;

                // Get the depth for this pixel
                float depth = px;

                // To convert to a byte, we're discarding the most-significant
                // rather than least-significant bits.
                // We're preserving detail, although the intensity will "wrap."
                // Values outside the reliable depth range are mapped to 0 (black).

                // Note: Using conditionals in this loop could degrade performance.
                // Consider using a lookup table instead when writing production code.
                // See the KinectDepthViewer class used by the KinectExplorer sample
                // for a lookup table example.

                var dValueF = (depth - minDepthScaled) / d;

                if (properties.ScaleValues)
                {
                    dValueF -= 255 * properties.MinDepth;
                    dValueF *= 1.0f / (properties.MaxDepth - properties.MinDepth);
                    dValueF = dValueF < 0 ? 0 : dValueF > 255 ? 255 : dValueF;
                }
                int dValue = Convert.ToInt16(dValueF);

                var intensity = (byte)((depth < minDepthScaled) ? 0 : dValue);
                intensity = (byte)((depth > maxDepthScaled) ? 255 : intensity);

                // var intensity = (byte) (px/(8000/256));

                // Write out blue byte
                colorPixels[colorPixelIndex++] = intensity;

                // Write out green byte
                colorPixels[colorPixelIndex++] = intensity;

                // Write out red byte                        
                colorPixels[colorPixelIndex++] = intensity;

                // Write alpha                      
                colorPixels[colorPixelIndex++] = 255;

                //TODO: Mask Size 3-5-7 und Scale 1-2-4
                // Get Abs(x-x-1), Abs(x-x+1), 
                //
                //if (properties.CreateDiffVectorField)
                //
                //{



                var modulo = i % width;
                var div = i / width;

                if (modulo % skip == 0 && div % skip == 0)
                {
                    float deltaX = 0;
                    float deltaY = 0;
                    switch (derivedVectorField.MaskSize)
                    {
                        case VectorFieldMaskSize.ThreeTimesThree:
                            if (i >= derivedVectorField.Skip &&
                                div >= derivedVectorField.Skip + gaussSteps &&
                                (i <
                                 derivedVectorField.SizeX * derivedVectorField.Skip * derivedVectorField.SizeY *
                                 derivedVectorField.Skip - 2 * derivedVectorField.Skip &&
                                 div <
                                 derivedVectorField.SizeY * derivedVectorField.Skip -
                                 (derivedVectorField.Skip + gaussSteps)))
                            {
                                float x1 = 0;
                                float x2 = 0;
                                float y1 = 0;
                                float y2 = 0;

                                // 5x5 Gauss Filter
                                for (var idx = 0; idx < gaussFilter.Length; idx++)
                                {
                                    x1 += (gaussFilter[idx] *
                                           depthPixelPointer[i + derivedVectorField.Skip - gaussSteps + idx]);
                                    x2 += (gaussFilter[idx] *
                                           depthPixelPointer[i - derivedVectorField.Skip - gaussSteps + idx]);
                                    y1 += (gaussFilter[idx] *
                                           depthPixelPointer[
                                               (div + derivedVectorField.Skip - gaussSteps + idx) *
                                               _depthFrameDescription.Width + modulo]);
                                    y2 += (gaussFilter[idx] *
                                           depthPixelPointer[
                                               (div - derivedVectorField.Skip - gaussSteps + idx) *
                                               _depthFrameDescription.Width + modulo]);
                                }

                                //umrechnen in intensity von x + Skip
                                dValueF = x1 / d;
                                if (properties.ScaleValues)
                                {
                                    dValueF -= 255 * properties.MinDepth;
                                    dValueF *= 1.0f / (properties.MaxDepth - properties.MinDepth);
                                }
                                dValue = Convert.ToInt16(dValueF);
                                var intensityXp1 = dValue;

                                //umrechnen in intensity von x - Skip
                                dValueF = x2 / d;
                                if (properties.ScaleValues)
                                {
                                    dValueF -= 255 * properties.MinDepth;
                                    dValueF *= 1.0f / (properties.MaxDepth - properties.MinDepth);
                                }
                                dValue = Convert.ToInt16(dValueF);
                                var intensityXp2 = dValue;

                                //umrechnen in intensity von y + Skip
                                dValueF = y1 / d;
                                if (properties.ScaleValues)
                                {
                                    dValueF -= 255 * properties.MinDepth;
                                    dValueF *= 1.0f / (properties.MaxDepth - properties.MinDepth);
                                }
                                dValue = Convert.ToInt16(dValueF);
                                var intensityYp1 = dValue;

                                //umrechnen in intensity von y - Skip
                                dValueF = y2 / d;
                                if (properties.ScaleValues)
                                {
                                    dValueF -= 255 * properties.MinDepth;
                                    dValueF *= 1.0f / (properties.MaxDepth - properties.MinDepth);
                                }
                                dValue = Convert.ToInt16(dValueF);
                                var intensityYp2 = dValue;

                                deltaX = intensityXp1 - intensityXp2;
                                deltaY = intensityYp1 - intensityYp2;
                            }
                            break;
                        case VectorFieldMaskSize.FiveTimesFive:
                            // TODO: Implement
                            //if (i >= 2 && modulo >= 2 && (i < (derivedVectorField.SizeX * derivedVectorField.SizeY) - 2 && modulo < derivedVectorField.SizeY - 2))
                            //{
                            //    // Mitteln
                            //    deltaX = depth - (depthPixels[i - 2].Depth + depthPixels[i - 1].Depth + depth + depthPixels[i + 1].Depth + depthPixels[i + 2].Depth) / 5;
                            //    deltaY = depth - (depthPixels[(modulo - 2) * depthFrame.Width + rest].Depth + depthPixels[(modulo - 1) * depthFrame.Width + rest].Depth + depth + depthPixels[(modulo + 1) * depthFrame.Width + rest].Depth + depthPixels[(modulo + 2) * depthFrame.Width + rest].Depth) / 5;
                            //    // Abstand
                            //    //deltaX = (Math.Abs(depth - depthPixels[i - 2].Depth) + Math.Abs(depth - depthPixels[i - 1].Depth) + Math.Abs(depth - depthPixels[i + 1].Depth) + Math.Abs(depth - depthPixels[i + 2].Depth))/4;
                            //    //deltaY = (Math.Abs(depth - depthPixels[(modulo - 2) * depthFrame.Width + rest].Depth) +
                            //    //          Math.Abs(depth - depthPixels[(modulo - 1) * depthFrame.Width + rest].Depth) +
                            //    //          Math.Abs(depth - depthPixels[(modulo + 1) * depthFrame.Width + rest].Depth) +
                            //    //          Math.Abs(depth - depthPixels[(modulo + 2) * depthFrame.Width + rest].Depth)) / 4;
                            //}
                            break;
                        case VectorFieldMaskSize.SevenTimesSeven:
                            // TODO: Implement
                            //if (i >= 3 && modulo >= 3 && (i < (derivedVectorField.SizeX * derivedVectorField.SizeY) - 3 && modulo < derivedVectorField.SizeY - 3))
                            //{
                            //    deltaX = (Math.Abs(depth - depthPixels[i - 3].Depth) +
                            //              Math.Abs(depth - depthPixels[i - 2].Depth) +
                            //              Math.Abs(depth - depthPixels[i - 1].Depth) +
                            //              Math.Abs(depth - depthPixels[i + 1].Depth) +
                            //              Math.Abs(depth - depthPixels[i + 2].Depth) +
                            //              Math.Abs(depth - depthPixels[i + 3].Depth)) / 7;
                            //    deltaY = (Math.Abs(depth - depthPixels[(modulo - 3) * depthFrame.Width + rest].Depth) +
                            //              Math.Abs(depth - depthPixels[(modulo - 2) * depthFrame.Width + rest].Depth) +
                            //              Math.Abs(depth - depthPixels[(modulo - 1) * depthFrame.Width + rest].Depth) +
                            //              Math.Abs(depth - depthPixels[(modulo + 1) * depthFrame.Width + rest].Depth) +
                            //              Math.Abs(depth - depthPixels[(modulo + 2) * depthFrame.Width + rest].Depth) +
                            //              Math.Abs(depth - depthPixels[(modulo + 3) * depthFrame.Width + rest].Depth)) / 7;
                            //}
                            break;

                    }
                    //}



                    var posX = (int)(oneDivSkip * modulo);
                    var posY = (int)(oneDivSkip * div);

                    derivedVectorField.SetVectorAt(posX, posY, intensity, new Vector2(deltaX, deltaY));


                    var index = (posY * (_depthFrameDescription.Width / derivedVectorField.Skip) + posX) * 4;
                    if (index + 4 > smoothedPixels.Length)
                        index = smoothedPixels.Length - 4;

                    listIdx[posY * posX] = new Vector2(posX, posY);

                    var deltaXC = deltaX * 8;
                    deltaXC = deltaXC < 0 ? 0 : deltaXC > 255 ? 255 : deltaXC;

                    var dX = Convert.ToByte(deltaXC);



                    smoothedPixels[index++] = (byte) Math.Abs(deltaY - deltaX);
                    smoothedPixels[index++] = (byte)Math.Abs(deltaY - deltaX);
                    smoothedPixels[index++] = (byte)Math.Abs(deltaY - deltaX);
                    smoothedPixels[index++] = 255;


                }

            }
#if !DEBUG

        );
#endif


            var c = listIdx.Length;

            return new KinectFrameProperties(depthPixels, colorPixels, smoothedPixels,
                minDepthValueInImg, maxDepthValueInImg, derivedVectorField,
                (int)key);
        }

        public KinectFrameProperties ProcessColorImage(ColorFrameArrivedEventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
