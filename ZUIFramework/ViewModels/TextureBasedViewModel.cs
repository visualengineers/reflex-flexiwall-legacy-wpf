using System;

using Microsoft.Practices.Prism.Mvvm;
using System.Windows.Input;
using Microsoft.Practices.Prism.Commands;
using Microsoft.Win32;
using ZUIFramework.Model;
using System.Windows.Media.Imaging;
using System.Windows;

namespace ZUIFramework.ViewModels
{
    /// <summary>
    /// ViewModel that is Binded to the View to simulate a zoom based on two textures
    /// </summary>
    class TextureBasedViewModel : BindableBase
    {
        /// <summary>
        /// Command bind to the View to load first image
        /// </summary>
        public ICommand loadFirstImageCmd { get; private set; }
        /// <summary>
        /// Command bind to the View to load second image
        /// </summary>
        public ICommand loadLastImageCmd { get; private set; }
        /// <summary>
        /// Command bind to the View to start the simulation
        /// </summary>
        public ICommand start { get; private set; }
        /// <summary>
        /// Command bind to the View to load first image
        /// </summary>
        public ICommand MouseEnterCmd { get; private set; }

        /// <summary>
        /// Gets or sets the MousePosition
        /// </summary>
        public Point mousePosition { get; private set; }

        /// <summary>
        /// deside, whether simulation can be started. If two textures are loaded, simulation can start
        /// </summary>
        public bool canStart { get; private set; }

        /// <summary>
        /// Hold the two textures for the Zoom Effect
        /// </summary>
        public TwoTextureBasedZoom textureBased { get; set; }


        /// <summary>
        /// Basic Constructor initilize objects and commands
        /// </summary>
        public TextureBasedViewModel()
        {
            mousePosition = new Point(10, 10);

            loadFirstImageCmd = new DelegateCommand(loadFirstImage);
            loadLastImageCmd = new DelegateCommand(loadLastImage);
            start = new DelegateCommand(startSimulation);
            MouseEnterCmd = new DelegateCommand(mouseEnter);
            textureBased = new TwoTextureBasedZoom();
        }


        /// <summary>
        /// Set the MousePosition Property
        /// </summary>
        private void mouseEnter()
        {
            mousePosition = new Point(mousePosition.X + 10, mousePosition.Y + 10);
        }

        /// <summary>
        /// show the Zoomsimulation based on two textures
        /// </summary>
        private void startSimulation()
        {
            textureBased.startSimulation();
        }

        /// <summary>
        /// load the first image
        /// </summary>
        public void loadFirstImage()
        {
            var op = new OpenFileDialog();
            op.Title = "Wählen sie eine Textur aus";
            op.Filter = "All supported graphics|*.jpg;*.jpeg;*.png|" +
            "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
            "Portable Network Graphic (*.png)|*.png";

            if(op.ShowDialog() == true)
            {
                textureBased.firstImage = new BitmapImage(new Uri(op.FileName));
            }

            if (textureBased.firstImage != null && textureBased.lastImage != null)
            {
                canStart = true;
                OnPropertyChanged("canStart");
            }
        }

        /// <summary>
        /// load the second image
        /// </summary>
        public void loadLastImage()
        {
            var op = new OpenFileDialog();
            op.Title = "Wählen sie eine Textur aus";
            op.Filter = "All supported graphics|*.jpg;*.jpeg;*.png|" +
            "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
            "Portable Network Graphic (*.png)|*.png";

            if (op.ShowDialog() == true)
            {
                textureBased.lastImage = new BitmapImage(new Uri(op.FileName));
            }

            if (textureBased.firstImage != null && textureBased.lastImage != null)
            {
                canStart = true;
                OnPropertyChanged("canStart");
            }
        }
    }
}
