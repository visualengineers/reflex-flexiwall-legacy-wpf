using DepthSensorModule.Interface.EventArgs;
using DepthSensorModule.Interface.Events;
using DepthSensorModule.Interface.Models;
using DepthSensorModule.Summary.Tests.Mocks;
using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.PubSubEvents;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace DepthSensorModule.Summary.ViewModels.Tests
{
    [TestClass]
    public class DepthSensorSummaryViewModelTests
    {
        [TestMethod]
        public void WhenConstructed_SubscribeForEvents()
        {
            // Prepare
            var mockDepthFrameUpdatedEvent = new MockDepthFrameUpdatedEvent();
            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();

            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthFrameUpdatedEvent>()).Returns(mockDepthFrameUpdatedEvent);
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>()).Returns(mockDepthSensorStartedEvent);

            // Act
            var viewModel = new DepthSensorSummaryViewModel(
                mockEventAggregator.Object,
                new Mock<IModuleCatalog>().Object,
                new Mock<IModuleManager>().Object);

            // Verify
            Assert.IsTrue(mockDepthFrameUpdatedEvent.SubscribeCalled);
            Assert.IsTrue(mockDepthSensorStartedEvent.SubscribeCalled);
        }

        [TestMethod]
        public void WhenConstructed_InitializeCommands()
        {
            // Prepare
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthFrameUpdatedEvent>()).Returns(new Mock<DepthFrameUpdatedEvent>().Object);
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>()).Returns(new Mock<DepthSensorStartedEvent>().Object);

            // Act
            var viewModel = new DepthSensorSummaryViewModel(
                mockEventAggregator.Object,
                new Mock<IModuleCatalog>().Object,
                new Mock<IModuleManager>().Object);

            // Verify
            Assert.IsNotNull(viewModel.LoadDepthSensorModuleCmd);
        }

        [TestMethod]
        public void WhenConstructed_FilterDepthSensorModules()
        {
            // Prepare
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthFrameUpdatedEvent>()).Returns(new Mock<DepthFrameUpdatedEvent>().Object);
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>()).Returns(new Mock<DepthSensorStartedEvent>().Object);

            var moduleInfoCollection = new List<ModuleInfo>();
            moduleInfoCollection.Add(new ModuleInfo()
            {
                ModuleName = "TestDepthSensorModule",
                ModuleType = typeof(MockDepthSensorModule).AssemblyQualifiedName,
                InitializationMode = InitializationMode.WhenAvailable
            });
            moduleInfoCollection.Add(new ModuleInfo()
            {
                ModuleName = "TestNonDepthSensorModule",
                ModuleType = typeof(MockNonDepthSensorModule).AssemblyQualifiedName,
                InitializationMode = InitializationMode.WhenAvailable
            });
          
            var mockModuleCatalog = new Mock<IModuleCatalog>();
            mockModuleCatalog.Setup(x => x.Modules).Returns(moduleInfoCollection);

            // Act
            var viewModel = new DepthSensorSummaryViewModel(
                mockEventAggregator.Object,
                mockModuleCatalog.Object,
                new Mock<IModuleManager>().Object);

            // Verify
            Assert.AreEqual(1, new List<ModuleInfo>(viewModel.DepthSensorModuleInfoList).Count);

            Assert.AreEqual("TestDepthSensorModule", new List<ModuleInfo>(viewModel.DepthSensorModuleInfoList)[0].ModuleName);
        }

        [TestMethod]
        public void WhenSensorStarted_InitializeVariables()
        {
            // Prepare
            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthFrameUpdatedEvent>()).Returns(new Mock<DepthFrameUpdatedEvent>().Object);
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>()).Returns(mockDepthSensorStartedEvent);

            var mockDepthSensor = new Mock<IDepthSensor>();
            mockDepthSensor.Setup(x => x.FrameWidth).Returns(12);
            mockDepthSensor.Setup(x => x.FrameHeight).Returns(32);

            // Act
            var viewModel = new DepthSensorSummaryViewModel(
                mockEventAggregator.Object,
                new Mock<IModuleCatalog>().Object,
                new Mock<IModuleManager>().Object);

            mockDepthSensorStartedEvent.SubscribeArgumentAction(mockDepthSensor.Object);

            // Verify
            Assert.AreEqual(12, viewModel.ColorBitmap.Width);
            Assert.AreEqual(32, viewModel.ColorBitmap.Height);
           
            Assert.AreEqual(3, viewModel.ColorThumbBitmap.Width);
            Assert.AreEqual(8, viewModel.ColorThumbBitmap.Height);
        }

        [TestMethod]
        public void WhenDepthFrameUpdated_PublishFrameProcessedEvent()
        {
            // Prepare
            var mockDepthFrameUpdatedEvent = new MockDepthFrameUpdatedEvent();
            var mockDepthFrameProcessedEvent = new MockDepthFrameProcessedEvent();
            var mockDepthSensorStartedEvent = new MockDepthSensorStartedEvent();
            var mockEventAggregator = new Mock<IEventAggregator>();
            mockEventAggregator.Setup(x => x.GetEvent<DepthFrameUpdatedEvent>()).Returns(mockDepthFrameUpdatedEvent);
            mockEventAggregator.Setup(x => x.GetEvent<MockDepthFrameProcessedEvent>()).Returns(mockDepthFrameProcessedEvent);
            mockEventAggregator.Setup(x => x.GetEvent<DepthSensorStartedEvent>()).Returns(mockDepthSensorStartedEvent);

            var mockDepthSensor = new Mock<IDepthSensor>();
            mockDepthSensor.Setup(x => x.FrameWidth).Returns(12);
            mockDepthSensor.Setup(x => x.FrameHeight).Returns(32);

            var eventArgs = new DepthFrameUpdatedEventArgs(new ushort[384], 12, 32, 2, 384, 500, 4500, 1);

            // Act
            var viewModel = new DepthSensorSummaryViewModel(
                mockEventAggregator.Object,
                new Mock<IModuleCatalog>().Object,
                new Mock<IModuleManager>().Object);

            mockDepthSensorStartedEvent.SubscribeArgumentAction(mockDepthSensor.Object);

          
            mockDepthFrameUpdatedEvent.SubscribeArgumentAction(eventArgs);
    
            // Verify
            // Don't work with the asynchonous processing of the FrameDataProcessor
            Assert.IsTrue(mockDepthFrameProcessedEvent.PublishCalled);
        }
    }
}
