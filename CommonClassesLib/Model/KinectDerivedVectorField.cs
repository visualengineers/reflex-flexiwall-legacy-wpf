using System.Collections.Generic;
using System.Linq;
using CommonClassesLib.Util;
using SharpDX;

namespace CommonClassesLib.Model
{
    /// <summary>
    /// VectorField derived from Kinect Depth Image through differentiation
    /// </summary>
    public class KinectDerivedVectorField
    {
        private readonly float[,] _x;
        private readonly float[,] _y;
        private readonly float[,] _depth;

        /// <summary>
        /// Size of Mask to differentiate
        /// </summary>
        public VectorFieldMaskSize MaskSize { get; private set; }
        /// <summary>
        /// Width of VectorField
        /// </summary>
        public int SizeX { get; private set; }
        /// <summary>
        /// Height of VectorField
        /// </summary>
        public int SizeY { get; private set; }

        /// <summary>
        /// Grade of Opposition of opposing Vectors at the Extrema, the lower the more opposing they are
        /// </summary>
        public float MaxEpsilon { get; set; }

        /// <summary>
        /// Confidence in Extremum
        /// </summary>
        public int Confidence { get; set; }

        /// <summary>
        /// Maximal Length of opposing Vectors at the Extrema (Second derivate)
        /// </summary>
        public float MaxVectorLength { get; set; }

        /// <summary>
        /// Mimimal Length of opposing Vectors at the Extrema (Second derivate)
        /// </summary>
        public float MinVectorLength { get; set; }

        private List<Vector4D> _vlist = new List<Vector4D>();


        /// <summary>
        /// Pixels to Skip, should be imagewidth divided by vectorfield width
        /// </summary>
        public int Skip { get; private set; }

        /// <summary>
        /// VectorField derived from Kinect Depth Image through differentiation
        /// </summary>
        /// <param name="sizex">Width of VectorField</param>
        /// <param name="sizey">Height of VectorField</param>
        /// <param name="skip">Pixels to Skip, should be imagewidth divided by vectorfield width</param>
        /// <param name="maskSize">Size of Mask to differentiate</param>
        public KinectDerivedVectorField(int sizex, int sizey, int skip, VectorFieldMaskSize maskSize)
        {
            MaxEpsilon = 1;
            Confidence = 10;
            MaxVectorLength = 1000;
            MinVectorLength = 3;
            MaskSize = maskSize;
            Skip = skip;
            SizeX = sizex;
            SizeY = sizey;
            _y = new float[SizeX, SizeY];
            _x = new float[SizeX, SizeY];
            _depth = new float[SizeX, SizeY];

            // Initialize Vector Field
            for (var i = 0; i < SizeX; i++)
            {
                for (var j = 0; j < SizeY; j++)
                {
                    _x[i, j] = 0;
                    _y[i, j] = 0;
                    _depth[i, j] = 0;
                }
            }
        }

        /// <summary>
        /// Get direction Vector of derivate at Position
        /// </summary>
        /// <param name="x">x Position</param>
        /// <param name="y">y Position</param>
        /// <returns></returns>
        public Vector2 GetVectorAt(int x, int y)
        {
            return new Vector2(_x[x,y], _y[x,y]);
        }

        /// <summary>
        /// Get Depth at Position in Vectorfield
        /// </summary>
        /// <param name="x">x Position</param>
        /// <param name="y">y Position</param>
        /// <returns></returns>
        public float GetDepthAt(int x, int y)
        {
            return _depth[x,y];
        }

        //TODO: Get Minimums and Maximums in Vector Feld 
        /// <summary>
        /// Returns a List of Vector2 Items, which represent the position of all teh Minima and Maxima
        /// </summary>
        /// <param name="resolution">Step size to differentiate the vectorfield</param>
        /// <returns></returns>
        public List<Vector4D> GetExtremumList()
        {
            //definiere den Interaktionsrand der ignoriert werden soll
            const int interactionBorder = 15;
            // Calculate EXTRE - MUMS!
            if (_vlist == null)
                return null;

            _vlist.ForEach(i => i.Confidence = i.Confidence - 1);
            var vlistremove = _vlist.Where(vector4 => vector4.Confidence < 1).ToList();
            vlistremove.ForEach(i => _vlist.Remove(i));

            const int epsilon = 2;
            for (var i = 1+interactionBorder; i < SizeX-1-interactionBorder; i++)
            {
                for (var j = 1+interactionBorder; j < SizeY-1-interactionBorder; j++)
                {
                    // Einfache Differenz
                    var a = GetVectorAt(i - 1, j);
                    var b = GetVectorAt(i+1, j);
                    var c = GetVectorAt(i, j-1);
                    var d = GetVectorAt(i, j+1);
                    var length = (a.Length() + b.Length() + c.Length() + d.Length())/4;
                    if (length > MaxVectorLength || length < MinVectorLength) continue;
                    a.Normalize();
                    b.Normalize();
                    c.Normalize();
                    d.Normalize();
                    if ((a + b).Length() < MaxEpsilon && ((c + d).Length() < MaxEpsilon))
                    {
                        var maxdepth = _depth[i, j];
                        var x = i;
                        var y = j;
                        for (var k = -epsilon; k <= epsilon*2; k++)
                        {
                            for (var l = -epsilon; l <= epsilon*2; l++)
                            {
                                if (a.X > 0)
                                {
                                    if (_depth[i + k, j + l] > maxdepth)
                                    {
                                        maxdepth = _depth[i + k, j + l];
                                        x = i + k;
                                        y = j + l;
                                    }
                                }
                                else
                                {
                                    if (_depth[i + k, j + l] < maxdepth)
                                    {
                                        maxdepth = _depth[i + k, j + l];
                                        x = i + k;
                                        y = j + l;
                                    }
                                }
                            }
                        }
                        var vec = new Vector4D(x*Skip, y*Skip, _depth[x, y], Confidence);
                        //var vec2 =
                        //    _vlist.FirstOrDefault(
                        //        item =>
                        //            (item.X > (x - epsilon)*Skip || item.X < (x + epsilon)*Skip ||
                        //            item.Y > (y - epsilon)*Skip || item.Y < (y + epsilon)*Skip) && item.Confidence >Confidence-2);

                        //if (vec2 == null)
                        //{
                        _vlist.Add(vec);
                        //}
                        //else
                        //{
                        //    vec2.Confidence = Confidence;
                        //}
                    }
                }
            }
            if (_vlist.Count > 20)
            {
                _vlist.RemoveRange(19, _vlist.Count - 20);
            }
            return _vlist;
        }

        /// <summary>
        /// set directional vector and depth at position of vectorfield
        /// </summary>
        /// <param name="x">x position</param>
        /// <param name="y">y position</param>
        /// <param name="depth">depth value</param>
        /// <param name="vector">directional vector</param>
        public void SetVectorAt(int x, int y, float depth, Vector2 vector)
        {
            _y[x,y] = vector.Y;
            _x[x,y] = vector.X;
            _depth[x, y] = depth;
        }
    }
}
