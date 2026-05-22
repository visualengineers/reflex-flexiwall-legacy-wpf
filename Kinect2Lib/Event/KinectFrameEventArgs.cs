using System;
using System.Windows.Media;
using KinectLib.Model;

namespace KinectLib.Event
{
    public class KinectFrameEventArgs : EventArgs
    {
        public ImageSource FrameData { get; set; }


        public int numberBytes { get; set; }
        public byte[] FrameBytes { get; set; }

        public ImageSource Thumb { get; set; }
        public KinectFrameProperties FrameProperties { get; set; }
    }
}
