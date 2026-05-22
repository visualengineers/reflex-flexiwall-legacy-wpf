using DepthSensorModule.Interface.EventArgs;
using Microsoft.Practices.Prism.PubSubEvents;

namespace DepthSensorModule.Interface.Events
{
    /// <summary>
    /// Event triggered when depth frame was procesed by a frame data processor.
    /// </summary>
    public class DepthFrameProcessedEvent : PubSubEvent<DepthFrameProcessedEventArgs>
    {
    }
}
