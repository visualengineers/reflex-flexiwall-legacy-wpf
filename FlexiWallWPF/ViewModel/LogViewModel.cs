using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CommonClassesLib.Event;
using CommonClassesLib.Model;
using FlexiWallWPF.Commands;
using UtilityLibrary.EnumUtilities;
using UtilityLibrary.Reflection;
using UtilityLibrary.ViewModel;

namespace FlexiWallWPF.ViewModel
{
    public class LogViewModel : BaseViewModel
    {
        private static readonly string NoFilter = "None";

        private string _selectedFilter = NoFilter;

        public List<string> Filters { get; set; }

        public string SelectedFilter
        {
            get { return _selectedFilter; }
            set
            {
                if (_selectedFilter == value)
                    return;

                _selectedFilter = value;
                OnPropertyChanged(this.GetMemberName(vm => vm.SelectedFilter));
                ApplyFilter();
            }
        }

        public ObservableCollection<LogEntry> LogEntries { get; private set; }

        public ObservableCollection<LogEntry> FilteredLogEntries { get; private set; }

        public LogWindowCommand LogWindowCmd { get; private set; }

        public ClearLogCommand ClearLogCmd { get; private set; }

        public SaveLogCommand SaveLogCmd { get; private set; }

        public LogViewModel(Window logWindow)
        {
            LogEntries = new ObservableCollection<LogEntry>();
            FilteredLogEntries = new ObservableCollection<LogEntry>();
            
            Filters = new List<string> { NoFilter };
            StringEnum.GetStringValues(typeof (LoggingLevel)).ToList().ForEach(i => Filters.Add(i));
            SelectedFilter = Filters[0];

            Log.Instance.LogUpdated += UpdateLogEntries;
            LogWindowCmd = new LogWindowCommand(logWindow);
            ClearLogCmd = new ClearLogCommand(this);
            SaveLogCmd = new SaveLogCommand();
        }

        private void UpdateLogEntries(object sender, LogUpdatedEventArgs e)
        {
            LogEntries.Add(e.Entry);
            if (_selectedFilter == NoFilter || e.Entry.Level == (LoggingLevel)StringEnum.Parse(typeof(LoggingLevel), _selectedFilter))
                FilteredLogEntries.Add(e.Entry);
        }

        private void ApplyFilter()
        {
            FilteredLogEntries.Clear();
            if (_selectedFilter == NoFilter)
            {
                LogEntries.ToList().ForEach(e => FilteredLogEntries.Add(e));
            }
            else
            {
                var filterLvl = (LoggingLevel) StringEnum.Parse(typeof (LoggingLevel), _selectedFilter);
                LogEntries.ToList().ForEach(e =>
                {
                    if (e.Level == filterLvl)
                        FilteredLogEntries.Add(e);
                });
            }

            OnPropertyChanged(this.GetMemberName(vm => vm.FilteredLogEntries));
        }
    }
}
