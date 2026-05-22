using DepthSensorModule.Summary.ViewModels;

namespace DepthSensorModule.Summary.Views
{
    /// <summary>
    /// Interaction logic for DepthSensorSummaryView.xaml
    /// This view is registered in the summary region.
    /// </summary>
    public partial class DepthSensorSummaryView
    {
        public DepthSensorSummaryView(DepthSensorSummaryViewModel viewModel)
        {
            InitializeComponent();

            DataContext = viewModel;
        }
    }
}
