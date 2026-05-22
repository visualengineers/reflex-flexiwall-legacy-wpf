using System;
using System.Windows;
using CommonClassesLib.Model;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    public class LogWindowCommand : BaseCommand
    {
        private readonly Window _wnd;

        public LogWindowCommand(Window window)
        {
            _wnd = window;
            CanBeExecuted = true;
        }

        public override void Execute(object parameter)
        {
            var s = parameter as string;

            if (string.IsNullOrWhiteSpace(s))
            {
                Log.LogCommandExecuteFailedNoParam(this);
                return;
            }

            if (s.Equals("ToggleVisibility"))
            {


                if (_wnd.WindowState != WindowState.Minimized)
                {
                    _wnd.Hide();
                    _wnd.WindowState = WindowState.Minimized;
                }
                else
                {
                    _wnd.WindowState = WindowState.Normal;
                    _wnd.Show();
                }

                Log.LogCommandSucessfullyExecuted(this, s);
                return;
            }

            throw new NotImplementedException("Value " + s + " is not connected with an implemented action."); 
        }
    }
}
