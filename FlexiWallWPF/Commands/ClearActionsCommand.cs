using CommonClassesLib.Model;
using FlexiWallWPF.ViewModel;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    /// <summary>
    /// Clears the list of simluated actions (touch, prsurre, ...) on the canvas representing the flexible surface..
    /// </summary>
    public class ClearActionsCommand : BaseCommand
    {
        #region Fields
        /// <summary>
        /// ViewModel conatining the list of simulated actions.
        /// </summary>
        private readonly FlexiWallViewModel _vm;

        #endregion

        #region Constructor

        /// <summary>
        /// Intiliazes and enables the command, stores reference to ViewModel.
        /// </summary>
        /// <param name="vm"></param>
        public ClearActionsCommand(FlexiWallViewModel vm)
        {
            _vm = vm;
            CanBeExecuted = true;
        }

        #endregion

        #region Implementation of ICommand Members

        /// <summary>
        /// Simply clears the list of actions in the associated ViewModel and logs the execution of the command.
        /// </summary>
        /// <param name="parameter">Not used.</param>
        public override void Execute(object parameter)
        {
            _vm.Actions.Clear();
            Log.LogCommandSucessfullyExecuted(this);
        }

        #endregion
    }
}
