using DepthSensorModule.Interface.EventArgs;
using DepthSensorModule.Interface.Events;
using DepthSensorModule.OriginalKinect.Models;
using Microsoft.Kinect;
using Microsoft.Practices.Prism.Mvvm;
using Microsoft.Practices.Prism.PubSubEvents;
using System;

namespace DepthSensorModule.OriginalKinect.ViewModels
{
    /// <summary>
    /// View model to support the OriginalKinectPropertiesView.
    /// </summary>
    public class OriginalKinectPropertiesViewModel : BindableBase
    {
        #region Fields

        private readonly IEventAggregator _eventAggregator;

        private short[] _depthPixels;

        private int _frameWidth;

        private int _frameHeight;

        private ushort _minDepth;

        private ushort _maxDepth;

        private long _frameNumber;

        #endregion

        public OriginalKinectPropertiesViewModel(IOriginalKinectSensor originalKinectSensor, IEventAggregator eventAggregator)
        {
            if (originalKinectSensor == null)   
                throw new ArgumentNullException(nameof(originalKinectSensor));

            _eventAggregator = eventAggregator ?? throw new ArgumentNullException(nameof(eventAggregator));

            originalKinectSensor.DepthFrameUpdated += DepthSensorFrameUpdated;
        }
        
        #region Properties

        /// <summary>
        /// Gets the width of an image frame, in pixels.
        /// </summary>
        public int FrameWidth
        {
            get => _frameWidth;
            private set => SetProperty(ref _frameWidth, value);
        }

        /// <summary>
        /// Gets the height of an image frame, in pixels.
        /// </summary>
        public int FrameHeight
        {
            get => _frameHeight;
            private set => SetProperty(ref _frameHeight, value);
        }

        /// <summary>
        /// Gets the minimal reliable depth of the depth frame, in millimeters.
        /// </summary>
        public ushort MinDepth
        {
            get => _minDepth;
            private set => SetProperty(ref _minDepth, value);
        }

        /// <summary>
        /// Gets the maximum reliable depth of the depth frame, in millimeters.
        /// </summary>
        public ushort MaxDepth
        {
            get => _maxDepth;
            private set => SetProperty(ref _maxDepth, value);
        }

        /// <summary>
        /// Gets the frame number.
        /// </summary>
        public long FrameNumber
        {
            get => _frameNumber;
            private set => SetProperty(ref _frameNumber, value);
        }

        #endregion

        /// <summary>
        /// Called whenever the depth frame has been updated.
        /// Create a kinect independent DepthImageFrameReadyEventArgs and publish it.
        /// </summary>
        /// <param name="sender">Kinect v1 sensor.</param>
        /// <param name="e">Depth frame reference.</param>
        private void DepthSensorFrameUpdated(object sender, DepthImageFrameReadyEventArgs e)
        {
            using (var depthFrame = e.OpenDepthImageFrame())
            {
                if (depthFrame != null)
                {
                    if (_depthPixels == null || _depthPixels.Length != depthFrame.PixelDataLength)
                        _depthPixels = new short[depthFrame.PixelDataLength];
                    
                    depthFrame.CopyPixelDataTo(_depthPixels);
                    var tmpDepthFrame = Array.ConvertAll(_depthPixels, element => (ushort)element);
                    
                    FrameWidth = depthFrame.Width;
                    FrameHeight = depthFrame.Height;
                    MinDepth  = (ushort)depthFrame.MinDepth;
                    MaxDepth = (ushort)depthFrame.MaxDepth;
                    FrameNumber = depthFrame.FrameNumber;

                    var depthFrameEventArgs = new DepthFrameUpdatedEventArgs(tmpDepthFrame, FrameWidth, FrameHeight, (uint)depthFrame.BytesPerPixel,
                        (uint)depthFrame.PixelDataLength, MinDepth, MaxDepth, FrameNumber);

                    _eventAggregator.GetEvent<DepthFrameUpdatedEvent>().Publish(depthFrameEventArgs);
                }
            }
        }
    }
}