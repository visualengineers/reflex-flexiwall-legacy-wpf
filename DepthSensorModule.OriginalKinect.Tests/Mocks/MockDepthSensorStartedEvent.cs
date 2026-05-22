using DepthSensorModule.Interface.Events;
using DepthSensorModule.Interface.Models;
using Microsoft.Practices.Prism.PubSubEvents;
using System;

namespace DepthSensorModule.OriginalKinect.Tests.Mocks
{
    public class MockDepthSensorStartedEvent : DepthSensorStartedEvent
    {
        public bool PublishCalled;
        public IDepthSensor PublishArgumentPayload;


        public override void Publish(IDepthSensor payload)
        {
            PublishCalled = true;
            PublishArgumentPayload = payload;
        }


        public bool SubscribeCalled;
        public Action<IDepthSensor> SubscribeArgumentAction;
        public Predicate<IDepthSensor> SubscribeArgumentFilter;

        public override SubscriptionToken Subscribe(Action<IDepthSensor> action, ThreadOption threadOption, bool keepSubscriberReferenceAlive, Predicate<IDepthSensor> filter)
        {
            SubscribeCalled = true;
            SubscribeArgumentAction = action;
            SubscribeArgumentFilter = filter;
            return null;
        }
    }
}