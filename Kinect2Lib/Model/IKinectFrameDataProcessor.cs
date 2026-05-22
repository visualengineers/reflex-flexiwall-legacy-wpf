using CommonClassesLib.Model;
using Microsoft.Kinect;

namespace KinectLib.Model
{
    public interface IKinectFrameDataProcessor
    {
        KinectFrameProperties ProcessDepthImage(DepthFrameArrivedEventArgs e, KinectDepthSensorProperties properties);

        KinectFrameProperties ProcessColorImage(ColorFrameArrivedEventArgs e);

    }
}
