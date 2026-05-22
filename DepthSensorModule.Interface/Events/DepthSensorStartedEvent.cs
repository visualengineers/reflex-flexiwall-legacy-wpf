using DepthSensorModule.Interface.Models;
using Microsoft.Practices.Prism.PubSubEvents;

namespace DepthSensorModule.Interface.Events
{
    /// <summary>
    /// Event triggered when depth sensor was started.
    /// </summary>
    public class DepthSensorStartedEvent : PubSubEvent<IDepthSensor>
    {
    }
}
