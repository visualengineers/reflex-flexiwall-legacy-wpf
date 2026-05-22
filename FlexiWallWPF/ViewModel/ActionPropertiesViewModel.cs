using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CommonClassesLib.Util;
using FlexiWallWPF.Commands;
using FlexiWallWPF.Event;
using FlexiWallWPF.Model;
using UtilityLibrary.Reflection;
using UtilityLibrary.ViewModel;

namespace FlexiWallWPF.ViewModel
{
    public class ActionPropertiesViewModel : BaseViewModel, IFlexiWallAction
    {
        #region Fields

        private static uint _globalIdCounter;
        private readonly uint _id;

        protected readonly ActionProperties Props = new ActionProperties { Diameter = 20, Depth = 25, Center = new Point(0, 0), CenterOffset = 0.25 };

        private bool _isPushing;
        private bool _isPulling;

        private Point _startPoint;

        private bool _isVisible;
        private bool _isSelectionLocked;

        private readonly DispatcherTimer _actionTimer;

        private readonly FlexiWallViewModel _flexiVm;

        #endregion

        #region Properties

        public double Diameter
        {
            get { return Props.Diameter; }
            set
            {
                Props.Diameter = value;
                OnPropertyChanged(this.GetMemberName(vm => vm.Diameter));
                OnPropertyChanged(this.GetMemberName(vm => vm.TransformCenterPosition));
                OnPropertyChanged(this.GetMemberName(vm => vm.CenterPosition));
                OnPropertyChanged(this.GetMemberName(vm => vm.ColorIntensity));
                OnPropertyChanged(this.GetMemberName(vm => vm.Name));
            }
        }

        public bool IsVisible
        {
            get { return _isVisible; }
            set
            {
                if (_isVisible == value)
                    return;
                _isVisible = value;
                OnPropertyChanged(this.GetMemberName(vm => vm.IsVisible));
            }
        }

        public bool IsSelectionLocked
        {
            get { return _isSelectionLocked; }
            set
            {
                if (_isSelectionLocked == value)
                    return;
                _isSelectionLocked = value;
                _flexiVm.SelectedAction = this;
                OnPropertyChanged(this.GetMemberName(vm => vm.IsSelectionLocked));
            }
        }

        public double CenterOffset
        {
            get { return Props.CenterOffset; }
            set
            {
                Props.CenterOffset = value;
                OnPropertyChanged(this.GetMemberName(vm => vm.CenterOffset));
            }
        }

        public Point CenterPosition
        {
            get { return Props.Center; }
        }

        public Point TransformCenterPosition
        {
            get { return Props.Center - new Vector(0.5*Diameter, 0.5*Diameter); }
        }

        public float Depth
        {
            get
            {
                var depth = (Props.Depth * 5);
                depth = depth <= 255 ? depth : 255;
                return depth >= 0 ? depth : 0;
            }
            set
            {
                Props.Depth = (float) Math.Floor(value/5);
                OnPropertyChanged(this.GetMemberName(vm => vm.Depth));
                OnPropertyChanged(this.GetMemberName(vm => vm.ColorIntensity));
                OnPropertyChanged(this.GetMemberName(vm => vm.Name));
            }
        }

        public Color ColorIntensity
        {
            get
            {
                var c = (byte) Convert.ToInt32(Depth);
                var result = Color.FromArgb(255, c, c, c);
                return result;
            }
        }

        public string Name
        {
            get
            {
                var pos = $" [{CenterPosition.X:0} | {CenterPosition.Y:0}]";
                var d = $" d = {Diameter:0.#}";
                var p = $" p = {Depth}";
                return "P " + _id + pos + d + p;
            }
        }
        
        public bool ShowLegend { get; private set; }

        public DeleteActionCommand DeleteCmd { get; private set; }

        public LockSelectionCommand LockSelectionCmd { get; private set; }

        #endregion

        #region Constructor

        public ActionPropertiesViewModel(FlexiWallViewModel vm)
        {
            _actionTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            _actionTimer.Tick += OnExecuteAction;
            

            _id = _globalIdCounter++;

            DeleteCmd = new DeleteActionCommand(vm);
            LockSelectionCmd = new LockSelectionCommand(this);
            _flexiVm = vm;

            ShowLegend = vm.SelectedLayeredTextureResource.ShowLegend;
            DataProvider.Instance.EventAggregatorInstance.GetEvent<ShowLegendChangedEvent>().Subscribe(OnShowLegendChanged);
        }

