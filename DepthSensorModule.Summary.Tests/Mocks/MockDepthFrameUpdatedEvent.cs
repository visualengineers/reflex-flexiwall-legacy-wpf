using DepthSensorModule.Interface.EventArgs;
using DepthSensorModule.Interface.Events;
using Microsoft.Practices.Prism.PubSubEvents;
using System;

namespace DepthSensorModule.Summary.Tests.Mocks
{
    public class MockDepthFrameUpdatedEvent : DepthFrameUpdatedEvent
    {
        public bool PublishCalled;
        public DepthFrameUpdatedEventArgs PublishArgumentPayload;


        public override void Publish(DepthFrameUpdatedEventArgs payload)
        {
            PublishCalled = true;
            PublishArgumentPayload = payload;
        }


        public bool SubscribeCalled;
        public Action<DepthFrameUpdatedEventArgs> SubscribeArgumentAction;
        public Predicate<DepthFrameUpdatedEventArgs> SubscribeArgumentFilter;

        public override SubscriptionToken Subscribe(Action<DepthFrameUpdatedEventArgs> action, ThreadOption threadOption, bool keepSubscriberReferenceAlive, Predicate<DepthFrameUpdatedEventArgs> filter)
        {
            SubscribeCalled = true;
            SubscribeArgumentAction = action;
            SubscribeArgumentFilter = filter;
            return null;
        }
    }
}