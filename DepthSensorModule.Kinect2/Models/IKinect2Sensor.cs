using DepthSensorModule.Interface.Models;
using Microsoft.Kinect;
using System;

namespace DepthSensorModule.Kinect2.Models
{
    /// <summary>
    /// Interface for a Kinect v2 depth sensor.
    /// </summary>
    public interface IKinect2Sensor : IDepthSensor
    {
        /// <summary>
        /// Event that fires whenever the depth frame is updated.
        /// </summary>
        event EventHandler<DepthFrameArrivedEventArgs> DepthFrameUpdated;
    }
}
