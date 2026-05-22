
namespace DepthSensorModule.Interface.Models
{
    /// <summary>
    /// State of a depth sensor.
    /// </summary>
    public enum SensorState : uint
    {
        Uninitialized,
        Initialized,
        Running
    }
}
