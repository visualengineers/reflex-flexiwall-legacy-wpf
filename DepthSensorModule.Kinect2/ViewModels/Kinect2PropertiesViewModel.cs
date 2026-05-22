using DepthSensorModule.Interface.EventArgs;
using DepthSensorModule.Interface.Events;
using DepthSensorModule.Kinect2.Models;
using Microsoft.Kinect;
using Microsoft.Practices.Prism.Mvvm;
using Microsoft.Practices.Prism.PubSubEvents;
using System;

namespace DepthSensorModule.Kinect2.ViewModels
{
    /// <summary>
    /// View model to support the Kinect2PropertiesView.
    /// </summary>
    public class Kinect2PropertiesViewModel : BindableBase
    {
        #region Fields

        private readonly IEventAggregator _eventAggregator;

        private ushort[] _depthPixels;

        private int _frameWidth;

        private int _frameHeight;

        private ushort _minDepth;

        private ushort _maxDepth;

        private long _frameNumber;

        #endregion

        public Kinect2PropertiesViewModel(IKinect2Sensor kinect2Sensor, IEventAggregator eventAggregator)
        {
            if (kinect2Sensor == null) throw new ArgumentNullException("kinect2Sensor");
            if (eventAggregator == null) throw new ArgumentNullException("eventAggregator");

            _eventAggregator = eventAggregator;

            kinect2Sensor.DepthFrameUpdated += DepthSensorFrameUpdated;

            Sensor = kinect2Sensor;
        }

        #region Properties

        /// <summary>
        /// Gets the kinect v2 sensor.
        /// </summary>
        public IKinect2Sensor Sensor { get; private set; }

        /// <summary>
        /// Gets the width of an image frame, in pixels.
        /// </summary>
        public int FrameWidth
        {
            get { return _frameWidth; }
            private set { SetProperty(ref _frameWidth, value); }
        }

        /// <summary>
        /// Gets the height of an image frame, in pixels.
        /// </summary>
        public int FrameHeight
        {
            get { return _frameHeight; }
            private set { SetProperty(ref _frameHeight, value); }
        }

        /// <summary>
        /// Gets the minimal reliable depth of the depth frame, in millimeters.
        /// </summary>
        public ushort MinDepth
        {
            get { return _minDepth; }
            private set { SetProperty(ref _minDepth, value); }
        }

        /// <summary>
        /// Gets the maximum reliable depth of the depth frame, in millimeters.
        /// </summary>
        public ushort MaxDepth
        {
            get { return _maxDepth; }
            private set { SetProperty(ref _maxDepth, value); }
        }

        /// <summary>
        /// Gets the frame number.
        /// </summary>
        public long FrameNumber
        {
            get { return _frameNumber; }
            private set { SetProperty(ref _frameNumber, value); }
        }

        #endregion

        /// <summary>
        /// Called whenever the depth frame has been updated.
        /// Create a kinect independent DepthFrameUpdatedEventArgs and publish it.
        /// </summary>
        /// <param name="sender">Kinect v2 sensor.</param>
        /// <param name="e">Depth frame reference.</param>
        private void DepthSensorFrameUpdated(object sender, DepthFrameArrivedEventArgs e)
        {
            using (var depthFrame = e.FrameReference.AcquireFrame())
            {
                if (depthFrame != null)
                {
                    if (_depthPixels == null || _depthPixels.Length != depthFrame.FrameDescription.LengthInPixels)
                        _depthPixels = new ushort[depthFrame.FrameDescription.LengthInPixels];

                    depthFrame.CopyFrameDataToArray(_depthPixels);

                    FrameWidth = depthFrame.FrameDescription.Width;
                    FrameHeight = depthFrame.FrameDescription.Height;
                    MinDepth  = depthFrame.DepthMinReliableDistance;
                    MaxDepth = depthFrame.DepthMaxReliableDistance;
                    FrameNumber = depthFrame.RelativeTime.Milliseconds;

                    var depthFrameEventArgs = new DepthFrameUpdatedEventArgs(_depthPixels, FrameWidth, FrameHeight, depthFrame.FrameDescription.BytesPerPixel,
                        depthFrame.FrameDescription.LengthInPixels, MinDepth, MaxDepth, FrameNumber);

                    _eventAggregator.GetEvent<DepthFrameUpdatedEvent>().Publish(depthFrameEventArgs);
                }
            }
        }
    }
}