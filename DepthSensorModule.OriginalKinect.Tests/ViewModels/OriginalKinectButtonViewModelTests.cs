using DepthSensorModule.Interface.Events;
using DepthSensorModule.Interface.Models;
using DepthSensorModule.OriginalKinect.Models;
using DepthSensorModule.OriginalKinect.Tests.Mocks;
using DepthSensorModule.OriginalKinect.ViewModels;
using Microsoft.Practices.Prism.PubSubEvents;
using Microsoft.Practices.Prism.Regions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace DepthSensorModule.OriginalKinect.Tests
{
    [TestClass]
    public class OriginalKinectButtonViewModelTests
    {
        [TestMethod]
        public void WhenConstructed_SubscribeForEvents()
        {
            // Prepare
            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>()).Returns(mockDepthSensorStartedEvent);

            var viewModel = new OriginalKinectControllerButtonViewModel(
                new Mock<IOriginalKinectSensor>().Object,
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

            var viewModel = new OriginalKinectControllerButtonViewModel(
                new Mock<IOriginalKinectSensor>().Object,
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
            var mockOriginalKinectSensor = new Mock<IOriginalKinectSensor>();
            mockOriginalKinectSensor.Setup(x => x.SensorState).Returns(SensorState.Uninitialized);
            mockOriginalKinectSensor.Setup(x => x.Initialize()).Callback(() => initialized = true);

            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(new Mock<DepthSensorStartedEvent>().Object);

            var viewModel = new OriginalKinectControllerButtonViewModel(
                mockOriginalKinectSensor.Object,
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
            var mockOriginalKinectSensor = new Mock<IOriginalKinectSensor>();
            mockOriginalKinectSensor.Setup(x => x.SensorState).Returns(SensorState.Running);
            mockOriginalKinectSensor.Setup(x => x.Stop()).Callback(() => stopped = true);

            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(new Mock<DepthSensorStartedEvent>().Object);

            var viewModel = new OriginalKinectControllerButtonViewModel(
                mockOriginalKinectSensor.Object,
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
            var mockOriginalKinectSensor = new Mock<IOriginalKinectSensor>();
            mockOriginalKinectSensor.Setup(x => x.SensorState).Returns(SensorState.Uninitialized);
            mockOriginalKinectSensor.Setup(x => x.Initialize())
                .Callback(() => mockOriginalKinectSensor.SetupGet(y => y.SensorState).Returns(SensorState.Running));

            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(mockDepthSensorStartedEvent);

            var viewModel = new OriginalKinectControllerButtonViewModel(
                mockOriginalKinectSensor.Object,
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
            var mockOriginalKinectSensor = new Mock<IOriginalKinectSensor>();
            mockOriginalKinectSensor.Setup(x => x.SensorState).Returns(SensorState.Uninitialized);
            mockOriginalKinectSensor.Setup(x => x.Initialize())
                .Callback(() => mockOriginalKinectSensor.SetupGet(y => y.SensorState).Returns(SensorState.Uninitialized));

            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(mockDepthSensorStartedEvent);

            var viewModel = new OriginalKinectControllerButtonViewModel(
                mockOriginalKinectSensor.Object,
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
            var mockOriginalKinectSensor = new Mock<IOriginalKinectSensor>();
            mockOriginalKinectSensor.Setup(x => x.Stop()).Callback(() => requested = true);

            var anothermockOriginalKinectSensor = new Mock<IDepthSensor>();

            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(mockDepthSensorStartedEvent);

            var viewModel = new OriginalKinectControllerButtonViewModel(
                mockOriginalKinectSensor.Object,
                mockEventAggregator.Object,
                new Mock<IRegionManager>().Object);

            // Act
            mockDepthSensorStartedEvent.SubscribeArgumentAction.Invoke(anothermockOriginalKinectSensor.Object);

            // Verify
            Assert.IsTrue(requested);
        }

        [TestMethod]
        public void WhenDepthSensorStartedEventOccurAndSensorTheSame_DontStopSensor()
        {
            // Prepare
            var requested = false;
            var mockOriginalKinectSensor = new Mock<IOriginalKinectSensor>();
            mockOriginalKinectSensor.Setup(x => x.Stop()).Callback(() => requested = true);

            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>())
                .Returns(mockDepthSensorStartedEvent);

            var viewModel = new OriginalKinectControllerButtonViewModel(
                mockOriginalKinectSensor.Object,
                mockEventAggregator.Object,
                new Mock<IRegionManager>().Object);

            // Act
            mockDepthSensorStartedEvent.SubscribeArgumentAction.Invoke(mockOriginalKinectSensor.Object);

            // Verify
            Assert.IsFalse(requested);
        }
    }
}
