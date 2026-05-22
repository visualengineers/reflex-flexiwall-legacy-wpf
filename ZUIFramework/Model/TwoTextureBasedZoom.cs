using Microsoft.Practices.Prism.Mvvm;
using System.Windows.Media.Imaging;

namespace ZUIFramework.Model
{

    /// <summary>
    /// Contains 2 Bitmap images, which can be used for the Zoom based on two textures
    /// </summary>
    class TwoTextureBasedZoom: BindableBase
    {
        /// <summary>
        /// First image
        /// </summary>
        public BitmapImage _firstImage;

        /// <summary>
        /// Second Image
        /// </summary>
        public BitmapImage _lastImage;

        /// <summary>
        /// Gets or sets the first image
        /// </summary>
        public BitmapImage firstImage
        {
            get
            {
                return _firstImage;
            }
            set
            {
                _firstImage = value;
            }
        }

        /// <summary>
        /// Gets or sets the second image
        /// </summary>
        public BitmapImage lastImage
        {
            get
            {
                return _lastImage;
            }
            set
            {
                _lastImage = value;
            }
        }


        /// <summary>
        /// Start the simulation. 
        /// </summary>
        public void startSimulation()
        {
            OnPropertyChanged("firstImage");
            OnPropertyChanged("lastImage");
        }
    }
}
