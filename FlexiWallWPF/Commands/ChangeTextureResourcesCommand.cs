using CommonClassesLib.Model;
using FlexiWallWPF.ViewModel;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    /// <summary>
    /// Command to cycle through the currently used texture resources (for displaying different use cases) in the application's <see>ITextureRepository
    ///     <cref>FlexiWallWPF.Model.ITextureRepository</cref>
    /// </see>.
    /// </summary>
    public class ChangeTextureResourcesCommand : BaseCommand
    {
        /// <summary>
        /// Viewmodel providing access to texture repository.
        /// </summary>
        private readonly FlexiWallViewModel _vm;

        /// <summary>
        /// Initialization. Enabling the Command and storing reference to Viewmodel containing references to the texture repository.
        /// </summary>
        /// <param name="vm">Viewmodel which provides access to current texture repository.</param>
        public ChangeTextureResourcesCommand(FlexiWallViewModel vm)
        {
            _vm = vm;
            CanBeExecuted = true;
        }

        /// <summary>
        /// Command to cycle through texture resources. Retrieves the index of the current texture resource and increments or decrements this index.
        /// If new index is larger than number of available texture resources, the first texture is selected.  In the other direction - 
        /// if the new index is smaller zero - the last texture resource in the repository is selected.
        /// Logs whether the execution of the command failed (due to wrong parameter) or was successful.
        /// </summary>
        /// <param name="parameter">String to determine which texture is selected: "inc" selects the next texture resource, "dec" selects the previous one.</param>
        public override void Execute(object parameter)
        {
            var param = parameter as string;

            if (string.IsNullOrEmpty(param))
            {
                Log.LogCommandExecuteFailedNoParam(this);
                return;
            }

            var idx = _vm.SelectedTextureIndex;
            var max = _vm.TextureRepository.Count;

            if (param.Equals("inc"))
            {
                idx = (idx > max - 2) ? 0 : idx + 1;
            }

            if (param.Equals("dec"))
            {
                idx = (idx < 1) ? max - 1 : idx - 1;
            }

            _vm.SelectedTextureIndex = idx;

            Log.LogCommandSucessfullyExecuted(this, param, "New Texture Index is:" + idx);
        }
    }
}
