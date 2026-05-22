using System;
using System.Collections;
using System.Windows.Media.Media3D;
using FlexiWallWPF.Util;
using FlexiWallWPF.ViewModel;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;
using UtilityLibrary.ViewModel;
using UtilityLibrary.Reflection;
using Matrix = MathNet.Numerics.LinearAlgebra.Double.Matrix;
using FlexiWallWPF.Properties;

namespace FlexiWallWPF.Model
{
    public class CalibrationSolver : BaseViewModel
    {
        private Matrix _foundCoordinatesMatrix;
        private Matrix _rightSideMatrix;
        private Matrix<double> _resultMatrix;
        private readonly FlexiWallViewModel _vm;

        public bool IsCalibrated { get; private set; }
        public Point4D Warp1 { get; private set; }
        public Point4D Warp2 { get; private set; }
        public Point4D Warp3 { get; private set; }

        public const int MinCoordPoints = 15;

        public CalibrationSolver(FlexiWallViewModel vm)
        {
            _vm = vm;
            Warp1 = Settings.Default.Warp1;
            Warp2 = Settings.Default.Warp2;
            Warp3 = Settings.Default.Warp3;
            if (Warp1.Equals(new Point4D(0, 0, 0, 0)) || Warp2.Equals(new Point4D(0, 0, 0, 0)) || Warp3.Equals(new Point4D(0, 0, 0, 0)))
            {
                IsCalibrated = false;
            }
            else
            {
                IsCalibrated = true;
                _resultMatrix = new DenseMatrix(11, 1);
                _resultMatrix[0, 0] = Warp1.X;
                _resultMatrix[1, 0] = Warp1.Y;
                _resultMatrix[2, 0] = Warp1.Z;
                _resultMatrix[3, 0] = Warp1.W;
                _resultMatrix[4, 0] = Warp2.X;
                _resultMatrix[5, 0] = Warp2.Y;
                _resultMatrix[6, 0] = Warp2.Z;
                _resultMatrix[7, 0] = Warp2.W;
                _resultMatrix[8, 0] = Warp3.X;
                _resultMatrix[9, 0] = Warp3.Y;
                _resultMatrix[10, 0] = Warp3.Z;
            }
        }

        public void FindTransformation()
        {
            PrepareMatrices(_vm.KinectCoordinates, _vm.ProjectorCoordinates);
            var qrDecomposition = _foundCoordinatesMatrix.QR();
            _resultMatrix = qrDecomposition.Solve(_rightSideMatrix);
            Console.WriteLine(_foundCoordinatesMatrix.ToString());
            Console.WriteLine(_rightSideMatrix.ToString());
            Console.WriteLine(_resultMatrix.ToString(11, 1));

            IsCalibrated = true;
            Warp1 = new Point4D(_resultMatrix[0, 0], _resultMatrix[1, 0], _resultMatrix[2, 0], _resultMatrix[3, 0]);
            Warp2 = new Point4D(_resultMatrix[4, 0], _resultMatrix[5, 0], _resultMatrix[6, 0], _resultMatrix[7, 0]);
            Warp3 = new Point4D(_resultMatrix[8, 0], _resultMatrix[9, 0], _resultMatrix[10, 0], 1);
            OnPropertyChanged(this.GetMemberName(me => me.Warp1));
            OnPropertyChanged(this.GetMemberName(me => me.Warp2));
            OnPropertyChanged(this.GetMemberName(me => me.Warp3));
            OnPropertyChanged(this.GetMemberName(me => me.IsCalibrated));
            var p = ConvertKinectToProjector(new Util.Point3D(1.0 / 320.0, 1.0 / 240.0, 1.0 / 125.0, 5));
            Console.WriteLine("X:" + p.X + " Y:" + p.Y);
            p = ConvertKinectToProjector(new Util.Point3D(5, 5, 100, 5));
            Console.WriteLine("X:" + p.X + " Y:" + p.Y);
            p = ConvertKinectToProjector(new Util.Point3D(600, 400, 225, 5));
            Console.WriteLine("X:" + p.X + " Y:" + p.Y);

        }

