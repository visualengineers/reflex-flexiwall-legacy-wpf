using System;
using CommonClassesLib.Model;
using FlexiWallWPF.ViewModel;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    public class SwitchVisualizationCommand : BaseCommand
    {
        private readonly FlexiWallViewModel _vm;

        public SwitchVisualizationCommand(FlexiWallViewModel vm)
        {
            _vm = vm;
            CanBeExecuted = true;
        }

        public override void Execute(object parameter)
        {
            var param = parameter as string;

            if (string.IsNullOrEmpty(param))
            {
                Log.LogCommandExecuteFailedNoParam(this);
                return;
            }

            if (param.Equals("toggleDepth"))
            {
                _vm.ShowDepth = !_vm.ShowDepth;
                Log.LogCommandSucessfullyExecuted(this, param);
            }
            else
            {
                throw new NotImplementedException("Value " + param + " is not connected with an implemented action."); 
            }
        }
    }
}
