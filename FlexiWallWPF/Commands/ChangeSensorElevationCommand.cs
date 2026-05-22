using System.Diagnostics;
using FlexiWallWPF.ViewModel;
using System;
using CommonClassesLib.Model;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    /// <summary>
    /// Command responsible for changing the elevation of the depth sensor. If any error occurs during change of the elevation, 
    /// the thrown exception is logged, and the command returns.
    /// </summary>
    public class ChangeSensorElevationCommand : BaseCommand
    {
        #region Fields

        /// <summary>
        /// ViewModel conatiing refernce to Kinect sensor.
        /// </summary>
        private readonly MSKinectSensorViewModel _vm;

        #endregion
        
        #region Constructor

        /// <summary>
        /// Initialization. Command is enabled, and reference to sensor view model is set.
        /// </summary>
        /// <param name="vm"></param>
        public ChangeSensorElevationCommand(MSKinectSensorViewModel vm)
        {
            _vm = vm;
            CanBeExecuted = vm.SensorConnected;
        }

        #endregion

        /// <summary>
        /// Tries to change the elevation of the sensor device. If elevation angle cannot be changed (= an exception is thrown), 
        /// the exception is logged and the method returns. If the command ios executed sucessfully an appropriate log entry is submitted.
        /// </summary>
        /// <param name="parameter">String representation of an Integer representing the desired change 
        /// of the sensor elevation in degrees.</param>
        public override void Execute(object parameter)
        {
            var param = parameter as string;
            if (string.IsNullOrWhiteSpace(param))
            {
                Log.LogCommandExecuteFailedNoParam(this);
                return;
            }

            try
            {
                var angle = Convert.ToInt32(param);
                _vm.ElevationAngle += angle;
            }
            catch (Exception exc)
            {
                Log.LogException(this, new StackTrace().GetFrame(1).GetMethod().Name, exc);
                return;
            }

            Log.LogCommandSucessfullyExecuted(this, param);
        }
    }
}
