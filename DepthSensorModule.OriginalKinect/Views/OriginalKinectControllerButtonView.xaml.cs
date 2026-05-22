using DepthSensorModule.OriginalKinect.ViewModels;

namespace DepthSensorModule.OriginalKinect.Views
{
    /// <summary>
    /// Interaction logic for OriginalKinectControllerButtonView.xaml
    /// This view is registered in the button region of the Kinect v1 module button
    /// inside of the summary view.
    /// </summary>
    public partial class OriginalKinectControllerButtonView
    {
        public OriginalKinectControllerButtonView(OriginalKinectControllerButtonViewModel viewModel)
        {
            InitializeComponent();

            DataContext = viewModel;
        }
    }
}
