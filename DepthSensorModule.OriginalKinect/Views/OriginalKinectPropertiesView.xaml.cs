using DepthSensorModule.OriginalKinect.ViewModels;

namespace DepthSensorModule.OriginalKinect.Views
{
    /// <summary>
    /// Interaction logic for OriginalKinectPropertiesView.xaml
    /// This view is registered in the depth sensor properties region inside of the summary view.
    /// </summary>
    public partial class OriginalKinectPropertiesView
    {
        public OriginalKinectPropertiesView(OriginalKinectPropertiesViewModel viewModel)
        {
            InitializeComponent();

            DataContext = viewModel;
        }
    }
}
