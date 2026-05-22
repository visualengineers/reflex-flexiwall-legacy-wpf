using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using FastDrawingUtilityLibrary;
using FlexiWallWPF.Commands;
using FlexiWallWPF.Model;
using FlexiWallWPF.Properties;
using FlexiWallWPF.Util;
using SharpDX.Direct3D11;
using SharpDX.WPF;
using UtilityLibrary.Reflection;
using UtilityLibrary.ViewModel;
using System.ComponentModel;
using Microsoft.Practices.Prism.PubSubEvents;
using System.Windows.Media;
using ZUIFramework.Model;

namespace FlexiWallWPF.ViewModel
{
    public class FlexiWallViewModel : BaseViewModel, IFlexiWallApplicationActions
    {
        #region Fields

        private ActionPropertiesViewModel _selectedAction;
        private LogViewModel _logVm;
        private readonly EffectProperties _fxProps;
        private bool _showPropertyPanel;
        private bool _showHelp;
        private bool _isFullScreen;
        private bool _useDDS;
        private LayeredTextureResourceViewModel _selectedLayeredTextureResource;
        private DDSTextureResourceViewModel _selectedDDSTextureResource;
        private int _textureIdx;
        private double _currFps;
        private const double Tolerance = 0.01;
        private ulong _frameCounter;
        private double _totalFps;
        private double _elapsedTime;
        private readonly Device _device;
        private bool _showExtrema;
        private bool _showCalibration;
        private bool _showVectorField;

        //EventAggregator: use to send Data to Observer
        private readonly IEventAggregator _aggregator;

        #endregion

        #region Properties

        public ObservableCollection<VectorData> Vectors { get; private set; }

        public IDirect3D Scene { get; private set; }

        public ObservableCollection<TextureResourceViewModel> TextureRepository { get; private set; }

        public MSKinectSensorViewModel KinectVm { get; private set; }

        public CalibrationSolver Calibration { get; private set; }


        public int SelectedTextureIndex
        {
            get => _textureIdx;

            set
            {
                if (_textureIdx == value)
                    return;
                _textureIdx = value;
                SwitchTextureIndex();
                OnPropertyChanged(this.GetMemberName(vm => vm.SelectedTextureIndex));                
            }
        }

        public LayeredTextureResourceViewModel SelectedLayeredTextureResource
        {
            get => _selectedLayeredTextureResource;
            set
            {
                ChangeSelectedResourceVm(value, ref _selectedLayeredTextureResource);
                OnPropertyChanged(this.GetMemberName(vm => vm.SelectedLayeredTextureResource));
            }
        }

        public DDSTextureResourceViewModel SelectedDDSTextureResourceViewModel
        {
            get => _selectedDDSTextureResource;
            set
            {
                ChangeSelectedResourceVm(value, ref _selectedDDSTextureResource);
                OnPropertyChanged(this.GetMemberName(vm => vm.SelectedDDSTextureResourceViewModel));
            }
        }

        public Visibility PropertyPanelVisibility => _showPropertyPanel ? Visibility.Visible : Visibility.Collapsed;

        public Visibility HelpPanelVisibility => _showHelp ? Visibility.Visible : Visibility.Collapsed;

        public Visibility TitleBarVisibility => _isFullScreen ? Visibility.Collapsed : Visibility.Visible;

        public string AppVersion => "Version " + Assembly.GetExecutingAssembly().GetName().Version;

        public string CurrentFps => $"{_currFps:0.00}";

        public string AverageFps
        {
            get
            {
                if (_elapsedTime <= 0)
                    return "0";

                var result = _frameCounter / _elapsedTime;
                return $"{result:0.00}";
            }
        }

        public string TotalFrames => $"{_frameCounter:0}";

        public ObservableCollection<Point2D> ProjectorCoordinates { get; set; }

        public ObservableCollection<Point3D> KinectCoordinates { get; set; }

        public double CurrFps
        {
            get => _currFps;
            set
            {
                _currFps = value;
                _totalFps += value;
                _frameCounter++;
                // only update every 4 Frames
                if (_frameCounter % 4 == 0)
                {
                    OnPropertyChanged(this.GetMemberName(vm => vm.AverageFps));
                }
                OnPropertyChanged(this.GetMemberName(vm => vm.CurrFps));
                OnPropertyChanged(this.GetMemberName(vm => vm.CurrentFps));
                OnPropertyChanged(this.GetMemberName(vm => vm.TotalFrames));
            }
        }

        public double TotalTime
        {
            get => _elapsedTime;
            set
            {
                if (Math.Abs(_elapsedTime - value) < Tolerance)
                    return;

                _elapsedTime = value;
                OnPropertyChanged(this.GetMemberName(vm => vm.TotalTime));
            }
        }

