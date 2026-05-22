using System.Windows;
using System.Windows.Input;
using CommonClassesLib.Model;
using FlexiWallWPF.ViewModel;

namespace FlexiWallWPF.Windows
{
    /// <summary>
    /// Interaction logic for LogWindow.xaml
    /// </summary>
    public partial class LogWindow
    {
        public LogWindow()
        {
            InitializeComponent();
            DataContext = new LogViewModel(this);
            WindowState = WindowState.Minimized;
            Log.LogMessage("LogWindow created.");
        }

        private void MoveWindow(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
    }
}
