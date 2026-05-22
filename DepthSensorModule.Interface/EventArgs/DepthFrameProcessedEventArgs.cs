using DepthSensorModule.Interface.Models;
using System.Windows.Media;

namespace DepthSensorModule.Interface.EventArgs
{
    /// <summary>
    /// Event data sent when depth frame has been procesed by a frame data processor.
    /// </summary>
    public class DepthFrameProcessedEventArgs : System.EventArgs
    {
        /// <summary>
        /// Contructor.
        /// </summary>
        /// <param name="colorMappedData">Color data mapped depth frame as byte array.</param>
        /// <param name="colorMappedDataNumberBytes">Number of bytes for the color data.</param>
        /// <param name="colorMappedImage">Image of the color data mapped depth frame.</param>
        /// <param name="colorMappedThumbnail">Thumbnail of the color data mapped depth frame.</param>
        /// <param name="depthFrameProperties">Properties of the depth frame.</param>
        public DepthFrameProcessedEventArgs(byte[] colorMappedData, uint colorMappedDataNumberBytes, ImageSource colorMappedImage,
            ImageSource colorMappedThumbnail, DepthFrameProperties depthFrameProperties)
        {
            ColorMappedData = colorMappedData;
            ColorMappedDataNumberBytes = colorMappedDataNumberBytes;
            ColorMappedImage = colorMappedImage;
            ColorMappedThumbnail = colorMappedImage;
            DepthFrameProperties = depthFrameProperties;
        }

        /// <summary>
        /// Gets the color data mapped depth frame.
        /// </summary>
        public byte[] ColorMappedData { get; private set; }

        /// <summary>
        /// Gets the number of bytes for the color data.
        /// </summary>
        public uint ColorMappedDataNumberBytes { get; private set; }

        /// <summary>
        /// Gets the image of the color data mapped depth frame.
        /// </summary>
        public ImageSource ColorMappedImage { get; private set; }

        /// <summary>
        /// Gets the thumbnail of the color data mapped depth frame.
        /// </summary>
        public ImageSource ColorMappedThumbnail { get; private set; }

        /// <summary>
        /// Gets the properties of the depth frame.
        /// </summary>
        public DepthFrameProperties DepthFrameProperties { get; private set; }
    }
}
