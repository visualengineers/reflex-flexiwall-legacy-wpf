using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using CommonClassesLib.Model;
using Microsoft.Kinect;

namespace KinectLib.Model
{
    public class StandardKinectFrameDataProcessor : IKinectFrameDataProcessor
    {
        private readonly List<KinectFrameProperties> _smoothingValues = new List<KinectFrameProperties>();
        private readonly int _numSmoothingSamples = 5;


        public KinectFrameProperties ProcessDepthImage(DepthFrameArrivedEventArgs e,
            KinectDepthSensorProperties properties)
        {
            using (var depthFrame = e.FrameReference.AcquireFrame())
            {
                if (depthFrame != null)
                {
                    // int posThreshold = depthFrame.Width / (properties.ThumbNailScale * properties.PositionThreshold);
                    var depthPixels = new ushort[depthFrame.FrameDescription.LengthInPixels];
                    var colorPixels = new byte[depthFrame.FrameDescription.LengthInPixels * 4];

                    var thumbSize =
                        Convert.ToInt32(
                            Math.Ceiling((depthFrame.FrameDescription.LengthInPixels*4.0)/
                                         (properties.ThumbNailScale*properties.ThumbNailScale)));

                    var thumb = new byte[thumbSize];

                    // Copy the pixel data from the image to a temporary array
                    depthFrame.CopyFrameDataToArray(depthPixels);

                    // Get the min and max reliable depth for the current frame
                    int minDepth = depthFrame.DepthMinReliableDistance;
                    int maxDepth = depthFrame.DepthMaxReliableDistance;

                    var range = maxDepth - minDepth;

                    float minDepthScaled = minDepth;
                    float maxDepthScaled = maxDepth;

                    if (properties.ScaleValues)
                    {
                        minDepthScaled = minDepth + properties.MinDepth * range;
                        maxDepthScaled = minDepth + properties.MaxDepth * range;
                    }

                    var rangeScaled = maxDepthScaled - minDepthScaled;

                    var d = rangeScaled / 256.0f;

                    // Convert the depth to RGB
                    // 

                    var minDepthValueInImg = new KinectImagePixelDepthPosition(depthFrame.FrameDescription.Width / properties.ThumbNailScale, depthFrame.FrameDescription.Height / properties.ThumbNailScale) { Position = new Point(100, 100), DepthValue = 255 };
                    var maxDepthValueInImg = new KinectImagePixelDepthPosition(depthFrame.FrameDescription.Width / properties.ThumbNailScale, depthFrame.FrameDescription.Height / properties.ThumbNailScale) { Position = new Point(100, 100), DepthValue = 0 };
                    
                    Parallel.For(0, depthPixels.Length, i =>
                    {
                        var px = depthPixels[i];
                        var colorPixelIndex = i * 4;

                        // Get the depth for this pixel
                        var depth = px;

                        // To convert to a byte, we're discarding the most-significant
                        // rather than least-significant bits.
                        // We're preserving detail, although the intensity will "wrap."
                        // Values outside the reliable depth range are mapped to 0 (black).

                        // Note: Using conditionals in this loop could degrade performance.
                        // Consider using a lookup table instead when writing production code.
                        // See the KinectDepthViewer class used by the KinectExplorer sample
                        // for a lookup table example.

                        var dValueF = (depth - minDepthScaled) / d;
                        if (d < 0.0001)
                            dValueF = 255;
                        int dValue = Convert.ToInt16(dValueF);

                        //byte intensity = (byte)(depth >= minDepth && depth <= maxDepth ? depth : 0);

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

                        // We're outputting BGRA

                        // compute row/col in image (needed to determine whether thumb pixel must be extracted)
                        var col = i % depthFrame.FrameDescription.Width;
                        var row = i / depthFrame.FrameDescription.Width;


                        // write thumbnail pixels (every nth cell)
                        if (col % properties.ThumbNailScale == 0 && row % properties.ThumbNailScale == 0 && i < thumb.Length-4)
                        {
                            var rowThumb = row / properties.ThumbNailScale;
                            var colThumb = col / properties.ThumbNailScale;

                            var idx = 4 * (rowThumb * (depthFrame.FrameDescription.Width / properties.ThumbNailScale) + colThumb);
                            thumb[idx] = intensity;
                            thumb[idx + 1] = intensity;
                            thumb[idx + 2] = intensity;
                            thumb[idx + 3] = intensity;


                            //if (intensity < minDepthValueInImg.DepthValue)
                            //{
                            //    Point pos = ReconstructImgCoords(colorPixelIndex, 4, depthFrame.Width);
                            //    if (ValidatePosition(pos, depthFrame.Width, depthFrame.Height, posThreshold))
                            //    {
                            //        minDepthValueInImg.DepthValue = intensity;
                            //        minDepthValueInImg.Position = pos;
                            //        minDepthValueInImg.OriginalIndex = colorPixelIndex;
                            //    }
                            //}
                            //else if (intensity > maxDepthValueInImg.DepthValue)
                            //{
                            //    Point pos = ReconstructImgCoords(colorPixelIndex, 4, depthFrame.Width);
                            //    if (ValidatePosition(pos, depthFrame.Width, depthFrame.Height, posThreshold))
                            //    {
                            //        maxDepthValueInImg.DepthValue = intensity;
                            //        maxDepthValueInImg.Position = pos;
                            //        maxDepthValueInImg.OriginalIndex = colorPixelIndex;
                            //    }
                            //}
                        }




                    });
                    /* creating thumb 
                    for (int i = 0; i < thumb.Length; i+= 4)
                    {
                        //if (i % 4 != 0)
                        //    continue;

                        var intensity = thumb[i];

                        if (intensity < minDepthValueInImg.DepthValue)
                        {
                            Point pos = ReconstructImgCoords(i, 4, depthFrame.Width / properties.ThumbNailScale);
                            if (ValidatePosition(pos, depthFrame.Width / properties.ThumbNailScale, depthFrame.Height / properties.ThumbNailScale, posThreshold))
                            {
                                minDepthValueInImg.DepthValue = intensity;
                                minDepthValueInImg.Position = pos;
                                minDepthValueInImg.OriginalIndex = i;
                            }
                        }
                        else if (intensity > maxDepthValueInImg.DepthValue)
                        {
                            Point pos = ReconstructImgCoords(i, 4, depthFrame.Width / properties.ThumbNailScale);
                            if (ValidatePosition(pos, depthFrame.Width / properties.ThumbNailScale, depthFrame.Height / properties.ThumbNailScale, posThreshold))
                            {
                                maxDepthValueInImg.DepthValue = intensity;
                                maxDepthValueInImg.Position = pos;
                                maxDepthValueInImg.OriginalIndex = i;
                            }
                        }
                    }

                    bool pullFromSurface = maxDepthValueInImg.DepthValue > properties.PushPullThreshold;

                    if (pullFromSurface)
                    {
                        // find pixel with max depth next to pixel with minDepth
                        minDepthValueInImg = FindNextNeighbour(maxDepthValueInImg, minDepthValueInImg, thumb,
                            depthFrame.Width / properties.ThumbNailScale,
                            depthFrame.Height / properties.ThumbNailScale, posThreshold);

                    }
                    else
                    {
                        // find pixel with max depth next to pixel with minDepth
                        maxDepthValueInImg = FindNextNeighbour(minDepthValueInImg, maxDepthValueInImg, thumb,
                            depthFrame.Width/properties.ThumbNailScale,
                            depthFrame.Height/properties.ThumbNailScale, posThreshold);
                    }
                    
                    var result = new KinectFrameProperties(depthPixels, colorPixels, thumb, minDepthValueInImg, maxDepthValueInImg) { IsPushingInto = !pullFromSurface };
                    
                    result = SmoothFramePositions(result, depthFrame.Width/properties.ThumbNailScale);

                    //int thumbMinIdx = (minDepthValueInImg.OriginalIndex/
                    //                  (properties.ThumbNailScale*properties.ThumbNailScale)) * depthFrame.BytesPerPixel;
                    //int thumbMaxIdx = (maxDepthValueInImg.OriginalIndex /
                    //                  (properties.ThumbNailScale * properties.ThumbNailScale)) * depthFrame.BytesPerPixel;

                    int thumbMinIdx = ReconstructIndex(minDepthValueInImg.Position, 4, depthFrame.Width) / (properties.ThumbNailScale*properties.ThumbNailScale); 
                    int thumbMaxIdx = ReconstructIndex(maxDepthValueInImg.Position, 4, depthFrame.Width) / (properties.ThumbNailScale*properties.ThumbNailScale);

                    // int thumbMinIdx = minDepthValueInImg.OriginalIndex;
                    // int thumbMaxIdx = maxDepthValueInImg.OriginalIndex;

                    //TODO: why are these values sometimes out of range ?
                    thumbMinIdx = Clamp(0, thumb.Length - 3, thumbMinIdx);
                    thumbMaxIdx = Clamp(0, thumb.Length - 3, thumbMaxIdx);

                    thumb[thumbMinIdx] = 0;
                    thumb[thumbMinIdx + 1] = 255;
                    thumb[thumbMinIdx + 2] = 0;

                    thumb[thumbMaxIdx] = 255;
                    thumb[thumbMaxIdx + 1] = 0;
                    thumb[thumbMaxIdx + 2] = 0;


                    int thumbNewMinIdx = result.Minimum.OriginalIndex;
                    int thumbNewMaxIdx = result.Maximum.OriginalIndex;

                    //TODO: why are these values sometimes out of range ?
                    thumbNewMinIdx = Clamp(0, thumb.Length - 3, thumbNewMinIdx);
                    thumbNewMaxIdx = Clamp(0, thumb.Length - 3, thumbNewMaxIdx);

                    thumb[thumbNewMinIdx] = 0;
                    thumb[thumbNewMinIdx + 1] = 255;
                    thumb[thumbNewMinIdx + 2] = 255;

                    thumb[thumbNewMaxIdx] = 255;
                    thumb[thumbNewMaxIdx + 1] = 255;
                    thumb[thumbNewMaxIdx + 2] = 0;

                     */
                    var result = new KinectFrameProperties(depthPixels, colorPixels, thumb, minDepthValueInImg, maxDepthValueInImg, null, depthFrame.RelativeTime.Milliseconds) { IsPushingInto = false };
                    return result;
                }
            }

            return null;
        }

