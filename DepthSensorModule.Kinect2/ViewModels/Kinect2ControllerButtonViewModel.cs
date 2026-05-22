using DepthSensorModule.Interface;
using DepthSensorModule.Interface.Events;
using DepthSensorModule.Interface.Models;
using DepthSensorModule.Kinect2.Models;
using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Mvvm;
using Microsoft.Practices.Prism.PubSubEvents;
using Microsoft.Practices.Prism.Regions;
using System;
using System.Windows.Input;

namespace DepthSensorModule.Kinect2.ViewModels
{
    /// <summary>
    /// View model to support the Kinect2ButtonView.
    /// </summary>
    public class Kinect2ControllerButtonViewModel : BindableBase
    {
        #region Fields

        private readonly IDepthSensor _depthSensor;

        private readonly IEventAggregator _eventAggregator;

        private readonly IRegionManager _regionManager;

        #endregion

        public Kinect2ControllerButtonViewModel(IKinect2Sensor depthSensor, IEventAggregator eventAggregator, IRegionManager regionManager)
        {
            if (depthSensor == null) throw new ArgumentNullException("depthSensor");
            if (eventAggregator == null) throw new ArgumentNullException("eventAggregator");
            if (regionManager == null) throw new ArgumentNullException("regionManager");

            _depthSensor = depthSensor;
            _eventAggregator = eventAggregator;
            _regionManager = regionManager;

            // Subscribe to the DepthSensorStartedEvent.
            // This event is fired whenever a depth sensor has been started.
            _eventAggregator.GetEvent<DepthSensorStartedEvent>().Subscribe(DepthSensorStarted);

            ToggleSensorCmd = new DelegateCommand(ToggleSensorActivity);
        }

        #region Properties

        /// <summary>
        /// Command is invoked when the depth sensor should start or stop.
        /// </summary>
        public ICommand ToggleSensorCmd { get; private set; }

        /// <summary>
        /// Gets the kinect v2 sensor.
        /// </summary>
        public IKinect2Sensor Sensor { get; private set; }

        #endregion

        /// <summary>
        /// Start or stop the depth sensor. If the sensor starts without an error
        /// a DepthSensorStartedEvent is published and the depth sensor properties view
        /// is shown in the depth sensor properties region.
        /// </summary>
        private void ToggleSensorActivity()
        {
            if (_depthSensor.SensorState != SensorState.Running)
            {
                _depthSensor.Initialize();

                if (_depthSensor.SensorState == SensorState.Running)
                {
                    _eventAggregator.GetEvent<DepthSensorStartedEvent>().Publish(_depthSensor);

                    _regionManager.RequestNavigate(DepthSensorRegionNames.DepthSensorPropertyRegion, "Kinect2PropertiesView");
                }
                else
                {
                    // TODO: Log that the sensor couldn't be initialized/started.
                }
            }
            else
            {
                _depthSensor.Stop();
            }
        }

        /// <summary>
        /// Called when a depth sensor has been started.
        /// </summary>
        /// <param name="depthSensor">Depth sensor which has been started.</param>
        private void DepthSensorStarted(IDepthSensor depthSensor)
        {
            // Stop depth sensor when the started depth sensor was another one.
            if (depthSensor != _depthSensor)
            {
                _depthSensor.Stop();
            }
        }
    }
}
