using System.ComponentModel;

namespace DepthSensorModule.Interface.Models
{
    /// <summary>
    /// Interface for a depth sensor.
    /// </summary>
    public interface IDepthSensor : INotifyPropertyChanged
    {
        /// <summary>
        /// Gets the current state of the depth sensor.
        /// </summary>
        SensorState SensorState { get; }

        /// <summary>
        /// Gets the width of the depth frame
        /// (is 0 when sensor is not initialized).
        /// </summary>
        int FrameWidth { get; }

        /// <summary>
        /// Gets the height of the depth frame
        /// (is 0 when sensor is not initialized).
        /// </summary>
        int FrameHeight { get; }

        /// <summary>
        /// Initialize depth sensor and start depth data streaming.
        /// </summary>
        void Initialize();

        /// <summary>
        /// Stop depth sensor data streaming.
        /// </summary>
        void Stop();
    }
}
