using FlexiWallWPF.Util;
using FlexiWallWPF.ViewModel;
using System;
using CommonClassesLib.Model;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    public class FlexiWallActionCommand : BaseCommand
    {
        #region Fields

        private readonly FlexiWallViewModel _dataCtx;
        private IFlexiWallAction _action;

        #endregion

        #region Constructor

        public FlexiWallActionCommand(FlexiWallViewModel owner)
        {
            _dataCtx = owner;
            CanBeExecuted = true;
        }

        #endregion

        #region Implementation of Command interface

        public override void Execute(object parameter)
        {
            if (parameter == null)
            {
                Log.LogCommandExecuteFailedNoParam(this);
                throw new ArgumentNullException("Cannot execute " + GetType().Name + ". No parameter provided.");
            }

            var param = parameter as FlexiWallActionArguments;

            if (param == null)
            {
                Log.LogCommandExecuteFailedNoParam(this);
                throw new ArgumentException("Cannot execute " + GetType().Name +
                                            ". Invalid parameter type. Provided param is of type: " +
                                            parameter.GetType() + ", expected paramerter type is: " +
                                            typeof (FlexiWallActionArguments).Name + ".");
            }

            if (param.State == FlexiWallActionState.Start)
            {
                _action = new ActionPropertiesViewModel(_dataCtx);
                _dataCtx.Actions.Add(_action as ActionPropertiesViewModel);

                if (param.Type == FlexiWallActionType.Push)
                    _action.StartPush(param.Position);

                if (param.Type == FlexiWallActionType.Pull)
                    _action.StartPull(param.Position);

                Log.LogCommandSucessfullyExecuted(this, param);
            }

            if (_action != null && param.State == FlexiWallActionState.Continue)
            {
                _action.ContinuePush(param.Position);
                _action.ContinuePull(param.Position);
                Log.LogCommandSucessfullyExecuted(this, param);
            }

            if (_action != null && param.State == FlexiWallActionState.Stop)
            {
                if (param.Type == FlexiWallActionType.Push)
                    _action.StopPush(param.Position);

                if (param.Type == FlexiWallActionType.Pull)
                    _action.StopPull(param.Position);

                _action = null;
                Log.LogCommandSucessfullyExecuted(this, param);
            }

        #endregion
        }
    }
}
