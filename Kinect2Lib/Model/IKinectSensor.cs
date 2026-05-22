using System;
using CommonClassesLib;
using CommonClassesLib.Model;
using CommonClassesLib.Util;
using KinectLib.Event;
using Microsoft.Kinect;

namespace KinectLib.Model
{
    //TODO: outsourcing: move interfaces & implementations of Sensor, KinectFrameProcessing & Co. into separate assembly

    public interface IKinectSensor
    {
        bool ShowDepthImage { get; set; }
        Vector2D DepthImgSize { get; }
        SensorState SensorState { get; }
        bool ScaleValues { get; set; }
        int ElevationAngle { get; set; }
        bool ToggleNearMode();
        KinectDepthSensorProperties TrackingProperties { get; } 
        void SetTrackingRange(float min, float max);
        void Initialize(FrameProcessorType processorType = FrameProcessorType.Standard);
        void Stop();
        void SensorDepthFrameReady(object sender, DepthFrameArrivedEventArgs e);

        event EventHandler<KinectFrameEventArgs> DepthFrameProcessed;
    }
}
