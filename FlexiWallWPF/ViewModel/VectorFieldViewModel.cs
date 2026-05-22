using System;
using System.Collections.ObjectModel;
using FlexiWallWPF.Properties;
using FlexiWallWPF.Util;
using KinectLib.Model;
using UtilityLibrary.Reflection;
using UtilityLibrary.ViewModel;

namespace FlexiWallWPF.ViewModel
{
    public class VectorFieldViewModel : BaseViewModel
    {
        private float _maxClamp = 1f;
        private int _confidence = 10;
        private float _maxVectorLength = 1000f;
        private float _minVectorLength = 3f;

        private const float Modifier = 1000f;

        private readonly MSKinectSensorViewModel _vm;

        public ObservableCollection<VectorPoint> Vectors { get; private set; }

        public float MaxEpsilonEValue
        {
            get => _maxClamp * Modifier;
            set
            {
                if (Math.Abs((value / Modifier) - _maxClamp) < double.Epsilon)
                    return;

                _maxClamp = value / Modifier;

                if (_vm.Sensor != null)
                {
                    var kinectDerivedVectorField = ((MSKinectSensor) _vm.Sensor).VectorField;
                    if (kinectDerivedVectorField != null)
                        kinectDerivedVectorField.MaxEpsilon = _maxClamp;
                }
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => MaxEpsilonEValue));
            }
        }

        public int ConfidenceValue
        {
            get => _confidence;
            set
            {
                if (value - _confidence == 0)
                    return;

                _confidence = value;
                if (_vm.Sensor != null)
                {
                    var kinectDerivedVectorField = ((MSKinectSensor)_vm.Sensor).VectorField;
                    if (kinectDerivedVectorField != null)
                        kinectDerivedVectorField.Confidence = _confidence;
                }
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => ConfidenceValue));
            }
        }

        public float MaxVectorLength
        {
            get => _maxVectorLength;
            set
            {
                if (Math.Abs(value - _maxVectorLength) < double.Epsilon)
                    return;

                _maxVectorLength = value;
                if (_vm.Sensor != null)
                {
                    var kinectDerivedVectorField = ((MSKinectSensor)_vm.Sensor).VectorField;
                    if (kinectDerivedVectorField != null)
                        kinectDerivedVectorField.MaxVectorLength = _maxVectorLength;
                }
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => MaxVectorLength));
            }
        }

        public float MinVectorLength
        {
            get => _minVectorLength;
            set
            {
                if (Math.Abs(value - _minVectorLength) < double.Epsilon)
                    return;

                _minVectorLength = value;
                if (_vm.Sensor != null)
                {
                    var kinectDerivedVectorField = ((MSKinectSensor)_vm.Sensor).VectorField;
                    if (kinectDerivedVectorField != null)
                        kinectDerivedVectorField.MinVectorLength = _minVectorLength;
                }
                OnPropertyChanged(ReflectionUtility.GetMemberName(() => MinVectorLength));
            }
        }

        public VectorFieldViewModel(MSKinectSensorViewModel vm)
        {
            _vm = vm;
            Vectors = new ObservableCollection<VectorPoint>();
            MaxEpsilonEValue = Convert.ToSingle(Settings.Default.MaxEpsilonEValue);
            ConfidenceValue = Settings.Default.ConfidenceValue;
            MaxVectorLength = Convert.ToSingle(Settings.Default.MaxVectorLength);
            MinVectorLength = Convert.ToSingle(Settings.Default.MinVectorLenght);


        }
    }
}
