using DepthSensorModule.Interface.EventArgs;
using DepthSensorModule.Interface.Events;
using Microsoft.Practices.Prism.PubSubEvents;
using System;

namespace DepthSensorModule.Summary.Tests.Mocks
{
    public class MockDepthFrameProcessedEvent : DepthFrameProcessedEvent
    {
        public bool PublishCalled;
        public DepthFrameProcessedEventArgs PublishArgumentPayload;


        public override void Publish(DepthFrameProcessedEventArgs payload)
        {
            PublishCalled = true;
            PublishArgumentPayload = payload;
        }


        public bool SubscribeCalled;
        public Action<DepthFrameProcessedEventArgs> SubscribeArgumentAction;
        public Predicate<DepthFrameProcessedEventArgs> SubscribeArgumentFilter;

        public override SubscriptionToken Subscribe(Action<DepthFrameProcessedEventArgs> action, ThreadOption threadOption, bool keepSubscriberReferenceAlive, Predicate<DepthFrameProcessedEventArgs> filter)
        {
            SubscribeCalled = true;
            SubscribeArgumentAction = action;
            SubscribeArgumentFilter = filter;
            return null;
        }
    }
}