        public bool Use3DTextures
        {
            get => _useDDS;
            set
            {
                if (_useDDS == value)
                    return;
                _useDDS = value;
                InitTextureRepo();
                OnPropertyChanged(this.GetMemberName(vm => vm.Use3DTextures));
            }
        }

        public bool ShowDepth
        {
            get => _fxProps.ShowDepth;
            set
            {
                if (_fxProps.ShowDepth == value)
                    return;
                _fxProps.ShowDepth = value;
                if (KinectVm != null && KinectVm.SensorConnected)
                    KinectVm.Sensor.ShowDepthImage = value;
                EffectPropertiesProvider.CurrentlyActiveProperties = _fxProps;
                OnPropertyChanged(this.GetMemberName(vm => vm.ShowDepth));
                OnPropertyChanged(this.GetMemberName(vm => vm.ShowDepthFloat));
            }
        }

        public float ShowDepthFloat
        {
            get => _fxProps.ShowDepth ? 1.0f : 0.0f;
            set
            {
                var showDepth = value > 0.5f;

                if (_fxProps.ShowDepth.Equals(showDepth))
                    return;

                _fxProps.ShowDepth = showDepth;
                EffectPropertiesProvider.CurrentlyActiveProperties = _fxProps;
                OnPropertyChanged(this.GetMemberName(vm => vm.ShowDepth));
                OnPropertyChanged(this.GetMemberName(vm => vm.ShowDepthFloat));
            }
        }

