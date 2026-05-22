using System;
using LiveLoggingModule.Views;
using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.Unity;

namespace LiveLoggingModule
{
    public class LiveLoggingModule : IModule
    {
        private readonly IRegionManager _regionManager;

        private readonly IUnityContainer _container;

        public LiveLoggingModule(IRegionManager regionManager, IUnityContainer container)
        {
            if (regionManager == null)
                throw new ArgumentNullException("RegionManager");
            if (container == null)
                throw new ArgumentNullException("Container");

            _regionManager = regionManager;
            _container = container;
        }

        public void Initialize()
        {
            // Register View in the live logging view.
            _regionManager.RegisterViewWithRegion("LivieLoggingView",
                                                       () => _container.Resolve<LiveLoggingView>());
        }
    }
}
