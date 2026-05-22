using DepthSensorModule.Interface.Models;
using Microsoft.Kinect;
using System;

namespace DepthSensorModule.OriginalKinect.Models
{
    /// <summary>
    /// Interface for a Kinect v1 depth sensor.
    /// </summary>
    public interface IOriginalKinectSensor : IDepthSensor
    {
        /// <summary>
        /// Event that fires whenever the depth frame is updated.
        /// </summary>
        event EventHandler<DepthImageFrameReadyEventArgs> DepthFrameUpdated;
    }
}