        private void OnShowLegendChanged(bool showLegend)
        {
            ShowLegend = showLegend;
            OnPropertyChanged(this.GetMemberName(vm => vm.ShowLegend));
        }

        #endregion

        #region Timer-Events

        private void OnExecuteAction(object sender, EventArgs e)
        {
            if (_isPushing)
                IncreaseDepth();
            if (_isPulling)
                DecreaseDepth();
        }

        #endregion

        #region IFlexiWallAction Implementation

        public void StartPush(Point startPos)
        {
            if (_isPushing)
                return;
            _isPushing = true;
            StartAction(startPos);
        }

        public void ContinuePush(Point currPos)
        {
            if (!_isPushing)
                return;

            UpdateAction(currPos);
        }

        public void StopPush(Point endPos)
        {
            if (!_isPushing)
                return;

            _isPushing = false;
            _actionTimer.Stop();

            UpdateAction(endPos);
        }

        public void StartPull(Point startPos)
        {
            if (_isPulling)
                return;
            _isPulling = true;
 
            StartAction(startPos);
        }

        public void ContinuePull(Point currPos)
        {
            if (!_isPulling)
                return;

            UpdateAction(currPos);
        }

        public void StopPull(Point endPos)
        {
            if (!_isPulling)
                return;

            _isPulling = false;
            _actionTimer.Stop();

            UpdateAction(endPos);
        }

        #endregion

        #region Auxiliary Methods

        public void StartAction(Point startPos)
        {
            _actionTimer.Start();
            Props.Center = startPos;

            _startPoint = startPos;

            OnPropertyChanged(this.GetMemberName(vm => vm.CenterPosition));
            OnPropertyChanged(this.GetMemberName(vm => vm.TransformCenterPosition));
            OnPropertyChanged(this.GetMemberName(vm => vm.Diameter));
            OnPropertyChanged(this.GetMemberName(vm => vm.Depth));
            OnPropertyChanged(this.GetMemberName(vm => vm.ColorIntensity));
            OnPropertyChanged(this.GetMemberName(vm => vm.Name));
        }

        private void UpdateAction(Point currPos)
        {
            var rVec = (currPos - _startPoint);
            var r = rVec.Length;
            Props.Diameter = 2.0 * r;
            // _props.Center = _startPoint - new Vector(r, r);

            OnPropertyChanged(this.GetMemberName(vm => vm.CenterPosition));
            OnPropertyChanged(this.GetMemberName(vm => vm.TransformCenterPosition));
            OnPropertyChanged(this.GetMemberName(vm => vm.Diameter));
            OnPropertyChanged(this.GetMemberName(vm => vm.Depth));
            OnPropertyChanged(this.GetMemberName(vm => vm.ColorIntensity));
            OnPropertyChanged(this.GetMemberName(vm => vm.Name));
        }


        protected void IncreaseDepth()
        {
            Props.Depth += 1;
            OnPropertyChanged(this.GetMemberName(vm => vm.Depth));
            OnPropertyChanged(this.GetMemberName(vm => vm.ColorIntensity));
            OnPropertyChanged(this.GetMemberName(vm => vm.Name));
        }

        protected void DecreaseDepth()
        {
            Props.Depth -= 1;
            OnPropertyChanged(this.GetMemberName(vm => vm.Depth));
            OnPropertyChanged(this.GetMemberName(vm => vm.ColorIntensity));
            OnPropertyChanged(this.GetMemberName(vm => vm.Name));
        }

        #endregion

        public void Move(Vector vector)
        {
            Props.Center += vector;
            OnPropertyChanged(this.GetMemberName(vm => vm.CenterPosition));
            OnPropertyChanged(this.GetMemberName(vm => vm.TransformCenterPosition));
            OnPropertyChanged(this.GetMemberName(vm => vm.Name));
        }

        public void Scale(int factor)
        {
            var f = factor > 0 ? 0.95 : 1.05;
            Props.Diameter *= f;

            OnPropertyChanged(this.GetMemberName(vm => vm.TransformCenterPosition));
            OnPropertyChanged(this.GetMemberName(vm => vm.Diameter));
            OnPropertyChanged(this.GetMemberName(vm => vm.Name));
        }
    }
}
