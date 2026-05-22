using System;
using System.Windows;
using System.Windows.Media;
using UtilityLibrary.ViewModel;

namespace FastDrawingUtilityLibrary
{
    public class VectorData : BaseViewModel
    {
        Color _color;
        Point _start, _end;
        string _id;

        public Color Color
        {
            set
            {
                if (_color == value) 
                    return;
                _color = value;
                OnPropertyChanged("Color");
            }
            get { return _color; }
        }

        public Point Start
        {
            set
            {
                if (Math.Abs(_start.X - value.X) < Double.Epsilon && Math.Abs(_start.Y - value.Y) < Double.Epsilon) 
                    return;
                _start = value;
                OnPropertyChanged("Start");
            }
            get { return _start; }
        }

        public Point End
        {
            set
            {
                if (Math.Abs(_end.X - value.X) < Double.Epsilon && Math.Abs(_end.Y - value.Y) < Double.Epsilon) 
                    return;
                _end = value;
                OnPropertyChanged("End");
            }
            get { return _end; }
        }

        public string Id
        {
            set
            {
                if (_id == value) 
                    return;
                _id = value;
                OnPropertyChanged("Id");
            }
            get { return _id; }
        }
    }
}