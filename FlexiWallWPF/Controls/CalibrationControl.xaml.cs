using System.Windows.Input;
using FlexiWallWPF.Model;
using FlexiWallWPF.Util;
using FlexiWallWPF.ViewModel;

namespace FlexiWallWPF.Controls
{
    /// <summary>
    /// Interaktionslogik für CalibrationControl.xaml
    /// </summary>
    public partial class CalibrationControl
    {
        public CalibrationControl()
        {
            InitializeComponent();
        }

        private void UIElement_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            var vm = (FlexiWallViewModel)DataContext;
            if (vm.ProjectorCoordinates.Count >= CalibrationSolver.MinCoordPoints)
            {
                vm.ShowCalibration = false;
                vm.ShowDepth = false;
                vm.ShowVectorField = false;
                vm.Calibration.FindTransformation();
            }
            else
            {
                var position = e.GetPosition(this);
                //vm.KinectCoordinates.Add(vm.KinectVm);
                vm.ProjectorCoordinates.Add(new Point2D(position.X, position.Y));                
            }
        }
    }
}
