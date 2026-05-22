using DepthSensorModule.Interface.Models;
using Microsoft.Kinect;
using System;
using System.IO;
using Microsoft.Practices.Prism.Mvvm;

namespace DepthSensorModule.Kinect2.Models
{
    /// <summary>
    /// Concrete Kinect v2 depth sensor.
    /// </summary>
    public class Kinect2Sensor : BindableBase, IKinect2Sensor
    {
        #region Fields

        /// <summary>
        /// Active Kinect v2 sensor.
        /// </summary>
        private KinectSensor _sensor;

        /// <summary>
        /// Current sensor state.
        /// </summary>
        private SensorState _sensorState;

        /// <summary>
        /// Depth frame reader of the active Kinect sensor.
        /// </summary>
        private DepthFrameReader _depthReader;

        #endregion

        #region Properties

        public SensorState SensorState
        {
            get { return _sensorState;}

            private set { SetProperty(ref _sensorState, value); }
        }

        public int FrameWidth { get; private set; }

        public int FrameHeight { get; private set; }

        public event EventHandler<DepthFrameArrivedEventArgs> DepthFrameUpdated;

        #endregion

        public void Initialize()
        {
            var defaultSensor = KinectSensor.GetDefault();

            // Default sensor is never null, even when the kinect is not connected. So check for availability.
            if (defaultSensor != null && defaultSensor.IsAvailable)
            {
                _sensor = defaultSensor;

                var depthFrameDescription = _sensor.DepthFrameSource.FrameDescription;

                FrameWidth = depthFrameDescription.Width;
                FrameHeight = depthFrameDescription.Height;

                _depthReader = _sensor.DepthFrameSource.OpenReader();

                // Add an event handler to be called whenever there is new depth frame data.
                _depthReader.FrameArrived += SensorDepthFrameReady;

                SensorState = SensorState.Initialized;

                // Open the sensor.
                try
                {
                    _sensor.Open();

                    SensorState = SensorState.Running;
                }
                catch (IOException)
                {
                    _depthReader.FrameArrived -= SensorDepthFrameReady;
                    _sensor = null;

                    SensorState = SensorState.Uninitialized;
                }
            }

            if (_sensor == null || _depthReader == null || !_sensor.IsOpen)
            {
                // TODO
                //Log.LogException(this, new StackTrace().GetFrame(1).GetMethod().Name, new NullReferenceException(), LoggingLevel.Error, "Error when initializing Kinect. _sensor is null / _depthReader is null / _senser has not started.");
            }
        }

        /// <summary>
        /// Stop depth sensor data streaming (sensor will be null
        /// after stopping).
        /// </summary>
        public void Stop()
        {
            if (_depthReader != null)
                _depthReader.FrameArrived -= SensorDepthFrameReady;

            _sensor?.Close();
            _sensor = null;

            SensorState = SensorState.Uninitialized;
        }

        /// <summary>
        /// Called whenever a new depth frame is ready. Pass through the DepthFrameArrivedEventArgs.
        /// </summary>
        /// <param name="sender">Kinect v2 sensor.</param>
        /// <param name="e">Depth frame reference.</param>
        private void SensorDepthFrameReady(object sender, DepthFrameArrivedEventArgs e)
        {
            DepthFrameUpdated?.Invoke(this, e);
        }
    }
}
