using DepthSensorModule.Interface.Models;
using Microsoft.Kinect;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace DepthSensorModule.OriginalKinect.Models
{
    /// <summary>
    /// Concrete Kinect v1 depth sensor.
    /// </summary>
    public class OriginalKinectSensor : IOriginalKinectSensor
    {
        #region Fields

        /// <summary>
        /// Active Kinect v1 sensor.
        /// </summary>
        private KinectSensor _sensor;

        /// <summary>
        /// Current sensor state.
        /// </summary>
        private SensorState _sensorState;

        private bool _nearModeActive;

        private int _targetElevationAngle;

        private int _elevationAngle;

        private bool _isElevationTaskOutstanding;

        #endregion

        #region Properties

        public SensorState SensorState
        {
            get => _sensorState;
            private set
            {
                if (value == _sensorState) 
                    return;
                _sensorState = value;

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("SensorState"));
            }
        }

        public int FrameWidth { get; private set; }

        public int FrameHeight { get; private set; }

        public int ElevationAngle
        {
            get => _elevationAngle;

            set
            {
                if (_elevationAngle == value || value < -27 || value > 27)
                    return;
                _elevationAngle = value;
                EnsureElevationAngle();
            }
        }

        public event EventHandler<DepthImageFrameReadyEventArgs> DepthFrameUpdated;

        #endregion

        public void Initialize()
        { 
            foreach (var sensor in KinectSensor.KinectSensors)
            {
                if (sensor.Status != KinectStatus.Connected) 
                    continue;
                _sensor = sensor;
                break;
            }

            if (null != _sensor)
            {
                _sensor.DepthStream.Enable(DepthImageFormat.Resolution640x480Fps30);

                FrameWidth = _sensor.DepthStream.FrameWidth;
                FrameHeight = _sensor.DepthStream.FrameHeight;
               
                // Add an event handler to be called whenever there is new depth frame data.
                _sensor.DepthFrameReady += SensorDepthFrameReady;

                SensorState = SensorState.Initialized;

                // Start the sensor.
                try
                {
                    _sensor.Start();

                    SensorState = SensorState.Running;
                }
                catch (IOException)
                {
                    _sensor.DepthFrameReady -= SensorDepthFrameReady;
                    _sensor = null;

                    SensorState = SensorState.Uninitialized;
                }
            }

            if (_sensor != null)
            {
                _elevationAngle = _sensor.ElevationAngle;
            }
            else
            {
                //Log.LogException(this, new StackTrace().GetFrame(1).GetMethod().Name, new NullReferenceException(), LoggingLevel.Error, "Cannot change elevation of Kinect Sensor. _sensor is null.");
            }
        }

        /// <summary>
        /// Stop depth sensor data streaming (sensor will be null
        /// after stopping).
        /// </summary>
        public void Stop()
        {
            if (SensorState == SensorState.Uninitialized)
                return;

            _sensor.DepthFrameReady -= SensorDepthFrameReady;
            _sensor.Stop();
            _sensor = null;

            SensorState = SensorState.Uninitialized;
        }

        /// <summary>
        /// Toggle between default mode and near mode
        /// </summary>
        /// <returns>Is true, when near mode is on.</returns>
        public bool ToggleNearMode()
        {
            if (_sensor == null)
                return _nearModeActive;

            _nearModeActive = !_nearModeActive;

            try
            {
                _sensor.DepthStream.Range = _nearModeActive ? DepthRange.Near : DepthRange.Default;
            }
            catch (InvalidOperationException exc)
            {
                Console.WriteLine($"{exc.GetType().Name}: {exc.Message} - Cannot activate/deactivate near mode of Kinect Sensor. ");
            }

            _nearModeActive = _sensor.DepthStream.Range == DepthRange.Near;

            return _nearModeActive;
        }

        /// <summary>
        /// Called whenever a new depth frame is ready. Pass through the DepthImageFrameReadyEventArgs.
        /// </summary>
        /// <param name="sender">Kinect v1 sensor.</param>
        /// <param name="e">Depth frame reference.</param>
        private void SensorDepthFrameReady(object sender, DepthImageFrameReadyEventArgs e)
        {
            if (DepthFrameUpdated != null)
                DepthFrameUpdated(this, e);
        }


        private void EnsureElevationAngle()
        {
            // We cannot set the angle on a sensor if it is not running.
            // We will therefore call EnsureElevationAngle when the requested angle has changed or if the
            // sensor transitions to the Running state.
            if ((null == _sensor) || (KinectStatus.Connected != _sensor.Status) || !_sensor.IsRunning)
            {
                return;
            }

            _targetElevationAngle = ElevationAngle;

            // If there already a background task, it will notice the new targetElevationAngle
            if (!_isElevationTaskOutstanding)
            {
                // Otherwise, we need to start a new task
                StartElevationTask();
            }
        }

        private void StartElevationTask()
        {
            var lastSetElevationAngle = int.MinValue;

            if (null != _sensor)
            {
                _isElevationTaskOutstanding = true;

                Task.Factory.StartNew(
                    () =>
                    {
                        var angleToSet = _targetElevationAngle;

                        // Keep going until we "match", assuming that the sensor is running
                        while ((lastSetElevationAngle != angleToSet) && _sensor.IsRunning)
                        {
                            // We must wait at least 1 second, and call no more frequently than 15 times every 20 seconds
                            // So, we wait at least 1350ms afterwards before we set backgroundUpdateInProgress to false.
                            _sensor.ElevationAngle = angleToSet;
                            lastSetElevationAngle = angleToSet;
                            Thread.Sleep(1350);

                            angleToSet = _targetElevationAngle;
                        }
                    }).ContinueWith(
                            results =>
                            {
                                // This can happen if the Kinect transitions from Running to not running
                                // after the check above but before setting the ElevationAngle.
                                if (results.IsFaulted)
                                {
                                    var exception = results.Exception;
                                    ElevationAngle = _sensor.ElevationAngle;

                                    Debug.WriteLine(
                                        "Set Elevation Task failed with exception " +
                                        exception);

                                    //Log.LogException(this, new StackTrace().GetFrame(1).GetMethod().Name, exception, LoggingLevel.Exception, "Set Elevation Task failed. ");
                                }

                                // We caught up and handled all outstanding angle requests.
                                // However, more may come in after we've stopped checking, so
                                // we post this work item back to the main thread to determine
                                // whether we need to start the task up again.
                                Application.Current.Dispatcher.BeginInvoke((Action)(() =>
                                {
                                    if (_targetElevationAngle !=
                                        lastSetElevationAngle)
                                    {
                                        StartElevationTask();
                                    }
                                    else
                                    {
                                        // If there's nothing to do, we can set this to false.
                                        _isElevationTaskOutstanding = false;
                                    }
                                }));
                            });
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
