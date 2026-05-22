using FlexiWallWPF.ViewModel;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    /// <summary>
    /// 
    /// </summary>
    public class ClearLogCommand : BaseCommand
    {
        private readonly LogViewModel _vm;

        public ClearLogCommand(LogViewModel vm)
        {
            _vm = vm;
            CanBeExecuted = true;
        }

        public override void Execute(object parameter)
        {
            _vm.LogEntries.Clear();
        }
    }
}
