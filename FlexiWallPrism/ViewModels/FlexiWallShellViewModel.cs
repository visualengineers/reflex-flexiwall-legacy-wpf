using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Mvvm;

namespace FlexiWallPrism.ViewModels
{
    public class FlexiWallShellViewModel : BindableBase
    {
        #region Properties

        public DelegateCommand<object> ExitCmd { get; private set; }

        #endregion

        #region Constructor

        public FlexiWallShellViewModel()
        {
            ExitCmd = new DelegateCommand<object>(AppExit, CanAppExit);
        }

        #endregion


        #region Methods

        /// <summary>
        /// @todo Refactoring to AppVm (or similar)
        /// </summary>
        /// <param name="commandArg"></param>
        private void AppExit(object commandArg)
        {
        }

        /// <summary>
        /// @todo Refactoring to AppVm (or similar)
        /// </summary>
        /// <param name="commandArg"></param>
        private bool CanAppExit(object commandArg)
        {
            return true;
        }

        #endregion
    }
}