        public KinectFrameProperties ProcessColorImage(ColorFrameArrivedEventArgs e)
        {
            throw new NotImplementedException();
        }

        // maybe move to KinectImagePixelDepthPosition
        private Point ReconstructImgCoords(int pixelIdx, int bitDepth, int imgWidth)
        {
            var idx = pixelIdx / bitDepth;
            var x = idx % imgWidth;
            var y = idx / imgWidth;

            return new Point(x, y);
        }

        // maybe move to KinectImagePixelDepthPosition
        private int ReconstructIndex(Point pos, int bitDepth, int imgWidth)
        {
            var idx = ((int)pos.X + (int)pos.Y * imgWidth) * bitDepth;
            return idx;
        }


        private bool ValidatePosition(Point pos, int width, int height, int threshold)
        {
            return
                pos.X > threshold &&
                pos.X < width - threshold &&
                pos.Y > threshold &&
                pos.Y < height - threshold;
        }

        private KinectImagePixelDepthPosition FindNextNeighbour(KinectImagePixelDepthPosition center,
            KinectImagePixelDepthPosition seekPosition, byte[] depthImg, int width, int height, int threshold)
        {
            var diameter = (seekPosition.Position - center.Position).LengthSquared;

            for (var i = 0; i < depthImg.Length; i+=4)
            {
                // only valid for pixels near the given position
                //TODO: > 0.9 and < 1.1 * pos ?
                if (depthImg[i] >= 0.9 * seekPosition.DepthValue)
                    continue;

                var intensity = depthImg[i];

                var pos = ReconstructImgCoords(i, 4, width);
                var newDiam = (center.Position - pos).LengthSquared;

                if (newDiam < diameter &&
                    ValidatePosition(pos, width, height, threshold))
                {
                    seekPosition.DepthValue = intensity;
                    seekPosition.Position = pos;
                    seekPosition.OriginalIndex = i;
                }
            }

            return seekPosition;
        }

