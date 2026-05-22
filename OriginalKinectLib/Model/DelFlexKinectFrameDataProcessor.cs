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
        public KinectFrameProperties ProcessDepthImage(DepthImageFrameReadyEventArgs e, KinectDepthSensorProperties properties)
        {
            using (var depthFrame = e.OpenDepthImageFrame())
            {
                if (depthFrame != null)
                {
                    //int posThreshold = depthFrame.Width / (properties.ThumbNailScale * properties.PositionThreshold);
                    var depthPixels = new DepthImagePixel[depthFrame.PixelDataLength];
                    var colorPixels = new byte[depthFrame.PixelDataLength * sizeof(int)];
                    var smoothedPixels = new byte[64 * 48 * sizeof(int)];
                    var derivedVectorField = properties.VectorField;

                    var width = depthFrame.Width;
                    var skip = derivedVectorField.Skip;

                    // Copy the pixel data from the image to a temporary array
                    depthFrame.CopyDepthImagePixelDataTo(depthPixels);

                    // Get the min and max reliable depth for the current frame
                    var minDepth = depthFrame.MinDepth;
                    var maxDepth = depthFrame.MaxDepth;

                    var range = maxDepth - minDepth;

                    float minDepthScaled = minDepth;
                    float maxDepthScaled = maxDepth;

                    var gaussfilter = new[] { 0.006f, 0.61f, 0.242f, 0.383f, 0.242f, 0.61f, 0.006f };
                    var gausssteps = (gaussfilter.Length - 1) / 2;

                    //if (properties.ScaleValues)
                    //{
                    //    minDepthScaled = minDepth + properties.MinDepth * range;
                    //    maxDepthScaled = minDepth + properties.MaxDepth * range;
                    //}

                    var minDepthValueInImg = new KinectImagePixelDepthPosition(depthFrame.Width / properties.ThumbNailScale, depthFrame.Height / properties.ThumbNailScale) { Position = new Point(100, 100), DepthValue = 255 };
                    var maxDepthValueInImg = new KinectImagePixelDepthPosition(depthFrame.Width / properties.ThumbNailScale, depthFrame.Height / properties.ThumbNailScale) { Position = new Point(100, 100), DepthValue = 0 };
                    var rangeScaled = maxDepthScaled - minDepthScaled;

                    var d = rangeScaled / 256.0f;
                    var oneDivSkip = 1.0 / derivedVectorField.Skip;

                    var listIdx = new Vector2[64 * 48];
                    // Convert the depth to RGB 
                    


#if DEBUG
                    for(var i = 0; i < depthPixels.Length; i++)
                    {
#else
                    System.Threading.Tasks.Parallel.For(0, depthPixels.Length, i =>
                    {
#endif
                        var px = depthPixels[i];
                        var colorPixelIndex = i * 4;

                        // Get the depth for this pixel
                        float depth = px.Depth;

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
                            dValueF -= 255*properties.MinDepth;
                            dValueF *= 1.0f/(properties.MaxDepth - properties.MinDepth);
                            dValueF = dValueF < 0 ? 0 : dValueF > 255 ? 255 : dValueF;
                        }
                        int dValue = Convert.ToInt16(dValueF);

                        var intensity = (byte)((depth < minDepthScaled) ? 0 : dValue);
                        intensity = (byte)((depth > maxDepthScaled) ? 255 : intensity);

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

                        if (div % skip == 0 && modulo % skip == 0)
                        {
                            float deltaX = 0;
                            float deltaY = 0;
                            switch (derivedVectorField.MaskSize)
                            {
                                case VectorFieldMaskSize.ThreeTimesThree:
                                    if (i >= derivedVectorField.Skip &&
                                        div >= derivedVectorField.Skip + gausssteps &&
                                        (i <
                                         derivedVectorField.SizeX * derivedVectorField.Skip * derivedVectorField.SizeY *
                                         derivedVectorField.Skip - 2 * derivedVectorField.Skip &&
                                         div <
                                         derivedVectorField.SizeY * derivedVectorField.Skip -
                                         (derivedVectorField.Skip + gausssteps)))
                                    {
                                        float x1 = 0;
                                        float x2 = 0;
                                        float y1 = 0;
                                        float y2 = 0;

                                        // 5x5 Gauss Filter
                                        for (var idx = 0; idx < gaussfilter.Length; idx++)
                                        {
                                            x1 += (gaussfilter[idx] *
                                                   depthPixels[i + derivedVectorField.Skip - gausssteps + idx].Depth);
                                            x2 += (gaussfilter[idx] *
                                                   depthPixels[i - derivedVectorField.Skip - gausssteps + idx].Depth);
                                            y1 += (gaussfilter[idx] *
                                                   depthPixels[
                                                       (div + derivedVectorField.Skip - gausssteps + idx) *
                                                       depthFrame.Width + modulo].Depth);
                                            y2 += (gaussfilter[idx] *
                                                   depthPixels[
                                                       (div - derivedVectorField.Skip - gausssteps + idx) *
                                                       depthFrame.Width + modulo].Depth);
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


                            var index = (posY * (depthFrame.Width / derivedVectorField.Skip) + posX) * 4;
                            if (index + 4 > smoothedPixels.Length)
                                index = smoothedPixels.Length - 4;

                            listIdx[posY * posX] = new Vector2(posX, posY);

                            var deltaXC = deltaX * 10;
                            deltaXC = deltaXC < 0 ? 0 : deltaXC > 255 ? 255 : deltaXC;

                            var dX = Convert.ToByte(deltaXC);

                            smoothedPixels[index++] = intensity;
                            smoothedPixels[index++] = intensity;
                            smoothedPixels[index++] = intensity;
                            smoothedPixels[index++] = 255;
                        }

                    }
#if !DEBUG
                    
                    );
#endif

                    var c = listIdx.Length;

                    var result = new KinectFrameProperties(depthPixels, colorPixels, smoothedPixels, minDepthValueInImg, maxDepthValueInImg, derivedVectorField, depthFrame.FrameNumber);
                    return result;
                }
            }

            return null;
        }

        public KinectFrameProperties ProcessColorImage(ColorImageFrameReadyEventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
