using System;
using FlexiWallWPF.Model;
using FlexiWallWPF.Util;
using FlexiWallWPF.ViewModel;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    public class StartCalibrationCommand : BaseCommand
    {
        private readonly FlexiWallViewModel _vm;

        public StartCalibrationCommand(FlexiWallViewModel vm)
        {
            _vm = vm;
            CanBeExecuted = true;
        }

        public override void Execute(object parameter)
        {
            _vm.ProjectorCoordinates.Clear();
            _vm.KinectCoordinates.Clear();
            var rnd = new Random();
            var minY = (int)(0.1 * _vm.KinectVm.Sensor.DepthImgSize.Y);
            var maxY = (int)(0.9 * _vm.KinectVm.Sensor.DepthImgSize.Y);

            var minX = (int)(0.1 * _vm.KinectVm.Sensor.DepthImgSize.X);
            var maxX = (int)(0.9 * _vm.KinectVm.Sensor.DepthImgSize.X);

            for (var i = 0; i < CalibrationSolver.MinCoordPoints; i++)
            {
                _vm.KinectCoordinates.Add(new Point3D(rnd.Next(minX, maxX), rnd.Next(minY, maxY), rnd.Next(0, 255), i + 1));
            }
            _vm.ShowDepth = true;
            _vm.ShowVectorField = true;
            _vm.ShowCalibration = true;
        }
    }
}