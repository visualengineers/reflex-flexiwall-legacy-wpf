using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Mvvm;
using Microsoft.Practices.ServiceLocation;
using ModuleTracking;

namespace FlexiWallPrism.ViewModels
{
    public class DepthSensorModulesViewModel : BindableBase
    {
        #region Fields

        private bool _isLoaded;

        #endregion

        #region Properties

        public DelegateCommand LoadCmd { get; private set; }

        #endregion

        #region Constructor

        public DepthSensorModulesViewModel()
        {
            LoadCmd = new DelegateCommand(Load, CanLoad);
        }

        #endregion


        #region Methods

        private bool CanLoad()
        {
            return !_isLoaded;
        }

        private void Load()
        {
            var moduleMgr = ServiceLocator.Current.GetInstance<IModuleManager>();

            moduleMgr.LoadModule(WellKnownModuleNames.SensorSummary);
        }

        #endregion
    }
}
