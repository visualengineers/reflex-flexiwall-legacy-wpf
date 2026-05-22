using DepthSensorModule.Interface.Converters;
using DepthSensorModule.Interface.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DepthSensorModule.Interface.Tests.Converters
{
    [TestClass]
    public class ModuleStateToVisibilityConverterTests
    {
        [TestMethod]
        public void WhenUninitialized_False()
        {
            // Prepare
            var converter = new SensorStateToIsRunningConverter();

            // Act
            var shouldBeFalse = (bool)converter.Convert(SensorState.Uninitialized, null, null, null);
            var shouldBeTrue = (bool)converter.Convert(SensorState.Uninitialized, null, "invert", null); // inverted

            // Verify
            Assert.IsFalse(shouldBeFalse);
            Assert.IsTrue(shouldBeTrue);
        }

        [TestMethod]
        public void WhenInitialized_False()
        {
            // Prepare
            var converter = new SensorStateToIsRunningConverter();

            // Act
            var shouldBeFalse = (bool)converter.Convert(SensorState.Initialized, null, null, null);
            var shouldBeTrue = (bool)converter.Convert(SensorState.Initialized, null, "invert", null); // inverted

            // Verify
            Assert.IsFalse(shouldBeFalse);
            Assert.IsTrue(shouldBeTrue);
        }

        [TestMethod]
        public void WhenRunning_True()
        {
            // Prepare
            var converter = new SensorStateToIsRunningConverter();

            // Act
            var shouldBeTrue = (bool)converter.Convert(SensorState.Running, null, null, null);
            var shouldBeFalse = (bool)converter.Convert(SensorState.Running, null, "invert", null); // inverted

            // Verify
            Assert.IsTrue(shouldBeTrue);
            Assert.IsFalse(shouldBeFalse);
        }

        [TestMethod]
        public void WhenTrue_SensorStateRunning()
        {
            // Prepare
            var converter = new SensorStateToIsRunningConverter();

            // Act
            var shouldBeRunning = (SensorState)converter.ConvertBack(true, null, null, null);
            var shouldBeUninitialized = (SensorState)converter.ConvertBack(true, null, "invert", null); // inverted

            // Verify
            Assert.AreEqual(SensorState.Running, shouldBeRunning);
            Assert.AreEqual(SensorState.Uninitialized, shouldBeUninitialized);
        }

        [TestMethod]
        public void WhenFalse_SensorStateUninitialized()
        {
            // Prepare
            var converter = new SensorStateToIsRunningConverter();

            // Act
            var shouldBeUninitialized = (SensorState)converter.ConvertBack(false, null, null, null);
            var shouldBeRunning = (SensorState)converter.ConvertBack(false, null, "invert", null); // inverted

            // Verify
            Assert.AreEqual(SensorState.Uninitialized, shouldBeUninitialized);
            Assert.AreEqual(SensorState.Running, shouldBeRunning);
        }
    }
}
     
