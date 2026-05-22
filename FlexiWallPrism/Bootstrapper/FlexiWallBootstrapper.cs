using System.Windows;
using FlexiWallPrism.Views;
using Microsoft.Practices.Prism.Logging;
using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.UnityExtensions;
using Microsoft.Practices.ServiceLocation;
using Microsoft.Practices.Unity;
using ModuleTracking;
using ModuleTracking.Util;

namespace FlexiWallPrism.Bootstrapper
{
    public class FlexiWallBootstrapper : UnityBootstrapper
    {
        /// <summary>
        /// special logger for logging initialization events.
        /// </summary>
        private readonly ILoggerFacade _logger = new NLogFacade();

        /// <summary>
        /// Creates a new Instance of <see cref="DependencyObject"/> and returns this instance.
        /// </summary>
        /// <remarks>
        /// If the returned instance is a <see cref="DependencyObject"/>, the
        /// <see cref="Bootstrapper"/> will attach the default <seealso cref="Microsoft.Practices.Prism.Regions.IRegionManager"/> of
        /// the application in its <see cref="Microsoft.Practices.Prism.Regions.RegionManager.RegionManagerProperty"/> attached property
        /// in order to be able to add regions by using the <seealso cref="Microsoft.Practices.Prism.Regions.RegionManager.RegionNameProperty"/>
        /// attached property from XAML.
        /// </remarks>
        /// <returns></returns>
        protected override DependencyObject CreateShell()
        {
            return ServiceLocator.Current.GetInstance<FlexiWallShell>();
        }

        /// <summary>
        /// Initializes the shell.
        /// </summary>
        /// <remarks>
        /// The base implementation ensures the shell is composed in the container.
        /// </remarks>
        protected override void InitializeShell()
        {
            base.InitializeShell();

            Application.Current.MainWindow = (Window) Shell;
            Application.Current.MainWindow?.Show();
        }

        /// <summary>
        /// Create the <see cref="ILoggerFacade"/> used by the bootstrapper.
        /// Because the Shell is displayed after most of the interesting boostrapper work has been performed,
        /// we use a special logger class to hold on to early log entries and display them 
        /// after the UI is visible.
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        /// The base implementation returns a new TextLogger.
        /// </remarks>
        protected override ILoggerFacade CreateLogger()
        {
            return _logger;
        }

        /// <summary>
        /// Configures the <see cref="IUnityContainer"/>. May be overwritten in a derived class to add specific
        /// type mappings required by the application.
        /// </summary>
        protected override void ConfigureContainer()
        {
            base.ConfigureContainer();

            RegisterTypeIfMissing(typeof(IModuleTracker), typeof(ModuleTracker), true);

            Container.RegisterInstance(_logger);
        }

        /// <summary>
        /// Creates and returns a new ModuleCatalog of type <see cref="AggregateModuleCatalog"/> (used to aggregate modules from different sources). 
        /// </summary>
        /// <returns></returns>
        protected override IModuleCatalog CreateModuleCatalog()
        {
            return new AggregateModuleCatalog();
        }

        /// <summary>
        /// Loads modules configured in the config and adds them to the current module catalogue.
        /// </summary>
        protected override void ConfigureModuleCatalog()
        {
            //// Module A is defined in the code.
            //var k2Module = typeof(Kinect2Module);
            //ModuleCatalog.AddModule(new ModuleInfo(k2Module.Name, k2Module.AssemblyQualifiedName));

            // specify modules in config
            var configCat = new ConfigurationModuleCatalog();
            ((AggregateModuleCatalog) ModuleCatalog).AddCatalog(configCat);
        }
    }
}
