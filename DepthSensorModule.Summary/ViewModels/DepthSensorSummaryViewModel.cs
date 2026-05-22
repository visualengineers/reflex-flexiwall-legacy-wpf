using CommonClassesLib.Model;
using CommonClassesLib.Util;
using DepthSensorModule.Interface.EventArgs;
using DepthSensorModule.Interface.Events;
using DepthSensorModule.Interface.Models;
using DepthSensorModule.Summary.Models;
using DepthSensorModule.Summary.Models.FrameDataProcessors;
using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Mvvm;
using Microsoft.Practices.Prism.PubSubEvents;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Practices.Prism.Logging;
using Microsoft.Practices.ServiceLocation;

namespace DepthSensorModule.Summary.ViewModels
{
    public class DepthSensorSummaryViewModel : BindableBase
    {
        #region Fields

        private readonly IEventAggregator _eventAggregator;

        private readonly IModuleCatalog _moduleCatalog;

        private readonly IModuleManager _moduleManager;

        private IDepthFrameDataProcessor _frameDataProcessor;

        private FrameDataProcessingProperties _processingProperties;

        private DepthFrameProperties _currentDepthFrameProperties;

        private bool _showDepth;

        private bool _isProcessing;

        private const int ThumbScaleFactor = 10;

        #endregion

        public DepthSensorSummaryViewModel(IEventAggregator eventAggregator, IModuleCatalog moduleCatalog, IModuleManager moduleManager)
        {
            if (eventAggregator == null)
            {
                ServiceLocator.Current?.GetInstance<ILoggerFacade>()?.Log("EventAggregator is null.", Category.Exception, Priority.High);
                throw new ArgumentNullException(nameof(eventAggregator));
            }

            if (moduleCatalog == null)
            {
                ServiceLocator.Current?.GetInstance<ILoggerFacade>()?.Log("ModuleCatalog is null.", Category.Exception, Priority.High);
                throw new ArgumentNullException(nameof(moduleCatalog));
            }
            if (moduleManager == null)
            {
                ServiceLocator.Current?.GetInstance<ILoggerFacade>()?.Log("ModuleManager is null.", Category.Exception, Priority.High);
                throw new ArgumentNullException(nameof(moduleManager));
            }

            _eventAggregator = eventAggregator;
            _moduleCatalog = moduleCatalog;
            _moduleManager = moduleManager;

            // Subscribe to the DepthSensorStartedEvent.
            // This event is fired whenever a depth sensor has been started.
            _eventAggregator.GetEvent<DepthSensorStartedEvent>().Subscribe(DepthSensorStarted);

            // Subscribe to the DepthFrameUpdatedEvent.
            // This event is fired whenever the depth frame has been updated.
            _eventAggregator.GetEvent<DepthFrameUpdatedEvent>().Subscribe(DepthDataProcessing);

            _moduleManager.LoadModuleCompleted += LoadModuleComplete;

            LoadDepthSensorModuleCmd = new DelegateCommand<ModuleInfo>(LoadDepthSensorModule);

            // Search for modules which implement the IDepthSensorModule interface and filter them out.
            DepthSensorModuleInfoList = new List<ModuleInfo>(moduleCatalog.Modules).FindAll(m => typeof(IDepthSensorModule).IsAssignableFrom(Type.GetType(m.ModuleType)));
        }

        #region Properties

        /// <summary>
        /// Command is invoked when the depth sensor module should loaded.
        /// </summary>
        public ICommand LoadDepthSensorModuleCmd { get; private set; }

        /// <summary>
        /// Gets the list of depth sensor ModuleInfos.
        /// </summary>
        public IEnumerable<ModuleInfo> DepthSensorModuleInfoList { get; private set; }

        /// <summary>
        /// Gets or sets whether the depth image is shown.
        /// </summary>
        public bool ShowDepthImage
        {
            get => _showDepth;
            set => SetProperty(ref _showDepth, value);
        }

        /// <summary>
        /// Bitmap that will hold color information
        /// </summary>
        public WriteableBitmap ColorBitmap { get; private set; }

        /// <summary>
        /// Bitmap that will hold thumbnail of color information
        /// </summary>
        public WriteableBitmap ColorThumbBitmap { get; private set; }

        #endregion

        /// <summary>
        /// Load a depth sensor module.
        /// </summary>
        /// <param name="moduleInfo">Information about the depth sensor module which has to be load.</param>
        private void LoadDepthSensorModule(ModuleInfo moduleInfo)
        {
            ServiceLocator.Current?.GetInstance<ILoggerFacade>()?.Log(
                $"Attempt to load module: {moduleInfo.ModuleName} | {moduleInfo.ModuleType}", Category.Debug, Priority.Low);

            _moduleManager.LoadModule(moduleInfo.ModuleName);

            OnPropertyChanged(nameof(moduleInfo.State));
        }

