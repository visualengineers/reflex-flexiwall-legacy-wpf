using DepthSensorModule.Kinect2.ViewModels;

namespace DepthSensorModule.Kinect2.Views
{
    /// <summary>
    /// Interaction logic for Kinect2ControllerButtonView.xaml
    /// This view is registered in the button region of the Kinect v2 module button
    /// inside of the summary view.
    /// </summary>
    public partial class Kinect2ControllerButtonView
    {
        public Kinect2ControllerButtonView(Kinect2ControllerButtonViewModel viewModel)
        {
            InitializeComponent();

            DataContext = viewModel;
        }
    }
}
