using System.Windows;
using System.Windows.Media;

namespace ZUIFramework.Model
{
    /// <summary>
    /// Representation of an ActionPoint. ActionPoint hold Information about the interactionpoint, which accrue due to deformation
    ///  of the flexiable material. Contains the necessary Data sent by FlexiWall-Project.
    /// </summary>
    public class ActionPoint
    {
        /// <summary>
        /// Diameter of an ActionPoint
        /// </summary>
        public double Diameter { get; set; }

        /// <summary>
        /// Number between 0 and 1, represent the interpolation of the Depthvalues in the Center and Border of the ActionPoint
        /// </summary>
        public double CenterOffset { get; set; }

        /// <summary>
        /// Greyscale value, which represents the Depth of the center of an ActionPoint
        /// </summary>
        public Color ColorIntensity { get; set; }

        /// <summary>
        /// Position of the Center of an ActionPoint on the Screen
        /// </summary>
        public Point CenterPoint { get; set; }

        /// <summary>
        /// 2DVector applied to the center position of an ActionPoint, if ActionPoint is moved by a user
        /// </summary>
        public Point TransformCenterPoint { get; set; }

        /// <summary>
        /// Standard Contructor without any parameters
        /// </summary>
        public ActionPoint()
        {

        }

        /// <summary>
        /// Initilize ActionPoint with needed Parameter
        /// </summary>
        /// <param name="diameter">Diameter of an ActionPoint</param>
        /// <param name="centerOffset">Number between 0 and 1, represent the interpolation of the Depthvalues in the Center and Border of the ActionPoint</param>
        /// <param name="colorIntensity">Greyscale value, which represents the Depth of the center of an ActionPoint</param>
        /// <param name="centerPoint">Position of the Center of an ActionPoint on the Screen</param>
        public ActionPoint(double diameter, double centerOffset, Color colorIntensity, Point centerPoint)
        {
            Diameter = diameter;
            CenterOffset = centerOffset;
            ColorIntensity = colorIntensity;
            CenterPoint = centerPoint;
        }
    }
}
