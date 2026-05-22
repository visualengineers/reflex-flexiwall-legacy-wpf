using System;
using CommonClassesLib.Model;
using FlexiWallWPF.Properties;
using FlexiWallWPF.Util;
using FlexiWallWPF.ViewModel;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    public class SaveDefaultSettingsCommand : BaseCommand
    {
        private readonly FlexiWallViewModel _vm;


        public SaveDefaultSettingsCommand(FlexiWallViewModel vm)
        {
            _vm = vm;
            CanBeExecuted = true;
        }

        public override void Execute(object parameter)
        {
            if (parameter == null)
            {
                Log.LogCommandExecuteFailedNoParam(this);
                return;
            }

            if (parameter.Equals("Save"))
            {
                SaveSettings();
                Log.LogCommandSucessfullyExecuted(this, parameter);
                return;
            }

            if (parameter.Equals("Apply"))
            {
                ApplySettings();
                Log.LogCommandSucessfullyExecuted(this, parameter);
                return;
            }

            throw new NotImplementedException("Value " + parameter + " is not connected with an implemented action.");
        }

        private void SaveSettings()
        {
            if (_vm != null)
            {
                Settings.Default.ClampMinDepth = _vm.MinDepth;
                Settings.Default.ClampMaxDepth = _vm.MaxDepth;
                Settings.Default.SensorElevation = _vm.KinectVm.ElevationAngle;
                Settings.Default.EnableNearMode = _vm.KinectVm.IsNearModeActive;
                Settings.Default.ScaleDepthValues = _vm.KinectVm.ScaleDepthValues;
                Settings.Default.DepthBlurRadius = _vm.BlurRadius;
                Settings.Default.InterpolateDepthLayers = _vm.InterpolateDepthLayers;
                Settings.Default.Warp1 = _vm.Calibration.Warp1;
                Settings.Default.Warp2 = _vm.Calibration.Warp2;
                Settings.Default.Warp3 = _vm.Calibration.Warp3;

                if (Settings.Default.ApplicationType == (short)AppType.PhysicsSimulation)
                {
                    Settings.Default.ScaleKinectImgX = _vm.KinectVm.ScaleKinectImgXSliderValue;
                    Settings.Default.ScaleKinectImgY = _vm.KinectVm.ScaleKinectImgYSliderValue;
                    Settings.Default.OffsetKinectImgX = _vm.KinectVm.OffsetKinectImgX;
                    Settings.Default.OffsetKinectImgY = _vm.KinectVm.OffsetKinectImgY;
                    Settings.Default.ScaleFromCenter = _vm.KinectVm.ScaleFromCenter;
                    Settings.Default.MinDepthTouch = _vm.KinectVm.MinDepthTouch;
                    Settings.Default.MaxDepthTouch = _vm.KinectVm.MaxDepthTouch;
                    
                    if (_vm.KinectVm != null && _vm.KinectVm.VectorFieldVM != null)
                    {
                        var vf = _vm.KinectVm.VectorFieldVM;
                        Settings.Default.MaxEpsilonEValue = vf.MaxEpsilonEValue;
                        Settings.Default.ConfidenceValue = vf.ConfidenceValue;
                        Settings.Default.MaxVectorLength = vf.MaxVectorLength;
                        Settings.Default.MinVectorLenght = vf.MinVectorLength;
                    }
                }
            }
            Settings.Default.Save();
        }

        private void ApplySettings()
        {
            _vm.MinDepth = Settings.Default.ClampMinDepth;
            _vm.MaxDepth = Settings.Default.ClampMaxDepth;
            _vm.KinectVm.ElevationAngle = Settings.Default.SensorElevation;
            _vm.KinectVm.IsNearModeActive = Settings.Default.EnableNearMode;
            _vm.KinectVm.ScaleDepthValues = Settings.Default.ScaleDepthValues;
            _vm.BlurRadius = Settings.Default.DepthBlurRadius;
            _vm.InterpolateDepthLayers = Settings.Default.InterpolateDepthLayers;
        }
    }
}
