using CommonClassesLib.Model;
using FlexiWallWPF.ViewModel;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    public class LockSelectionCommand : BaseCommand
    {
        private readonly ActionPropertiesViewModel _vm;

        public LockSelectionCommand(ActionPropertiesViewModel vm)
        {
            _vm = vm;
            CanBeExecuted = true;
        }

        public override void Execute(object parameter)
        {
            _vm.IsSelectionLocked = !_vm.IsSelectionLocked;
            Log.LogCommandSucessfullyExecuted(this, null, "New value for IsSelectionLocked is: " + _vm.IsSelectionLocked);
        }
    }
}
