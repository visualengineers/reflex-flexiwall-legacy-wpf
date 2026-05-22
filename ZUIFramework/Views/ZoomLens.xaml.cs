using ZUIFramework.Model;

namespace ZUIFramework.Views
{
    /// <summary>
    /// Functionality, that can be used by applications to simulate a geometric zoom. 
    /// </summary>
    public partial class ZoomLens
    {
        /// <summary>
        /// Basic Constructor which injects a ViewModel from outside
        /// </summary>
        /// <param name="viewModel">The given ViewModel</param>
        public ZoomLens(IZUIService viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
