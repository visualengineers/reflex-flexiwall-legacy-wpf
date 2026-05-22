using CommonClassesLib.Model;
using FlexiWallWPF.ViewModel;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    public class DeleteActionCommand : BaseCommand
    {
        #region Fields

        private readonly FlexiWallViewModel _vm;

        #endregion

        #region Constructor

        public DeleteActionCommand(FlexiWallViewModel vm)
        {
            _vm = vm;
            CanBeExecuted = true;
        }

        #endregion

        #region Implementation of ICommand Members

        public override void Execute(object parameter)
        {
            var param = parameter as ActionPropertiesViewModel;

            if (param == null)
            {
                Log.LogCommandExecuteFailedNoParam(this);
                return;
            }

            _vm.Actions.Remove(param);
            Log.LogCommandSucessfullyExecuted(this, param);
        }

        #endregion
    }
}
