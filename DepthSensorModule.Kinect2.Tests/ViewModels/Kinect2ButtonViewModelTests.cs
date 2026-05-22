using DepthSensorModule.Interface.Events;
using DepthSensorModule.Interface.Models;
using DepthSensorModule.Kinect2.Models;
using DepthSensorModule.Kinect2.Tests.Mocks;
using DepthSensorModule.Kinect2.ViewModels;
using Microsoft.Practices.Prism.PubSubEvents;
using Microsoft.Practices.Prism.Regions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace DepthSensorModule.Kinect2.Tests.ViewModels
{
    [TestClass]
    public class Kinect2ButtonViewModelTests
    {
        [TestMethod]
        public void WhenConstructed_SubscribeForEvents()
        {
            // Prepare
            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>()).Returns(mockDepthSensorStartedEvent);

            var viewModel = new Kinect2ControllerButtonViewModel(
                new Mock<IKinect2Sensor>().Object,
                mockEventAggregator.Object,
                new Mock<IRegionManager>().Object);

            // Verify
            Assert.IsTrue(mockDepthSensorStartedEvent.SubscribeCalled);
        }

        [TestMethod]
        public void WhenConstructed_InitializeCommands()
        {
            // Prepare
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(new Mock<DepthSensorStartedEvent>().Object);

            var viewModel = new Kinect2ControllerButtonViewModel(
                new Mock<IKinect2Sensor>().Object,
                mockEventAggregator.Object,
                new Mock<IRegionManager>().Object);

            // Verify
            Assert.IsNotNull(viewModel.ToggleSensorCmd);
        }

        [TestMethod]
        public void WhenToggleCommand_StartSensor()
        {
            // Prepare
            var initialized = false;
            var mockKinect2Sensor = new Mock<IKinect2Sensor>();
            mockKinect2Sensor.Setup(x => x.SensorState).Returns(SensorState.Uninitialized);
            mockKinect2Sensor.Setup(x => x.Initialize()).Callback(() => initialized = true);

            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(new Mock<DepthSensorStartedEvent>().Object);

            var viewModel = new Kinect2ControllerButtonViewModel(
                mockKinect2Sensor.Object,
                mockEventAggregator.Object,
                new Mock<IRegionManager>().Object);

            // Act
            viewModel.ToggleSensorCmd.Execute(null);

            // Verify
            Assert.IsTrue(initialized);
        }

        [TestMethod]
        public void WhenToggleCommand_StopSensor()
        {
            // Prepare
            var stopped = false;
            var mockKinect2Sensor = new Mock<IKinect2Sensor>();
            mockKinect2Sensor.Setup(x => x.SensorState).Returns(SensorState.Running);
            mockKinect2Sensor.Setup(x => x.Stop()).Callback(() => stopped = true);

            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(new Mock<DepthSensorStartedEvent>().Object);

            var viewModel = new Kinect2ControllerButtonViewModel(
                mockKinect2Sensor.Object,
                mockEventAggregator.Object,
                new Mock<IRegionManager>().Object);

            // Act
            viewModel.ToggleSensorCmd.Execute(null);

            // Verify
            Assert.IsTrue(stopped);
        }

        [TestMethod]
        public void WhenStartCommandAndSensorStarts_PublishEvent()
        {
            // Prepare
            var mockKinect2Sensor = new Mock<IKinect2Sensor>();
            mockKinect2Sensor.Setup(x => x.SensorState).Returns(SensorState.Uninitialized);
            mockKinect2Sensor.Setup(x => x.Initialize())
                .Callback(() => mockKinect2Sensor.SetupGet(y => y.SensorState).Returns(SensorState.Running));

            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(mockDepthSensorStartedEvent);

            var viewModel = new Kinect2ControllerButtonViewModel(
                mockKinect2Sensor.Object,
                mockEventAggregator.Object,
                new Mock<IRegionManager>().Object);

            // Act
            viewModel.ToggleSensorCmd.Execute(null);

            // Verify
            Assert.IsTrue(mockDepthSensorStartedEvent.PublishCalled);
        }

        [TestMethod]
        public void WhenStartCommandAndSensorDoesnStart_DontPublishEvent()
        {
            // Prepare
            var mockKinect2Sensor = new Mock<IKinect2Sensor>();
            mockKinect2Sensor.Setup(x => x.SensorState).Returns(SensorState.Uninitialized);
            mockKinect2Sensor.Setup(x => x.Initialize())
                .Callback(() => mockKinect2Sensor.SetupGet(y => y.SensorState).Returns(SensorState.Uninitialized));

            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(mockDepthSensorStartedEvent);

            var viewModel = new Kinect2ControllerButtonViewModel(
                mockKinect2Sensor.Object,
                mockEventAggregator.Object,
                new Mock<IRegionManager>().Object);

            // Act
            viewModel.ToggleSensorCmd.Execute(null);

            // Verify
            Assert.IsFalse(mockDepthSensorStartedEvent.PublishCalled);
        }

        [TestMethod]
        public void WhenDepthSensorStartedEventOccurAndSensorAnother_StopSensor()
        {
            // Prepare
            var requested = false;
            var mockKinect2Sensor = new Mock<IKinect2Sensor>();
            mockKinect2Sensor.Setup(x => x.Stop()).Callback(() => requested = true);

            var anotherMockKinect2Sensor = new Mock<IDepthSensor>();

            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(mockDepthSensorStartedEvent);

            var viewModel = new Kinect2ControllerButtonViewModel(
                mockKinect2Sensor.Object,
                mockEventAggregator.Object,
                new Mock<IRegionManager>().Object);

            // Act
            mockDepthSensorStartedEvent.SubscribeArgumentAction.Invoke(anotherMockKinect2Sensor.Object);

            // Verify
            Assert.IsTrue(requested);
        }

        [TestMethod]
        public void WhenDepthSensorStartedEventOccurAndSensorTheSame_DontStopSensor()
        {
            // Prepare
            var requested = false;
            var mockKinect2Sensor = new Mock<IKinect2Sensor>();
            mockKinect2Sensor.Setup(x => x.Stop()).Callback(() => requested = true);

            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(mockDepthSensorStartedEvent);

            var viewModel = new Kinect2ControllerButtonViewModel(
                mockKinect2Sensor.Object,
                mockEventAggregator.Object,
                new Mock<IRegionManager>().Object);

            // Act
            mockDepthSensorStartedEvent.SubscribeArgumentAction.Invoke(mockKinect2Sensor.Object);

            // Verify
            Assert.IsFalse(requested);
        }
    }
}