        private void PrepareMatrices(IList kinectCoors, IList projectorCoors)
        {
            _foundCoordinatesMatrix = new DenseMatrix(projectorCoors.Count * 2, 11);
            _rightSideMatrix = new DenseMatrix(projectorCoors.Count * 2, 1);
            for (var i = 0; i < projectorCoors.Count * 2; i = i + 2)
            {
                var kc = kinectCoors[i/2] as Util.Point3D;
                var projC = projectorCoors[i/2] as Point2D;
                _foundCoordinatesMatrix[i, 0] = kc?.X ?? 0;
                _foundCoordinatesMatrix[i, 1] = kc?.Y ?? 0;
                _foundCoordinatesMatrix[i, 2] = kc?.Z ?? 0;
                _foundCoordinatesMatrix[i, 3] = 1;
                _foundCoordinatesMatrix[i, 4] = 0;
                _foundCoordinatesMatrix[i, 5] = 0;
                _foundCoordinatesMatrix[i, 6] = 0;
                _foundCoordinatesMatrix[i, 7] = 0;
                _foundCoordinatesMatrix[i, 8] = -projC?.X ?? 0 * kc?.X ?? 0;
                _foundCoordinatesMatrix[i, 9] = -projC?.X ?? 0 * kc?.Y ?? 0;
                _foundCoordinatesMatrix[i, 10] = -projC?.X ?? 0 * kc?.Z ?? 0;
                _rightSideMatrix[i, 0] = projC?.X ?? 0;

                _foundCoordinatesMatrix[i + 1, 0] = 0;
                _foundCoordinatesMatrix[i + 1, 1] = 0;
                _foundCoordinatesMatrix[i + 1, 2] = 0;
                _foundCoordinatesMatrix[i + 1, 3] = 0;
                _foundCoordinatesMatrix[i + 1, 4] = kc?.X ?? 0;
                _foundCoordinatesMatrix[i + 1, 5] = kc?.Y ?? 0;
                _foundCoordinatesMatrix[i + 1, 6] = kc?.Z ?? 0;
                _foundCoordinatesMatrix[i + 1, 7] = 1;
                _foundCoordinatesMatrix[i + 1, 8] = -projC?.Y ?? 0 * kc?.X ?? 0;
                _foundCoordinatesMatrix[i + 1, 9] = -projC?.Y ?? 0 * kc?.Y ?? 0;
                _foundCoordinatesMatrix[i + 1, 10] = -projC?.Y ?? 0 * kc?.Z ?? 0;
                _rightSideMatrix[i + 1, 0] = projC?.Y ?? 0;
            }
        }

        public Point2D ConvertKinectToProjector(Util.Point3D kinectPoint)
        {
            if (!IsCalibrated || _resultMatrix == null) 
                return new Point2D(kinectPoint.X, kinectPoint.Y);

            var res = new Point2D
            {
                //xp = (q1*xk + q2*yk + q3*zk + q4)/(q9*xk + q10*yk + q11*zk + 1)
                X =
                    (_resultMatrix[0, 0] * kinectPoint.X + _resultMatrix[1, 0] * kinectPoint.Y +
                     _resultMatrix[2, 0] * kinectPoint.Z + _resultMatrix[3, 0]) /
                    (_resultMatrix[8, 0] * kinectPoint.X + _resultMatrix[9, 0] * kinectPoint.Y +
                     _resultMatrix[10, 0] * kinectPoint.Z + 1),
                //yp = (q5*xk + q6*yk + q7*zk + q8)/(q9*xk + q10*yk + q11*zk + 1)
                Y =
                    (_resultMatrix[4, 0] * kinectPoint.X + _resultMatrix[5, 0] * kinectPoint.Y +
                     _resultMatrix[6, 0] * kinectPoint.Z + _resultMatrix[7, 0]) /
                    (_resultMatrix[8, 0] * kinectPoint.X + _resultMatrix[9, 0] * kinectPoint.Y +
                     _resultMatrix[10, 0] * kinectPoint.Z + 1)
            };
            return res;
        }
    }

}