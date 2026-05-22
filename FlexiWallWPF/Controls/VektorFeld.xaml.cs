using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using FastDrawingUtilityLibrary;
using FlexiWallWPF.Util;
using FlexiWallWPF.ViewModel;
using KinectLib.Event;
using Color = System.Windows.Media.Color;
using Point = System.Windows.Point;

namespace FlexiWallWPF.Controls
{
    /// <summary>
    /// Interaktionslogik für VektorFeld.xaml
    /// </summary>
    public partial class VektorFeld
    {
        private FlexiWallViewModel _context;
        private int _modVec;

        public VektorFeld()
        {
            InitializeComponent();
        }

        private void UpdateVectors(object sender, KinectFrameEventArgs e)
        {
            if (_context == null)
                return;

            _modVec++;

            if (_modVec % 5 != 0)
                return;

            _modVec = 0;

            var field = e.FrameProperties.VectorField;
            DrawingCanvas.Children.Clear();

            // var scale = DepthInteractionProcessor.ComputePositionScale(e.FrameData.Width, e.FrameData.Height);

            if (_context.ShowVectorField)
            {
                var vis = new List<VectorData>();

                for (var x = 0; x < field.SizeX - 1; x++)
                {
                    for (var y = 0; y < field.SizeY - 1; y++)
                    {
                        
                        

                        var point = field.GetVectorAt(x, y);
                        var depth = field.GetDepthAt(x, y);

                        // var calibratedPosition = _context.Calibration.ConvertKinectToProjector(new Point3D(point.X, point.Y, depth, 0));

                        //point = new Vector2(Convert.ToSingle(calibratedPosition.X), Convert.ToSingle(calibratedPosition.Y));

                        var tmp = point;
                        tmp.Normalize();
                        // TODO: find right length to show vectors
                        point = point.Length()/3 > 8 ? tmp * 8 : point/3;
                        var vp = new VectorPoint(x * field.Skip, y * field.Skip, point);

                        var start =_context.Calibration.ConvertKinectToProjector(new Point3D(vp.StartX, vp.StartY, depth, 0));  // new Vector2(vp.StartX, vp.StartY);

                        var end = _context.Calibration.ConvertKinectToProjector(new Point3D(vp.EndX, vp.EndY, depth, 0));// new Vector2(vp.EndX, vp.EndY);

                        point.Normalize();

                        var xc = point.X * 128;
                        var yc = point.Y * 128;
                        var r = (byte)(128 + xc);
                        var g = (byte)(128 + yc);
                        var b = (byte)Math.Abs(xc + yc);

                        vis.Add(new VectorData { Color = Color.FromRgb(r,g,b), Start = new Point(start.X, start.Y), End = new Point(end.X, end.Y), Id =
                            $"[{x} | {y}]"
                        });
                    }
                }

                VectorVisuals.ItemsSource = vis;
            }
            else
            {
                VectorVisuals.ItemsSource = null;
            }


            //if (_context.ShowVectorField)
            //{

            //    for (int x = 0; x < field.SizeX - 1; x += 2)
            //    {
            //        for (int y = 0; y < field.SizeY - 1; y += 2)
            //        {
            //            var point = field.GetVectorAt(x, y);
            //            var vp = new VectorPoint(x * field.Skip, y * field.Skip, point);

            //            var start = _context.KinectVm.ComputeScaledKinectPosition(new Vector2D(vp.StartX, vp.StartY));
            //            var end = _context.KinectVm.ComputeScaledKinectPosition(new Vector2D(vp.EndX, vp.EndY));

            //            Line li = new Line();
            //            li.X1 = start.X;
            //            li.X2 = end.X;
            //            li.Y1 = start.Y;
            //            li.Y2 = end.Y;
            //            point.Normalize();
            //            float xc = point.X * 128;
            //            float yc = point.Y * 128;
            //            byte r = (byte)(128 + xc);
            //            byte g = (byte)(128 + yc);
            //            byte b = (byte)Math.Abs(xc + yc);

            //            li.Stroke = new SolidColorBrush(Color.FromRgb(r, g, b));
            //            li.StrokeThickness = 1;
            //            DrawingCanvas.Children.Add(li);
            //        }
            //    }
            //}

            if (_context.ShowExtrema && field != null)
            {
                var veclist = field.GetExtremumList();
                var i = 0;
                foreach (var vector4 in veclist)
                {
                    var eelipse = new Ellipse();
                    eelipse.Width = 10;
                    eelipse.Height = 10;

                    // color: 0-127 : r = 255 -> 0, g = 0 -> 255, b = 0; 128-255: r = 0, g = 255 -> 0, b = 0 -> 255

                    var rInt = (vector4.Depth < 127 ? 255 - vector4.Depth * 2 : 0);
                    var gInt = (vector4.Depth < 127 ? vector4.Depth * 2 : 255 - (vector4.Depth * 2 - 255));
                    var bInt = (vector4.Depth > 127 ? (vector4.Depth - 127) * 2 : 0);

                    rInt = rInt < 0 ? 0 : rInt > 255 ? 255 : rInt;
                    gInt = gInt < 0 ? 0 : gInt > 255 ? 255 : gInt;
                    bInt = bInt < 0 ? 0 : bInt > 255 ? 255 : bInt;

                    var r = (byte)rInt;
                    var g = (byte)gInt;
                    var b = (byte)bInt;

                    eelipse.Fill = new SolidColorBrush(Color.FromRgb(r, g, b));
                    var pos = _context.Calibration.ConvertKinectToProjector(new Point3D(vector4.X, vector4.Y, vector4.Depth, 0));
                    var rt = new TranslateTransform(pos.X - 5, pos.Y - 20);
                    eelipse.RenderTransform = rt;

                    var tb = new TextBlock();
                    tb.Text = $"[{pos.X: 0.00} | {pos.Y: 0.00} | {vector4.Depth: 0.00}]";
                    tb.Margin = new Thickness(-50, 20, 0, 0);
                    tb.RenderTransform = rt;

                    DrawingCanvas.Children.Add(eelipse);
                    DrawingCanvas.Children.Add(tb);

                }
            }
        }

        private void OnContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (_context != null)
            {
                _context.KinectVm.Sensor.DepthFrameProcessed -= UpdateVectors;
            }

            _context = DataContext as FlexiWallViewModel;
            if (_context != null)
            {
                _context.KinectVm.Sensor.DepthFrameProcessed += UpdateVectors;
            }
        }
    }
}