        /// <summary>
        /// Called when a module has been loaded completely.
        /// </summary>
        /// <param name="sender">IModuleManager.</param>
        /// <param name="e"></param>
        private void LoadModuleComplete(object sender, LoadModuleCompletedEventArgs e)
        {
            // Check if the loaded module is a depth sensor module.
            if (typeof(IDepthSensorModule).IsAssignableFrom(Type.GetType(e.ModuleInfo.ModuleType)))
            {
                if (e.Error != null)
                {
                    ServiceLocator.Current?.GetInstance<ILoggerFacade>()?.Log($"Cannot load Module. Error : {e.Error}", Category.Exception, Priority.High);
                }
            }

            ServiceLocator.Current?.GetInstance<ILoggerFacade>()?.Log(
                $"Successfully loaded module: {e.ModuleInfo.ModuleName} | {e.ModuleInfo.ModuleType}", Category.Debug, Priority.Low);
        }

        /// <summary>
        /// Called when a depth sensor has been started.
        /// Initialize vector field, frame data processing properties, color bitmap, color thumbnail and frame data processor.
        /// </summary>
        /// <param name="depthSensor">Depth sensor.</param>
        private void DepthSensorStarted(IDepthSensor depthSensor)
        {

            ServiceLocator.Current?.GetInstance<ILoggerFacade>()?.Log(
                $"DepthSensor started - State: {depthSensor.SensorState}, Type: {depthSensor.GetType().FullName}", Category.Debug, Priority.Low);

            var vectorFieldSkip = 4;
            var vectorFieldWidth = depthSensor.FrameWidth / vectorFieldSkip;
            var vectorFieldHeight = depthSensor.FrameHeight / vectorFieldSkip;

            var vectorField = new KinectDerivedVectorField(vectorFieldWidth, vectorFieldHeight, vectorFieldSkip, VectorFieldMaskSize.ThreeTimesThree);

            _processingProperties = new FrameDataProcessingProperties
            {
                MaxDepth = 1.0f,
                MinDepth = 0.0f,
                ScaleValues = true,
                ThumbNailScale = ThumbScaleFactor,
                VectorField = vectorField
            };

            ServiceLocator.Current?.GetInstance<ILoggerFacade>()?.Log(
                $"DepthSensor ProcessingProperties: {_processingProperties.GetExtendedString()}", Category.Debug, Priority.Low);

            // This is the bitmap we'll display on-screen
            ColorBitmap = new WriteableBitmap(depthSensor.FrameWidth, depthSensor.FrameHeight, 96.0, 96.0, PixelFormats.Bgr32, null);

            // This is the bitmap we'll display on-screen
            ColorThumbBitmap = new WriteableBitmap(vectorField.SizeX, vectorField.SizeY, 96.0, 96.0, PixelFormats.Bgr32, null);

            _frameDataProcessor = new DelFlexKinectFrameDataProcessor(vectorFieldWidth, vectorFieldHeight);

            ServiceLocator.Current?.GetInstance<ILoggerFacade>()?.Log(
               $"FrameDataProcessor applied: {_frameDataProcessor.GetType().FullName}", Category.Debug, Priority.Low);
        }

        /// <summary>
        /// Process depth data when the depth frame has been updated.
        /// </summary>
        /// <param name="args">Depth frame properties.</param>
        private async void DepthDataProcessing(DepthFrameUpdatedEventArgs args)
        {
            if (_isProcessing)
                return;

            _isProcessing = true;

            try
            {
                _currentDepthFrameProperties =
                    await Task.Run(() => _frameDataProcessor.ProcessDepthImage(args, _processingProperties));
            }
            catch (Exception exc)
            {
                ServiceLocator.Current?.GetInstance<ILoggerFacade>()?.Log("Exception when processing depth data: " + exc.Message, Category.Exception, Priority.High);

                _isProcessing = false;
                return;
            }

            if (_currentDepthFrameProperties == null)
            {
                _isProcessing = false;
                return;
            }

            if (ShowDepthImage)
            {
                // Write the pixel data into our bitmap
                ColorBitmap.WritePixels(
                    new Int32Rect(0, 0, ColorBitmap.PixelWidth, ColorBitmap.PixelHeight),
                    _currentDepthFrameProperties.MappedColorPixels,
                    ColorBitmap.PixelWidth * sizeof(int),
                    0);

                if (_currentDepthFrameProperties.CreatedThumb)
                {
                    ColorThumbBitmap.WritePixels(
                        new Int32Rect(0, 0, ColorThumbBitmap.PixelWidth, ColorThumbBitmap.PixelHeight),
                        _currentDepthFrameProperties.ThumbMappedColorPixels,
                        ColorThumbBitmap.PixelWidth * sizeof(int),
                        0);
                }

            }

            var result = new DepthFrameProcessedEventArgs(
                _currentDepthFrameProperties.MappedColorPixels,
                args.LengthInPixels * args.BytesPerPixel,
                ColorBitmap,
                ColorThumbBitmap,
                _currentDepthFrameProperties);

            _eventAggregator.GetEvent<DepthFrameProcessedEvent>().Publish(result);

            _isProcessing = false;
        }
    }
}
