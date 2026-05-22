using DepthSensorModule.Interface;
using DepthSensorModule.Interface.Models;
using DepthSensorModule.OriginalKinect.Models;
using DepthSensorModule.OriginalKinect.Views;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.Unity;
using System;

namespace DepthSensorModule.OriginalKinect
{
    /// <summary>
    /// Depth sensor module for a Kinect v1.
    /// </summary>
    public class OriginalKinectModule : IDepthSensorModule
    {
        private readonly IRegionManager _regionManager;

        private readonly IUnityContainer _container;


        public OriginalKinectModule(IRegionManager regionManager, IUnityContainer container)
        {
            if (regionManager == null)  throw new ArgumentNullException("regionManager");
            if (container == null)      throw new ArgumentNullException("container");
          
            _regionManager = regionManager;
            _container = container;
        }

        public void Initialize()
        {
            // Create and register an instance of a kinect v1 sensor.
            _container.RegisterInstance<IOriginalKinectSensor>(new OriginalKinectSensor());

            // Register controller button view in the region of the corresponding button.
            // The name of the region is a concatenation of the module name and "ControllerButtonRegion".
            _regionManager.RegisterViewWithRegion("OriginalKinectModuleControllerButtonRegion",
                                                       () => _container.Resolve<OriginalKinectControllerButtonView>());

            // Register properties view in the summary properties region.
            _regionManager.RegisterViewWithRegion(DepthSensorRegionNames.DepthSensorPropertyRegion,
                                                       () => _container.Resolve<OriginalKinectPropertiesView>());
        }
    }
}