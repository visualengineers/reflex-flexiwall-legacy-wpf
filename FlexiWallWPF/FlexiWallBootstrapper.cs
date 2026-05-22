using Microsoft.Practices.Prism.UnityExtensions;
using System.Windows;

using FlexiWallWPF.Windows;
using Microsoft.Practices.Prism.Modularity;
using ZUIFramework.ViewModels;
using Microsoft.Practices.Unity;
using FlexiWallWPF.ViewModel;
using Microsoft.Practices.Prism.PubSubEvents;
using ZUIFramework.Model;
using DepthSensorModule.Summary;
using DepthSensorModule.Kinect2;
using DepthSensorModule.OriginalKinect;

namespace FlexiWallWPF
{
    class FlexiWallBootstrapper : UnityBootstrapper
    {
        private Window _mainAppWindow;
        private Window _logWindow;

        protected override void ConfigureContainer()
        {
            _logWindow = new LogWindow();
            
            Container.RegisterInstance(new LogViewModel(_logWindow));

            Container.RegisterType<IFlexiWallApplicationActions, FlexiWallViewModel>();
            Container.RegisterType<Window, MainWindowStackedTextures>();

            //Share same ZUIViewModel between Modules
            Container.RegisterInstance<IEventAggregator>(new EventAggregator());
            Container.RegisterInstance<IZUIService>(new ZUIViewModel(Container.Resolve<IEventAggregator>()));
            base.ConfigureContainer();


        }
        protected override DependencyObject CreateShell()
        {
            _mainAppWindow = Container.Resolve<Window>();

            return _mainAppWindow;
        }

        protected override void InitializeShell()
        {
            base.InitializeShell();

            Application.Current.MainWindow = (Window)Shell;
            if (Application.Current.MainWindow != null) 
                Application.Current.MainWindow.Show();
        }

        protected override void ConfigureModuleCatalog()
        {
            base.ConfigureModuleCatalog();

            var catalog = (ModuleCatalog)ModuleCatalog;
            catalog.AddModule(typeof(ZUIFramework.ZUIModule));

            // depth sensor modules
            catalog.AddModule(
                new ModuleInfo
                {
                    ModuleName = "DepthSensorSummaryModule",
                    ModuleType = typeof(DepthSensorSummaryModule).AssemblyQualifiedName,
                    InitializationMode = InitializationMode.WhenAvailable
                });

            catalog.AddModule(
                new ModuleInfo
                {
                    ModuleName = "Kinect2Module",
                    ModuleType = typeof(Kinect2Module).AssemblyQualifiedName,
                    InitializationMode = InitializationMode.OnDemand
                });
            catalog.AddModule(
                new ModuleInfo
                {
                    ModuleName = "OriginalKinectModule",
                    ModuleType = typeof(OriginalKinectModule).AssemblyQualifiedName,
                    InitializationMode = InitializationMode.OnDemand
                });
        }
    }
}
