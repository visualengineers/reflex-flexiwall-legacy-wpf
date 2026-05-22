using CommonClassesLib.Model;
using Microsoft.Kinect;

namespace KinectLib.Model
{
    public interface IKinectFrameDataProcessor
    {
        KinectFrameProperties ProcessDepthImage(DepthImageFrameReadyEventArgs e, KinectDepthSensorProperties properties);

        KinectFrameProperties ProcessColorImage(ColorImageFrameReadyEventArgs e);

    }
}
