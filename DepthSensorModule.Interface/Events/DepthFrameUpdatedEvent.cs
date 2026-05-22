using DepthSensorModule.Interface.EventArgs;
using Microsoft.Practices.Prism.PubSubEvents;

namespace DepthSensorModule.Interface.Events
{
    /// <summary>
    /// Event triggered when depth frame has been updated by depth sensor.
    /// </summary>
    public class DepthFrameUpdatedEvent : PubSubEvent<DepthFrameUpdatedEventArgs>
    {
    }
}
