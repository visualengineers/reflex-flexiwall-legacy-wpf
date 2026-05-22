
namespace DepthSensorModule.Interface.EventArgs
{
    /// <summary>
    /// Event data sent when depth frame was updated by depth sensor.
    /// </summary>
    public class DepthFrameUpdatedEventArgs : System.EventArgs
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="depthPixels">Array of depth frame data.</param>
        /// <param name="frameWidth">Width of the depth frame, in pixels.</param>
        /// <param name="frameHeight">Height of the depth frame, in pixels.</param>
        /// <param name="bytesPerPixel">Bytes per pixel of the data for a depth frame.</param>
        /// <param name="lengthInPixels">Length in pixels of the data for a depth frame.</param>
        /// <param name="depthMinReliableDistance">Minimum reliable depth of the depth frame, in millimeters.</param>
        /// <param name="depthMaxReliableDistance">Maximum reliable depth of the depth frame, in millimeters.</param>
        /// <param name="frameNumber">Number of the depth frame.</param>
        public DepthFrameUpdatedEventArgs(ushort[] depthPixels, int frameWidth, int frameHeight, uint bytesPerPixel, uint lengthInPixels,
            ushort depthMinReliableDistance, ushort depthMaxReliableDistance, long frameNumber)
        {
            DepthPixels = depthPixels;
            FrameWidth = frameWidth;
            FrameHeight = frameHeight;
            BytesPerPixel = bytesPerPixel;
            LengthInPixels = lengthInPixels;
            DepthMinReliableDistance = depthMinReliableDistance;
            DepthMaxReliableDistance = depthMaxReliableDistance;
            FrameNumber = frameNumber;
        }

        /// <summary>
        /// Gets the array of depth frame data.
        /// </summary>
        public ushort[] DepthPixels { get; private set; }

        /// <summary>
        /// Gets the width of the depth frame, in pixels.
        /// </summary>
        public int FrameWidth { get; private set; }

        /// <summary>
        /// Gets the height of the depth frame, in pixels.
        /// </summary>
        public int FrameHeight { get; private set; }

        /// <summary>
        /// Gets the bytes per pixel of the data for a depth frame.
        /// </summary>
        public uint BytesPerPixel { get; private set; }

        /// <summary>
        /// Gets the length in pixels of the data for a depth frame.
        /// </summary>
        public uint LengthInPixels { get; private set; }

        /// <summary>
        /// Gets the minimum reliable depth of the depth frame, in millimeters.
        /// </summary>
        public ushort DepthMinReliableDistance { get; private set; }

        /// <summary>
        /// Gets the maximum reliable depth of the depth frame, in millimeters.
        /// </summary>
        public ushort DepthMaxReliableDistance { get; private set; }

        /// <summary>
        /// Gets the number of the depth frame.
        /// </summary>
        public long FrameNumber { get; private set; }
    }
}
