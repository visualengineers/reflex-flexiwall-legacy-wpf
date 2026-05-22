using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CommonClassesLib;
using CommonClassesLib.Util;
using FlexiWallWPF.Commands;
using FlexiWallWPF.Properties;
using KinectLib.Event;
using KinectLib.Model;
using UtilityLibrary.Reflection;
using UtilityLibrary.ViewModel;

namespace FlexiWallWPF.ViewModel
{
    public class MSKinectSensorViewModel : BaseViewModel
    {
        #region Fields

        private readonly IKinectSensor _sensor;
        private bool _nearModeActive;
        private bool _cpuDepthImgVisible;
        
        //TODO: Save in Settings
        private float _minDepthTouch = 40;
        private float _maxDepthTouch = 220;
        
        private float _scaleKinectImgX = 3;
        private float _scaleKinectImgY = 3;
        private float _offsetKinectImgX;
        private float _offsetKinectImgY;
        private bool _scaleFromCenter;

        // private BitmapImage _depthImgCPU;

        #endregion

        #region Properties

        public bool SensorConnected => _sensor.SensorState != SensorState.NotFound;

        public IKinectSensor Sensor => _sensor;

        public ImageSource DepthImage { get; private set; }

        public ImageSource DepthImgCPU { get; private set; }

        public VectorFieldViewModel VectorFieldVM { get; private set; }

        public bool IsNearModeActive
        {
            get => _nearModeActive;
            set
            {
                if (_nearModeActive == value)
                    return;
                _nearModeActive = _sensor.ToggleNearMode();
                OnPropertyChanged(this.GetMemberName(vm => vm.IsNearModeActive));
            }
        }

        public bool ScaleDepthValues
        {
            get => _sensor.ScaleValues;
            set
            {
                if (_sensor.ScaleValues == value)
                    return;
                _sensor.ScaleValues = value;
                OnPropertyChanged(this.GetMemberName(vm => ScaleDepthValues));
            }
        }

        public bool ShowCPUDepthImage
        {
            get => _cpuDepthImgVisible;
            set
            {
                if (_cpuDepthImgVisible == value)
                    return;
                _cpuDepthImgVisible = value;
                OnPropertyChanged(this.GetMemberName(vm => ShowCPUDepthImage));
            }
        }


        public int ElevationAngle
        {
            get => _sensor.ElevationAngle;
            set
            {
                if (_sensor.ElevationAngle == value)
                    return;
                _sensor.ElevationAngle = value;
                OnPropertyChanged(this.GetMemberName(vm => vm.ElevationAngle));
            }
        }

        public int PositionThreshold
        {
            get => _sensor.TrackingProperties.PositionThreshold;
            set
            {
                if (_sensor.TrackingProperties.PositionThreshold == value)
                    return;
                _sensor.TrackingProperties.PositionThreshold = value;
                Settings.Default.PositionThreshold = value;
                OnPropertyChanged(this.GetMemberName(vm => vm.PositionThreshold));
            }
        }

        public int PushPullThreshold
        {
            get => _sensor.TrackingProperties.PushPullThreshold;
            set
            {
                if (_sensor.TrackingProperties.PushPullThreshold == value)
                    return;
                _sensor.TrackingProperties.PushPullThreshold = value;
                Settings.Default.PushPullThreshold = value;
                OnPropertyChanged(this.GetMemberName(vm => vm.PushPullThreshold));
            }
        }

        public int MaxMinDifferenceThreshold
        {
            get => _sensor.TrackingProperties.MaxMinDifferenceThreshold;
            set
            {
                if (_sensor.TrackingProperties.MaxMinDifferenceThreshold == value)
                    return;
                _sensor.TrackingProperties.MaxMinDifferenceThreshold = value;
                Settings.Default.MinMaxThreshold = value;
                OnPropertyChanged(this.GetMemberName(vm => vm.MaxMinDifferenceThreshold));
            }
        }

