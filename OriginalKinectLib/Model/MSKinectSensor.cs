using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CommonClassesLib;
using CommonClassesLib.Model;
using CommonClassesLib.Util;
using KinectLib.Event;
using Microsoft.Kinect;
using DataProvider = CommonClassesLib.Util.DataProvider;

namespace KinectLib.Model
{
    public class MSKinectSensor : IKinectSensor
    {
        #region Fields

        /// <summary>
        /// Active Kinect sensor
        /// </summary>
        private KinectSensor _sensor;

        private readonly int _thumbScaleFactor = 10;

        private bool _nearModeActive;
        private int _targetElevationAngle;
        private int _elevationAngle;
        private bool _isElevationTaskOutstanding;
        private KinectDepthSensorProperties _depthSensorProperties;
        private IKinectFrameDataProcessor _frameDataProcessor;


        /// <summary>
        /// Bitmap that will hold color information
        /// </summary>
        private WriteableBitmap _colorBitmap;

        /// <summary>
        /// Bitmap that will hold thumbnail of color information
        /// </summary>
        private WriteableBitmap _colorThumb;

        ///// <summary>
        ///// Intermediate storage for the depth data received from the camera
        ///// </summary>
        private DepthImagePixel[] _depthPixels;

        private byte[] _texturePixels;

        ///// <summary>
        ///// Intermediate storage for the depth data converted to color
        ///// </summary> 
        private byte[] _colorPixels;

        private KinectFrameProperties _currentDepthFrameProperties;
        private bool _isProcessing;

        #endregion

        #region Properties

        public bool ShowDepthImage { get; set; }

        public Vector2D DepthImgSize { get; private set; }

        public SensorState SensorState
        {
            get { return _sensor != null ? SensorState.Initialized : SensorState.NotFound; }
        }

        public int ElevationAngle
        {
            get { return _elevationAngle; }

            set
            {
                if (_elevationAngle == value || value < -27 || value > 27)
                    return;
                _elevationAngle = value;
                EnsureElevationAngle();
            }
        }

        public bool ScaleValues
        {
            get { return _depthSensorProperties.ScaleValues; }
            set { _depthSensorProperties.ScaleValues = value; }
        }

        public IKinectFrameDataProcessor FrameProcessor
        {
            get { return _frameDataProcessor; }
            set { _frameDataProcessor = value; }
        }

        public KinectDepthSensorProperties TrackingProperties { get { return _depthSensorProperties; } }

        public KinectDerivedVectorField VectorField
        {
            get { return _depthSensorProperties.VectorField; }
        }

        #endregion

        #region IKinectSensor Implementation

        public void Initialize()
        {
            _depthSensorProperties = new KinectDepthSensorProperties
            {
                MaxDepth = 1.0f,
                MinDepth = 0.0f,
                ScaleValues = true,
                ThumbNailScale = _thumbScaleFactor,
                VectorField = new KinectDerivedVectorField(64, 48, 10, VectorFieldMaskSize.ThreeTimesThree)
            };

            foreach (var sensor in KinectSensor.KinectSensors)
            {
                if (sensor.Status == KinectStatus.Connected)
                {
                    _sensor = sensor;
                    break;
                }
            }

            if (null != _sensor)
            {
                // Turn on the depth stream to receive depth frames
                //TODO: switch resolution depending on KinectForWindows of XBox-Kinect
                _sensor.DepthStream.Enable(DepthImageFormat.Resolution640x480Fps30);

                DepthImgSize = new Vector2D(_sensor.DepthStream.FrameWidth, _sensor.DepthStream.FrameHeight);

                _texturePixels = new byte[256 * sizeof(int)];
               
                // This is the bitmap we'll display on-screen
                _colorBitmap = new WriteableBitmap(_sensor.DepthStream.FrameWidth, _sensor.DepthStream.FrameHeight, 96.0, 96.0, PixelFormats.Bgr32, null);

                // This is the bitmap we'll display on-screen
                _colorThumb = new WriteableBitmap(_sensor.DepthStream.FrameWidth / _thumbScaleFactor, _sensor.DepthStream.FrameHeight / _thumbScaleFactor, 96.0, 96.0, PixelFormats.Bgr32, null);

                // Add an event handler to be called whenever there is new depth frame data
                _sensor.DepthFrameReady += SensorDepthFrameReady;

                //_frameDataProcessor = new FastKinectFrameDataProcessor();
                // TODO: implement switching between frame processors

                //_frameDataProcessor = new StandardKinectFrameDataProcessor();
                _frameDataProcessor = new DelFlexKinectFrameDataProcessor();

                // Start the sensor
                try
                {
                    _sensor.Start();
                }
                catch (IOException)
                {
                    _sensor.DepthFrameReady -= SensorDepthFrameReady;
                    _sensor = null;
                }
            }

            if (_sensor != null)
            {
                _elevationAngle = _sensor.ElevationAngle;
            }
            else
            {
                Log.LogException(this, new StackTrace().GetFrame(1).GetMethod().Name, new NullReferenceException(), LoggingLevel.Error, "Cannot change elevation of Kinect Sensor. _sensor is null.");
            }
        }

