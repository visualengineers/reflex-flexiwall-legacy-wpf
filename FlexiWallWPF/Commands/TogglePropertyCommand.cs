using System;
using CommonClassesLib.Model;
using UtilityLibrary.Commands;
using UtilityLibrary.ViewModel;

namespace FlexiWallWPF.Commands
{
    public class TogglePropertyCommand : BaseCommand
    {
        private readonly BaseViewModel _vm;

        public TogglePropertyCommand(BaseViewModel vm)
        {
            _vm = vm;
            CanBeExecuted = true;
        }

        public override void Execute(object parameter)
        {
            //TODO: use Reflection to retrieve Properties from Name (extend UtilityLibrary.ReflectionUtility --> GetMember)
            var param = parameter as string;

            if (string.IsNullOrWhiteSpace(param))
            {
                Log.LogCommandExecuteFailedNoParam(this);
                return;
            }

            var pi =_vm.GetType().GetProperty(param);
            if (pi == null || pi.PropertyType != typeof (bool))
            {
                throw new NotImplementedException(GetType().FullName + " can only be used to toggle boolean values as parameters.");
            }

            pi.SetValue(_vm, !(bool)pi.GetValue(_vm, null), null);

            Log.LogCommandSucessfullyExecuted(this, param, "New value for " + pi.Name + " is: " + pi.GetValue(_vm, null));
        }
    }
}
