using DepthSensorModule.Interface;
using DepthSensorModule.Interface.Models;
using DepthSensorModule.Kinect2.Models;
using DepthSensorModule.Kinect2.Views;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.Unity;
using System;

namespace DepthSensorModule.Kinect2
{
    /// <summary>
    /// Depth sensor module for a Kinect v2.
    /// </summary>
    public class Kinect2Module : IDepthSensorModule
    {
        private readonly IRegionManager _regionManager;

        private readonly IUnityContainer _container;


        public Kinect2Module(IRegionManager regionManager, IUnityContainer container)
	    {
            if (regionManager == null)  throw new ArgumentNullException("regionManager");
            if (container == null)      throw new ArgumentNullException("container");
          
            _regionManager = regionManager;
            _container = container;
	    }

        public void Initialize()
        {
            // Create and register an instance of a kinect v2 sensor.
            _container.RegisterInstance<IKinect2Sensor>(new Kinect2Sensor());

            // Register controller button view in the region of the corresponding button.
            // The name of the region is a concatenation of the module name and "ControllerButtonRegion".
            _regionManager.RegisterViewWithRegion("Kinect2ModuleControllerButtonRegion",
                                                       () => _container.Resolve<Kinect2ControllerButtonView>());

            // Register properties view in the summary properties region.
            _regionManager.RegisterViewWithRegion(DepthSensorRegionNames.DepthSensorPropertyRegion,
                                                       () => _container.Resolve<Kinect2PropertiesView>());
        }
    }
}