        public void Stop()
        {
            _sensor.DepthFrameReady -= SensorDepthFrameReady;
            _sensor.Stop();
            _sensor = null;
        }

        public async void SensorDepthFrameReady(object sender, DepthImageFrameReadyEventArgs e)
        {
            if (_isProcessing)
                return;

            try
            {
                _currentDepthFrameProperties =
                    await Task.Run(() => _frameDataProcessor.ProcessDepthImage(e, _depthSensorProperties));
            }
            catch (Exception exc)
            {
                _isProcessing = false;
                return;
            }
            
            if (_currentDepthFrameProperties == null)
                return;

            if (_currentDepthFrameProperties == null)
            {
                _isProcessing = false;
                return;
            }

            if (ShowDepthImage)
            {

                // Write the pixel data into our bitmap
                _colorBitmap.WritePixels(
                    new Int32Rect(0, 0, _colorBitmap.PixelWidth, _colorBitmap.PixelHeight),
                    _currentDepthFrameProperties.MappedColorPixels,
                    _colorBitmap.PixelWidth*sizeof (int),
                    0);

                if (_currentDepthFrameProperties.CreatedThumb)
                {
                    _colorThumb.WritePixels(
                        new Int32Rect(0, 0, _colorThumb.PixelWidth, _colorThumb.PixelHeight),
                        _currentDepthFrameProperties.ThumbMappedColorPixels,
                        _colorThumb.PixelWidth*sizeof (int),
                        0);
                }
            }

            OnDepthFrameProcessed();

            _isProcessing = false;
        }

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
                Log.LogException(this, new StackTrace().GetFrame(1).GetMethod().Name, exc, LoggingLevel.Warning, "Cannot activate/deactivate near mode of Kinect Sensor. ");
            }

            _nearModeActive = _sensor.DepthStream.Range == DepthRange.Near;

            return _nearModeActive;
        }

        public void SetTrackingRange(float min, float max)
        {
            _depthSensorProperties.MinDepth = min;
            _depthSensorProperties.MaxDepth = max;
            UpdateDepthLookupTable();
        }

        public event EventHandler<KinectFrameEventArgs> DepthFrameProcessed;

        public delegate void DepthFrameProcessedHandler(object sender, KinectFrameEventArgs args);


        #endregion

        #region Auxiliary Methods

        private void UpdateDepthLookupTable()
        {
            var lookupTbl = new int[7];
            var layerWidth = (int)(255 * (_depthSensorProperties.MaxDepth - _depthSensorProperties.MinDepth)) / 7;
            for (var i = 0; i < lookupTbl.Length; i++)
            {
                lookupTbl[i] = (int)(255 * _depthSensorProperties.MinDepth) + (layerWidth * i);
            }
        }

        private void OnDepthFrameProcessed()
        {
            var result = new KinectFrameEventArgs
            {
                FrameBytes = _currentDepthFrameProperties.MappedColorPixels,
                FrameData = _colorBitmap,
                numberBytes = _sensor.DepthStream.FramePixelDataLength*sizeof (int),
                FrameProperties = _currentDepthFrameProperties,
                Thumb = _colorThumb
            };

            if (DepthFrameProcessed != null)
                DepthFrameProcessed(this, result);

            DataProvider.Instance.EventAggregatorInstance.GetEvent<KinectImageUpdatedEvent>().Publish(result);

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

                                    Log.LogException(this, new StackTrace().GetFrame(1).GetMethod().Name, exception, LoggingLevel.Exception, "Set Elevation Task failed. ");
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

        #endregion
    }
}