        public float MinDepthTouch
        {
            get => _minDepthTouch;
            set
            {
                if (Math.Abs(_minDepthTouch - value) < float.Epsilon || !(_maxDepthTouch > value))
                    return;
                _minDepthTouch = value;
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => MinDepthTouch));
            }
        }

        public float MaxDepthTouch
        {
            get => _maxDepthTouch;
            set
            {
                if (Math.Abs(_maxDepthTouch - value) < float.Epsilon || !(_minDepthTouch < value))
                    return;
                _maxDepthTouch = value;
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => MaxDepthTouch));
            }
        }

        public float ScaleKinectImgX => _scaleKinectImgX;

        public float ScaleKinectImgXSliderValue
        {
            get => _scaleKinectImgX*100;

            set
            {
                if (Math.Abs(_scaleKinectImgX/100.0f - value) < float.Epsilon)
                    return;
                _scaleKinectImgX = value / 100.0f;
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => ScaleKinectImgXSliderValue));
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => ScaleKinectImgX));
            }
        }

        public float ScaleKinectImgY => _scaleKinectImgY;

        public float ScaleKinectImgYSliderValue
        {
            get => _scaleKinectImgY * 100;

            set
            {
                if (Math.Abs(_scaleKinectImgY / 100.0f - value) < float.Epsilon)
                    return;
                _scaleKinectImgY = value / 100.0f;
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => ScaleKinectImgYSliderValue));
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => ScaleKinectImgY));
            }
        }

        public float OffsetKinectImgX
        {
            get => _offsetKinectImgX;

            set
            {
                if (Math.Abs(_offsetKinectImgX - value) < float.Epsilon)
                    return;
                _offsetKinectImgX = value;
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => OffsetKinectImgX));
            }
        }

        public float OffsetKinectImgY
        {
            get => _offsetKinectImgY;

            set
            {
                if (Math.Abs(_offsetKinectImgY - value) < float.Epsilon)
                    return;
                _offsetKinectImgY = value;
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => OffsetKinectImgY));
            }
        }

        public bool ScaleFromCenter
        {
            get => _scaleFromCenter;
            set
            {
                if (_scaleFromCenter == value)
                    return;
                _scaleFromCenter = value;
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => ScaleFromCenter));
            }
        }

        public bool ShowLegend { get; private set; }


        public KinectFrameProperties DepthFrameProperties { get; private set; }

        public TogglePropertyCommand TogglePropertyCmd { get; private set; }

        public ChangeSensorElevationCommand ChangeSensorElevationCmd { get; private set; }

        #endregion

        #region Constructor

        public MSKinectSensorViewModel()
        {
            _sensor = new MSKinectSensor();
            _sensor.DepthFrameProcessed += UpdateDepthImage;

            var processorType = Settings.Default.ApplicationType != 0
                ? FrameProcessorType.Specific
                : FrameProcessorType.Standard;

            _sensor.Initialize(processorType);
            _sensor.TrackingProperties.PositionThreshold = Settings.Default.PositionThreshold;
            _sensor.TrackingProperties.PushPullThreshold = Settings.Default.PushPullThreshold;
            _sensor.TrackingProperties.MaxMinDifferenceThreshold = Settings.Default.MinMaxThreshold;
            ScaleKinectImgXSliderValue = Convert.ToSingle(Settings.Default.ScaleKinectImgX);
            ScaleKinectImgYSliderValue = Convert.ToSingle(Settings.Default.ScaleKinectImgY);
            OffsetKinectImgX = Convert.ToSingle(Settings.Default.OffsetKinectImgX);
            OffsetKinectImgY = Convert.ToSingle(Settings.Default.OffsetKinectImgY);
            ScaleFromCenter = Settings.Default.ScaleFromCenter;
            MinDepthTouch = Convert.ToSingle(Settings.Default.MinDepthTouch);
            MaxDepthTouch = Convert.ToSingle(Settings.Default.MaxDepthTouch);
            VectorFieldVM = new VectorFieldViewModel(this);
            OnPropertyChanged(this.GetMemberName(vm => vm.ElevationAngle));
            OnPropertyChanged(this.GetMemberName(vm => vm.ScaleDepthValues));
            TogglePropertyCmd = new TogglePropertyCommand(this);
            ChangeSensorElevationCmd = new ChangeSensorElevationCommand(this);

            OnPropertyChanged(this.GetMemberName(vm => vm.Sensor.DepthImgSize.X));
            OnPropertyChanged(this.GetMemberName(vm => vm.Sensor.DepthImgSize.Y));
        }

        #endregion

        #region public Methods

        public void SetDepthValueRange(float min, float max)
        {
            if (_sensor == null)
                return;

            _sensor.SetTrackingRange(min, max);
        }

        #endregion

        #region Auxiliary Methods

        private void UpdateDepthImage(object sender, KinectFrameEventArgs e)
        {
            if (e.FrameProperties == null)
                return;

            //var bmp = DepthImage as WriteableBitmap;
            //if (bmp != null)
            //{

            //}

            DepthImage = e.FrameData;
            DepthFrameProperties = e.FrameProperties;
            DepthImgCPU = e.Thumb;
            ShowLegend = Math.Abs(e.FrameProperties.Maximum.DepthValue - e.FrameProperties.Minimum.DepthValue) >
                         _sensor.TrackingProperties.MaxMinDifferenceThreshold;

            OnPropertyChanged(this.GetMemberName(vm => vm.ShowLegend));
            OnPropertyChanged(this.GetMemberName(vm => vm.DepthImage));
            OnPropertyChanged(this.GetMemberName(vm => vm.DepthFrameProperties));
            OnPropertyChanged(this.GetMemberName(vm => vm.DepthImgCPU));
        }


        private static BitmapImage LoadImage(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0) return null;
            var image = new BitmapImage();
            using (var mem = new MemoryStream(imageData))
            {
                mem.Position = 0;
                image.BeginInit();
                image.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = null;
                image.StreamSource = mem;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }

        #endregion
    }
}
