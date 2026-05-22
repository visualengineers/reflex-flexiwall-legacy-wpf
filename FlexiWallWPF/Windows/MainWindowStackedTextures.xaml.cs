using System.Windows;
using System.Windows.Input;
using CommonClassesLib.Model;
using FlexiWallWPF.Commands;
using FlexiWallWPF.Util;
using FlexiWallWPF.ViewModel;

namespace FlexiWallWPF.Windows

{
    /// <summary>
    /// Interaction logic for MainWindowStackedTextures.xaml
    /// </summary>
    public partial class MainWindowStackedTextures
    {
        #region Fields

        private readonly IFlexiWallApplicationActions _dataContext;

        #endregion

        public MainWindowStackedTextures(IFlexiWallApplicationActions vm)
        {
            InitializeComponent();

            _dataContext = vm;
            DataContext = _dataContext;

            // dxview11.Renderer = new SharpDXFiles.Scene(_dataContext.KinectVm) { Renderer = new D3D11() };

            Log.LogMessage("Application Initialized");

            Closing += delegate { ((FlexiWallViewModel)DataContext).SaveSettingsCmd.Execute("Save"); };

            Closed += delegate { Application.Current.Shutdown(); };
        }

        #region UI-Events
        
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

        #endregion

        private void MoveWindow(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
    }
}
