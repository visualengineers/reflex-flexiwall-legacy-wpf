using System.Windows;
using System.Windows.Media;
using UtilityLibrary.ViewModel;
using Microsoft.Practices.Prism.PubSubEvents;
using ZUIFramework.Model;

namespace ZUIFramework.ViewModels
{
    /// <summary>
    /// Implements IZUIService interact with FlexiWall-Project
    /// </summary>
    public class ZUIViewModel: BaseViewModel, IZUIService
    {
        /// <summary>
        /// EventAggregator: react to events from FlexiWall-Framework
        /// </summary>
        private IEventAggregator _aggregator;

        /// <summary>
        /// Zoomable Image
        /// </summary>
        private ImageSource _image;

        /// <summary>
        /// Hold Information about whether showing Depthimage
        /// </summary>
        private bool _showDepth;

        /// <summary>
        /// Hold Information about the current ActionPoint
        /// </summary>
        private ActionPoint _action;

        /// <summary>
        /// Gets or sets the _showDepth variable
        /// </summary>
        public bool ShowDepth
        {
            get { return _showDepth; }
            set
            {
                _showDepth = value;
                OnPropertyChanged("ShowDepth");
            }
        }

        /// <summary>
        /// Gets or sets the _image variable
        /// </summary>
        public ImageSource Image
        {
            get { return _image; }
            set
            {
                _image = value;
                OnPropertyChanged("Image");
            }
        }

        /// <summary>
        /// Gets or sets the current ActionPoint and notify needed Properties to be changed
        /// </summary>
        public ActionPoint Action
        {
            get { return _action; }

            set {
                _action = value;
                OnPropertyChanged("CenterPoint");
                OnPropertyChanged("CenterOffset");
                OnPropertyChanged("Diameter");
                OnPropertyChanged("ColorIntensity");
                OnPropertyChanged("Depth");
                OnPropertyChanged("TransformCenterPoint");
            }
        }

        /// <summary>
        /// Gets the Center position of the current ActionPoint
        /// </summary>
        public Point CenterPoint
        {
            get { return Action.CenterPoint; }
        }

        /// <summary>
        /// Gets the Center offset of the current ActionPoint
        /// </summary>
        public double CenterOffset
        {
            get { return Action.CenterOffset; }
        }

        /// <summary>
        /// Gets the Center offset of the current ActionPoint
        /// </summary>
        public double Diameter
        {
            get { return Action.Diameter; }
        }

        /// <summary>
        /// Gets the Greyscale color of the Center of the ActionPoint
        /// </summary>
        public Color ColorIntensity
        {
            get { return Action.ColorIntensity; }
        }

        /// <summary>
        /// Gets the Transformationvector of the ActionPoint
        /// </summary>
        public Point TransformCenterPoint
        {
            get { return CenterPoint - new Vector(0.5*Image.Width, 0.5*Image.Height); }
        }

        /// <summary>
        /// Constructor, which provide base Initialization and Eventmethods to fetch Data from FlexiWall-Project
        /// </summary>
        /// <param name="aggregator">Inject EventAggregator from outside which is used to react to events from outside</param>
        public ZUIViewModel(IEventAggregator aggregator)
        {
            this._aggregator = aggregator;
            _action = new ActionPoint();

            aggregator.GetEvent<PubSubEvent<ImageSource>>().Subscribe(this.ReceiveImage);
            aggregator.GetEvent<PubSubEvent<bool>>().Subscribe(this.ReceiveShowDepth);
            aggregator.GetEvent<PubSubEvent<ActionPoint>>().Subscribe(this.ReceiveActionPoint);
        }

        /// <summary>
        /// receive the current ActionPoint from outside and set it to the classproperty
        /// </summary>
        /// <param name="actionPoint">the given ActionPoint</param>
        private void ReceiveActionPoint(ActionPoint actionPoint)
        {
            Action = actionPoint;
        }

        /// <summary>
        /// receive a boolean, which decides whether to show the Depthimage on the screen, instead of the zoomable Data
        /// </summary>
        /// <param name="showDepth"></param>
        private void ReceiveShowDepth(bool showDepth)
        {
            ShowDepth = showDepth;
        }

        /// <summary>
        /// receive the Zoomable Data
        /// </summary>
        /// <param name="image">Zoomable Data represent as ImageSource</param>
        private void ReceiveImage(ImageSource image)
        {
            Image = image;
        }
    }
}
