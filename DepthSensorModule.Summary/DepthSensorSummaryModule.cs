using DepthSensorModule.Interface;
using DepthSensorModule.Summary.Views;
using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.Unity;
using System;

namespace DepthSensorModule.Summary
{
    /// <summary>
    /// Summary module for all depth sensor modules.
    /// </summary>
    [Module(ModuleName = "DepthSensorSummaryModule")]
    public class DepthSensorSummaryModule : IModule
    {
        private readonly IRegionManager _regionManager;

        private readonly IUnityContainer _container;

        public DepthSensorSummaryModule(IRegionManager regionManager, IUnityContainer container)
	    {
            if (regionManager == null)  throw new ArgumentNullException("regionManager");
            if (container == null)      throw new ArgumentNullException("container");

            _regionManager = regionManager;
            _container = container;
	    }

        public void Initialize()
        {
            // Register DepthSensorSummaryView in the depth sensor summary region.
            _regionManager.RegisterViewWithRegion(DepthSensorRegionNames.DepthSensorSummaryRegion,
                                                       () => _container.Resolve<DepthSensorSummaryView>());
        }
    }
}
