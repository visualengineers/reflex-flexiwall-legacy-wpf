using FlexiWallWPF.Commands;
using FlexiWallWPF.Util;
using FlexiWallWPF.ViewModel;
using System.Windows;
using System.Windows.Input;

namespace FlexiWallWPF.Windows
{
    /// <summary>
    /// Interaction logic for ZUITestWindow.xaml
    /// </summary>
    public partial class ZUITestWindow
    {

        private readonly FlexiWallViewModel _dataContext;

        public ZUITestWindow(IFlexiWallApplicationActions vm)
        {
            InitializeComponent();
            _dataContext = (FlexiWallViewModel)vm;
            DataContext = vm;
        }

        private void StartPushing(object sender, MouseButtonEventArgs e)
        {
            var args = new FlexiWallActionArguments
            {
                Position = e.GetPosition(sender as IInputElement),
                State = FlexiWallActionState.Start,
                Type = FlexiWallActionType.Push
            };
            _dataContext.ActionCmd.Execute(args);
        }

        private void EndPushing(object sender, MouseButtonEventArgs e)
        {
            var args = new FlexiWallActionArguments
            {
                Position = e.GetPosition(sender as IInputElement),
                State = FlexiWallActionState.Stop,
                Type = FlexiWallActionType.Push
            };
            _dataContext.ActionCmd.Execute(args);
        }

        private void StartPulling(object sender, MouseButtonEventArgs e)
        {
            var args = new FlexiWallActionArguments
            {
                Position = e.GetPosition(sender as IInputElement),
                State = FlexiWallActionState.Start,
                Type = FlexiWallActionType.Pull
            };
            _dataContext.ActionCmd.Execute(args);
        }

        private void EndPulling(object sender, MouseButtonEventArgs e)
        {
            var args = new FlexiWallActionArguments
            {
                Position = e.GetPosition(sender as IInputElement),
                State = FlexiWallActionState.Stop,
                Type = FlexiWallActionType.Pull
            };
            _dataContext.ActionCmd.Execute(args);
        }

        private void MoveOnCanvas(object sender, MouseEventArgs e)
        {
            var args = new FlexiWallActionArguments
            {
                Position = e.GetPosition(sender as IInputElement),
                State = FlexiWallActionState.Continue,
                Type = FlexiWallActionType.PushOrPull
            };
            _dataContext.ActionCmd.Execute(args);
        }

        private void MoveWindow(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
    }
}