        // TODO: Call By Reference !
        /// <summary>
        /// Smoothes the computed min/max position over the given number of frames (<see cref="_numSmoothingSamples">_numSmoothingSamples</see> using a moving average smoothing.
        /// </summary>
        /// <param name="newSample">current depth image sample containing min and max parameters</param>
        /// <param name="imgWidth">width of depth sample, needed to reconstruct pixel position from pixel index.</param>
        /// <returns></returns>
        private KinectFrameProperties SmoothFramePositions(KinectFrameProperties newSample, int imgWidth)
        {
            // clear List if nessesary
            var removeCount = _smoothingValues.Count - _numSmoothingSamples;
            if (removeCount > 0)
            {
                _smoothingValues.RemoveRange(0, removeCount);
            }

            _smoothingValues.Add(newSample);

            //TODO: Refactor !
            var centerMin = new Point(0, 0);
            var centerMax = new Point(0, 0);
            var numSamples = 0;

            foreach (var prop in _smoothingValues)
            {
                numSamples++;
                centerMin.X += prop.Minimum.Position.X;
                centerMin.Y += prop.Minimum.Position.Y;

                centerMax.X += prop.Maximum.Position.X;
                centerMax.Y += prop.Maximum.Position.Y;
            }

            centerMin.X /= numSamples;
            centerMin.Y /= numSamples;

            centerMax.X /= numSamples;
            centerMax.Y /= numSamples;

            var minIdx = ReconstructIndex(centerMin, 4, imgWidth);
            var maxIdx = ReconstructIndex(centerMax, 4, imgWidth);

            newSample.Minimum.Position = centerMin;
            newSample.Minimum.OriginalIndex = minIdx;

            newSample.Maximum.Position = centerMax;
            newSample.Maximum.OriginalIndex = maxIdx;
                    
            return newSample;
        }

        private static int Clamp(int min, int max, int value)
        {
            var result = Math.Max(min, value);
            result = Math.Min(max, result);
            return result;
        }
    }
}
