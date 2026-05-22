using System.Collections.ObjectModel;
using System.Windows.Threading;
using LiveLoggingModule.Model;
using Microsoft.Practices.Prism.Mvvm;
using NLog;

namespace LiveLoggingModule
{


    public class LiveLoggingViewModel : BindableBase
    {
        #region Fields

        private static readonly MemoryEventTarget LogTarget = new MemoryEventTarget();

        #endregion

        #region Properties

        public ObservableCollection<LogEventInfo> LogCollection { get; private set; }

        #endregion

        #region Constructor

        public LiveLoggingViewModel()
        {
            LogTarget.EventReceived += OnLogEventReceived;
            NLog.Config.SimpleConfigurator.ConfigureForTargetLogging(LogTarget, LogLevel.Off);

        }

        #endregion

        #region Methods

        private void OnLogEventReceived(LogEventInfo obj)
        {
            Dispatcher.CurrentDispatcher.Invoke(() =>
            {
                LogCollection.Add(obj);
            });
        }

        #endregion
    }
}
