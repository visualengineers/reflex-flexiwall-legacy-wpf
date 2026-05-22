using Microsoft.Practices.Prism.PubSubEvents;

namespace KinectLib.Event
{
    public class KinectImageUpdatedEvent : PubSubEvent<KinectFrameEventArgs>
    {
    }
}
