using DepthSensorModule.Kinect2.ViewModels;

namespace DepthSensorModule.Kinect2.Views
{
    /// <summary>
    /// Interaction logic for Kinect2PropertiesViewxaml.xaml
    /// This view is registered in the depth sensor properties region inside of the summary view.
    /// </summary>
    public partial class Kinect2PropertiesView 
    {
        public Kinect2PropertiesView(Kinect2PropertiesViewModel viewModel)
        {
            InitializeComponent();

            DataContext = viewModel;
        }
    }
}
