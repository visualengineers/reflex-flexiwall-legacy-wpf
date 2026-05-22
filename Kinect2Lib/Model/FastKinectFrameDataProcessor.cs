using System;
using System.Threading.Tasks;
using System.Windows;
using CommonClassesLib.Model;
using Microsoft.Kinect;

namespace KinectLib.Model
{
    public class FastKinectFrameDataProcessor : IKinectFrameDataProcessor
    {
        public KinectFrameProperties ProcessDepthImage(DepthFrameArrivedEventArgs e, KinectDepthSensorProperties properties)
        {
            using (var depthFrame = e.FrameReference.AcquireFrame())
            {
                if (depthFrame != null)
                {
                    var posThreshold = depthFrame.FrameDescription.Width / (properties.ThumbNailScale * properties.PositionThreshold);
                    var depthPixels = new ushort[depthFrame.FrameDescription.LengthInPixels];
                    var colorPixels = new byte[depthFrame.FrameDescription.LengthInPixels * depthFrame.FrameDescription.BytesPerPixel];

                    //TODO: instantiate new vector field from image with size of depthPixels * int? Why is colorPixels not 4 times depthPixels?
                    // Create Vector Field with the size of the depth Image
                    //var diffVectorField = new byte[depthFrame.PixelDataLength];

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

                    var minDepthValueInImg = new KinectImagePixelDepthPosition(depthFrame.FrameDescription.Width / properties.ThumbNailScale, depthFrame.FrameDescription.Height / properties.ThumbNailScale) { Position = new Point(100, 100), DepthValue = 255 };
                    var maxDepthValueInImg = new KinectImagePixelDepthPosition(depthFrame.FrameDescription.Width / properties.ThumbNailScale, depthFrame.FrameDescription.Height / properties.ThumbNailScale) { Position = new Point(100, 100), DepthValue = 0 };

                    var rangeScaled = maxDepthScaled - minDepthScaled;

                    var d = rangeScaled / 256.0f;

                    // Convert the depth to RGB 
                    Parallel.For(0, depthPixels.Length, i =>
                    {
                        var px = depthPixels[i];
                        var colorPixelIndex = i*4;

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

                        var dValueF = (depth - minDepthScaled)/d;
                        if (d < 0.0001)
                            dValueF = 255;
                        int dValue = Convert.ToInt16(dValueF);

                        //byte intensity = (byte)(depth >= minDepth && depth <= maxDepth ? depth : 0);

                        var intensity = (byte) ((depth < minDepthScaled) ? 0 : dValue);
                        intensity = (byte) ((depth > maxDepthScaled) ? 255 : intensity);

                        // Write out blue byte
                        colorPixels[colorPixelIndex++] = intensity;

                        // Write out green byte
                        colorPixels[colorPixelIndex++] = intensity;

                        // Write out red byte                        
                        colorPixels[colorPixelIndex++] = intensity;

                        // Write alpha                      
                        colorPixels[colorPixelIndex++] = 255;

                        //TODO: update vectorfield for depth image
                        // Get x-1 and x+1; Get y-1 and y+1 and create DeltaVector 'x-(x1+x+x2)/3' at this point - maybe only for every fourth ? Size of Vector field?
                        //if (properties.CreateDiffVectorField)
                        //{
                           
                        //}

                    });

                    var result = new KinectFrameProperties(depthPixels, colorPixels, null, minDepthValueInImg, maxDepthValueInImg, null, depthFrame.RelativeTime.Milliseconds);

                    return result;
                }
            }

            return null;
        }

        public KinectFrameProperties ProcessColorImage(ColorFrameArrivedEventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
