using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CommonClassesLib;
using CommonClassesLib.Model;
using CommonClassesLib.Util;
using KinectLib.Event;
using Microsoft.Kinect;

namespace KinectLib.Model
{
    public class MSKinectSensor : IKinectSensor
    {
        #region Fields

        /// <summary>
        /// Active Kinect sensor
        /// </summary>
        private KinectSensor _sensor;

        private DepthFrameReader _depthReader;

        private readonly int _thumbScaleFactor = 10;

        private bool _nearModeActive;
        private int _targetElevationAngle;
        private int _elevationAngle;
        private bool _isElevationTaskOutstanding;
        private FrameProcessorType _frameProcessorType;
        private KinectDepthSensorProperties _depthSensorProperties;
        private IKinectFrameDataProcessor _frameDataProcessor;

        private bool _isProcessing = false;

        private KinectFrameEventArgs _frameUpdatedEventArgs;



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
        private byte[] _depthPixels;

        private byte[] _texturePixels;

        ///// <summary>
        ///// Intermediate storage for the depth data converted to color
        ///// </summary> 
        private byte[] _colorPixels;

        private KinectFrameProperties _currentDepthFrameProperties;

        #endregion

        #region Properties

        public Vector2D DepthImgSize { get; private set; }

        public bool ShowDepthImage { get; set; }

        public SensorState SensorState
        {
            get { return _sensor != null && _sensor.IsAvailable ? SensorState.Initialized : SensorState.NotFound; }
        }

        public int ElevationAngle
        {
            get { return 0; }

            set { }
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

        public void Initialize(FrameProcessorType processorType = FrameProcessorType.Standard)
        {
            ShowDepthImage = false;

            _sensor = KinectSensor.GetDefault();

            if (null != _sensor)
            {
                var vectorFieldSkip = 4;
                var vectorFieldWidth = _sensor.DepthFrameSource.FrameDescription.Width / vectorFieldSkip;
                var vectorFieldHeight = _sensor.DepthFrameSource.FrameDescription.Height / vectorFieldSkip;

                _frameUpdatedEventArgs = new KinectFrameEventArgs();

                _depthSensorProperties = new KinectDepthSensorProperties
                {
                    MaxDepth = 1.0f,
                    MinDepth = 0.0f,
                    ScaleValues = true,
                    ThumbNailScale = _thumbScaleFactor,
                    VectorField = new KinectDerivedVectorField(vectorFieldWidth, vectorFieldHeight, vectorFieldSkip, VectorFieldMaskSize.ThreeTimesThree)
                };

                // Turn on the depth stream to receive depth frames
                //TODO: switch resolution depending on KinectForWindows of XBox-Kinect

                DepthImgSize = new Vector2D(_sensor.InfraredFrameSource.FrameDescription.Width, _sensor.InfraredFrameSource.FrameDescription.Height);

                _texturePixels = new byte[256 * sizeof(int)];

                // This is the bitmap we'll display on-screen
                _colorBitmap = new WriteableBitmap(_sensor.DepthFrameSource.FrameDescription.Width, _sensor.DepthFrameSource.FrameDescription.Height, 96.0, 96.0, PixelFormats.Bgr32, null);

                // This is the bitmap we'll display on-screen
                _colorThumb = new WriteableBitmap(VectorField.SizeX, VectorField.SizeY, 96.0, 96.0, PixelFormats.Bgr32, null);

                _depthReader = _sensor.DepthFrameSource.OpenReader();

                // Add an event handler to be called whenever there is new depth frame data
                _depthReader.FrameArrived += SensorDepthFrameReady;

                _frameProcessorType = processorType;

                switch (processorType)
                {
                    case FrameProcessorType.Fast:
                        _frameDataProcessor = new FastKinectFrameDataProcessor();
                        break;
                    case FrameProcessorType.Specific:
                        _frameDataProcessor = new DelFlexKinectFrameDataProcessor(vectorFieldWidth, vectorFieldHeight);

                        break;
                    case FrameProcessorType.Standard:
                    default:
                        _frameDataProcessor = new StandardKinectFrameDataProcessor();
                        break;
                }


                // Start the sensor
                try
                {
                    _sensor.Open();
                }
                catch (IOException)
                {
                    _depthReader.FrameArrived -= SensorDepthFrameReady;
                    _sensor = null;
                }
            }

            if (_sensor == null || _depthReader == null || !_sensor.IsOpen)
            {
                Log.LogException(this, new StackTrace().GetFrame(1).GetMethod().Name, new NullReferenceException(), LoggingLevel.Error, "Error when initializing Kinect. _sensor is null / _depthReader is null / _senser has not started.");
            }
        }

        public void Stop()
        {
            _depthReader.FrameArrived -= SensorDepthFrameReady;
            _sensor.Close();
            _sensor = null;
        }

        public async void SensorDepthFrameReady(object sender, DepthFrameArrivedEventArgs e)
        {
            if (_isProcessing)
                return;

            _isProcessing = true;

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
            {
                _isProcessing = false;
                return;
            }


            // TODO: not really elegant solution: Switch update of depth image based on ProcessorType --> better solution: based on Visualisation technique or something equivalent
            //if (_frameProcessorType != FrameProcessorType.Specific)
            //{
           
                // _colorBitmap.Lock();

                // Write the pixel data into our bitmap
                _colorBitmap.WritePixels(
                    new Int32Rect(0, 0, _colorBitmap.PixelWidth, _colorBitmap.PixelHeight),
                    _currentDepthFrameProperties.MappedColorPixels,
                    _colorBitmap.PixelWidth * sizeof(int),
                    0);

                // _colorBitmap.Unlock();

                // TODO: thumb size not correct --> buffer overflow
                if (_frameProcessorType == FrameProcessorType.Specific && ShowDepthImage)
                {

                    if (_currentDepthFrameProperties.CreatedThumb)
                    {
                        _colorThumb.WritePixels(
                            new Int32Rect(0, 0, _colorThumb.PixelWidth, _colorThumb.PixelHeight),
                            _currentDepthFrameProperties.ThumbMappedColorPixels,
                            _colorThumb.PixelWidth * sizeof(int),
                            0);
                    }
                }
            
            // }

            OnDepthFrameProcessed();

            _isProcessing = false;
        }

        public bool ToggleNearMode()
        {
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
            _frameUpdatedEventArgs.FrameBytes = _currentDepthFrameProperties.MappedColorPixels;
            _frameUpdatedEventArgs.FrameData = _colorBitmap;
            _frameUpdatedEventArgs.numberBytes =
                (int)
                    (_depthReader.DepthFrameSource.FrameDescription.LengthInPixels *
                     _depthReader.DepthFrameSource.FrameDescription.BytesPerPixel); // sizeof(int),
            _frameUpdatedEventArgs.FrameProperties = _currentDepthFrameProperties;
            _frameUpdatedEventArgs.Thumb = _colorThumb;


            if (DepthFrameProcessed != null)
                DepthFrameProcessed(this, _frameUpdatedEventArgs);

            DataProvider.Instance.EventAggregatorInstance.GetEvent<KinectImageUpdatedEvent>().Publish(_frameUpdatedEventArgs);

        }

        #endregion
    }
}