        public bool ShowExtrema
        {
            get => _showExtrema;
            set
            {
                if (_showExtrema == value)
                    return;
                _showExtrema = value;
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => ShowExtrema));
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => VectorFieldOverlayVisibility));
            }
        }

        public bool ShowVectorField
        {
            get => _showVectorField;
            set
            {
                if (_showVectorField == value)
                    return;
                _showVectorField = value;
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => ShowVectorField));
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => VectorFieldOverlayVisibility));
            }
        }
        
        public bool ShowFullscreenLegend { get; }
        
        public bool ShowSensorUI { get; }

        public Visibility VectorFieldOverlayVisibility => ShowVectorField || ShowExtrema ? Visibility.Visible : Visibility.Collapsed;

        public bool ShowCalibration
        {
            get => _showCalibration;
            set
            {
                if (_showCalibration == value)
                    return;
                _showCalibration = value;
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => ShowCalibration));
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => CalibrationOverlayVisibility));
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => PhysicsSimVisibility));
            }
        }

        public Visibility CalibrationOverlayVisibility => ShowCalibration ? Visibility.Visible : Visibility.Collapsed;

        public Visibility PhysicsSimVisibility => ShowCalibration ? Visibility.Collapsed: Visibility.Visible;

        public Visibility FullScreenLegendVisibility => ShowFullscreenLegend ? Visibility.Visible : Visibility.Collapsed;

        public float MinDepth
        {
            get => _fxProps.ClampDepthMin;
            set
            {
                if (_fxProps.ClampDepthMin.Equals(value))
                    return;
                _fxProps.ClampDepthMin = value;
                EffectPropertiesProvider.CurrentlyActiveProperties = _fxProps;
                KinectVm.SetDepthValueRange(MinDepth, MaxDepth);
                OnPropertyChanged(this.GetMemberName(vm => vm.MinDepth));
            }
        }

        public float MaxDepth
        {
            get => _fxProps.ClampDepthMax;
            set
            {
                if (_fxProps.ClampDepthMax.Equals(value))
                    return;
                _fxProps.ClampDepthMax = value;
                EffectPropertiesProvider.CurrentlyActiveProperties = _fxProps;
                KinectVm.SetDepthValueRange(MinDepth, MaxDepth);
                OnPropertyChanged(this.GetMemberName(vm => vm.MaxDepth));
            }
        }

        public float BlurRadius
        {
            get => _fxProps.BlurRadius;
            set
            {
                if (Math.Abs(_fxProps.BlurRadius - value) < Tolerance)
                    return; 
                _fxProps.BlurRadius = value;
                EffectPropertiesProvider.CurrentlyActiveProperties = _fxProps;
                OnPropertyChanged(this.GetMemberName(vm => vm.BlurRadius));
            }
        }

        public bool InterpolateDepthLayers
        {
            get => _fxProps.InterpolateDepthLayers;
            set
            {
                if (_fxProps.InterpolateDepthLayers == value)
                    return;
                _fxProps.InterpolateDepthLayers = value;
                EffectPropertiesProvider.CurrentlyActiveProperties = _fxProps;
                OnPropertyChanged(this.GetMemberName(vm => vm.InterpolateDepthLayers));
                OnPropertyChanged(this.GetMemberName(vm => vm.InterpolateDepthLayersFloat));
            }
        }

        public float InterpolateDepthLayersFloat => _fxProps.InterpolateDepthLayers ? 1.0f : 0.0f;

        public ObservableCollection<ActionPropertiesViewModel> Actions { get; private set; }

        public ActionPropertiesViewModel SelectedAction
        {
            get => _selectedAction;
            set
            {
                if (_selectedAction == value)
                    return;
                if (_selectedAction != null)
                    _selectedAction.IsSelectionLocked = false;

                _selectedAction = value;

                if (_selectedAction != null)
                {
                    _selectedAction.IsSelectionLocked = true;
                    _selectedAction.PropertyChanged += SendActionPoint;
                }


                OnPropertyChanged(this.GetMemberName(vm => vm.SelectedAction));
            }
        }

        //ALEX: publish ActionPoint
        private void SendActionPoint(object sender, PropertyChangedEventArgs e)
        {

            var aPoint = new ActionPoint
            {
                Diameter = SelectedAction?.Diameter ?? 0,
                CenterPoint = SelectedAction?.CenterPosition ?? new Point(0,0),
                ColorIntensity = SelectedAction?.ColorIntensity ?? Colors.White,
                CenterOffset = SelectedAction?.CenterOffset ?? 0
            };

            _aggregator.GetEvent<PubSubEvent<ActionPoint>>().Publish(aPoint);
            _aggregator.GetEvent<PubSubEvent<bool>>().Publish(ShowDepth);
        }

        public LogViewModel LogVm
        {
            get => _logVm;
            set
            {
                if (_logVm == value)
                    return;
                _logVm = value;
                OnPropertyChanged(this.GetMemberName(vm => LogVm));
            }
        } 

        public FlexiWallActionCommand ActionCmd { get; private set; }

        public ClearActionsCommand ClearCmd { get; private set; }

        public ApplicationCommand AppCmd { get; private set; }

        public ChangeTextureResourcesCommand ChangeTextureCmd { get; private set; }

        public SwitchVisualizationCommand SwitchVisualizationCmd { get; private set; }

        public SaveDefaultSettingsCommand SaveSettingsCmd { get; private set; }

        public TogglePropertyCommand TogglePropertyCmd { get; private set; }

        public StartCalibrationCommand StartCalibrationCmd { get; private set; }

        #endregion

        #region Constructor
        public FlexiWallViewModel(IEventAggregator aggregator, LogViewModel logVm)
        {
            _fxProps = new EffectProperties
            {
                ClampDepthMin = 0.0f,
                ClampDepthMax = 1.0f,
                ShowDepth = false
            };

            _logVm = logVm;
            Actions = new ObservableCollection<ActionPropertiesViewModel>();
            ActionCmd = new FlexiWallActionCommand(this);
            ClearCmd = new ClearActionsCommand(this);
            AppCmd = new ApplicationCommand(this);
            ChangeTextureCmd = new ChangeTextureResourcesCommand(this);
            SwitchVisualizationCmd = new SwitchVisualizationCommand(this);
            SaveSettingsCmd = new SaveDefaultSettingsCommand(this);
            StartCalibrationCmd = new StartCalibrationCommand(this);
            TogglePropertyCmd = new TogglePropertyCommand(this);
            Calibration = new CalibrationSolver(this);
            ProjectorCoordinates = new ObservableCollection<Point2D>();
            KinectCoordinates = new ObservableCollection<Point3D>();
            KinectVm = new MSKinectSensorViewModel();
            Vectors = new ObservableCollection<VectorData>();
            InitTextureRepo();

            if (Settings.Default.ApplicationType == (short) AppType.StackedTextures)
            {
                var renderer = new D3D11();
                _device = renderer.Device;
                Scene = new SharpDXFiles.Scene(this) {Renderer = renderer};
            }
            // Apply Default Values
            SaveSettingsCmd.Execute("Apply");

            //Initialize EventAggregator and provide ZUI with initial values
            this._aggregator = aggregator;
            aggregator.GetEvent<PubSubEvent<ImageSource>>().Publish(SelectedLayeredTextureResource.Textures[0]);

            ShowFullscreenLegend = Settings.Default.ShowFullscreenLegend;
            OnPropertyChanged(nameof(ShowFullscreenLegend));
            OnPropertyChanged(nameof(FullScreenLegendVisibility));

            ShowSensorUI = Settings.Default.ShowSensorUI;
            OnPropertyChanged(nameof(ShowSensorUI));
        }


        #endregion

        #region events

        public event EventHandler SelectedTextureChanged;

        private void OnSelectedTextureChanged()
        {
            if (SelectedTextureChanged != null)
                SelectedTextureChanged(this, null);
        }

        #endregion

        #region Auxiliary Methods (switching Texture Repositories)

        private void InitTextureRepo()
        {
            if (TextureRepository == null)
            {
                TextureRepository = new ObservableCollection<TextureResourceViewModel>();
            }
            else
            {
                TextureRepository.ToList().ForEach(repo => repo.Unload());
                TextureRepository.Clear();
            }

            if (Use3DTextures)
            {
                //TODO: outsourcing
                var acc = new XmlTextureResourceAccess<DDSTextureRepository>();
                ITextureRepository<DDSTextureResource> repo = acc.Load("resources/dataDDS.xml");
               
                repo.TextureResources.ForEach(res => TextureRepository.Add(new DDSTextureResourceViewModel(res, res.Formats.FirstOrDefault(), _device)));
                if (SelectedDDSTextureResourceViewModel == null)
                    SelectedDDSTextureResourceViewModel = TextureRepository[0] as DDSTextureResourceViewModel;
            }
            else
            {
                //TODO: outsourcing
                var acc = new XmlTextureResourceAccess<LayeredTextureRepository>();
                ITextureRepository<LayeredTextureResource> repo = acc.Load("resources/data.xml");
            

                //TODO: Refactor: create  Property (DependencyProperty ?) or define in Settings.xml instead of initializing formatString here
                var h = SystemParameters.PrimaryScreenHeight;
                var formatString = "1080p";

                if (h < 800)
                    formatString = "720p";
                else if (h < 1000)
                    formatString = "800p";
                
                repo.TextureResources.ForEach(res => TextureRepository.Add(new LayeredTextureResourceViewModel(res, formatString)));
                if (SelectedLayeredTextureResource == null)
                    SelectedLayeredTextureResource = TextureRepository[0] as LayeredTextureResourceViewModel;
            }
        }

        private void SwitchTextureIndex()
        {
            if (Use3DTextures)
            {
                SelectedDDSTextureResourceViewModel = TextureRepository[SelectedTextureIndex] as DDSTextureResourceViewModel;
            }
            else
            {
                SelectedLayeredTextureResource = TextureRepository[SelectedTextureIndex] as LayeredTextureResourceViewModel;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// why use generic type parameter instead of simply using base class 
        /// (== "private void ChangeSelectedResource(TextureResourceViewModel newValue, ref TextureResourceViewModel property)) ?
        /// "ref" in C# does not allow to be used with any type different from the type specified (no derived types etc.). Reason for this:
        /// allowing derived types to be passed by reference would wallow you to do something like this:
        /// <code>
        /// class Base { }
        /// 
        /// class Derived : Base { }
        /// 
        /// class Program
        /// {
        ///     static void f(ref Base b) { }
        /// 
        ///     public static void Main()
        ///     {
        ///         Derived d = new Derived();
        ///         f(ref d);
        ///     }
        /// }
        /// 
        /// static void f(ref Base b) { b = new Base(); }
        /// </code>
        /// which would completely break type-safety (consider: calling
        /// <code>
        /// d.OnlyInDerived()
        /// </code>
        /// somewhere else in code...)
        /// </remarks>
        /// <typeparam name="T"></typeparam>
        /// <param name="newValue"></param>
        /// <param name="property"></param>
        private void ChangeSelectedResourceVm<T>(T newValue, ref T property) where T : TextureResourceViewModel
        {
            if (property == newValue)
                return;
            if (property != null)
                property.Unload();
            property = newValue;
            if (property != null)
                property.Load();

            OnSelectedTextureChanged();
        }

        #endregion

        #region Implementation of IFlexiWallApplicationActions

        public void TogglePropertyPanelVisibility()
        {
            _showPropertyPanel = !_showPropertyPanel;
            OnPropertyChanged(this.GetMemberName(vm => vm.PropertyPanelVisibility));
        }

        public void ToggleFullScreen()
        {
            _isFullScreen = !_isFullScreen;
            if (Application.Current.MainWindow != null)
                Application.Current.MainWindow.WindowState = _isFullScreen ? WindowState.Maximized : WindowState.Normal;
            OnPropertyChanged(this.GetMemberName(vm => vm.TitleBarVisibility));
        }

        public void ToggleAppMinimized()
        {
            if (Application.Current.MainWindow != null)
                Application.Current.MainWindow.WindowState = WindowState.Minimized;
        }

        public void Exit()
        {
            Application.Current.Shutdown();
        }

        public void ToggleHelp()
        {
            _showHelp = !_showHelp;
            OnPropertyChanged(this.GetMemberName(vm => vm.HelpPanelVisibility));
        }

        public void ToggleLogVisibility()
        {
            _logVm.LogWindowCmd.Execute("ToggleVisibility");
        }

        #endregion
    }
}
