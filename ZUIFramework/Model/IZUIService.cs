using System.Windows.Media;

namespace ZUIFramework.Model
{
    /// <summary>
    /// Respresent the interface between FlexiWall-Project and ZUI-Project
    /// </summary>
    public interface IZUIService
    {
        /// <summary>
        /// Zoomable Image
        /// </summary>
        ImageSource Image { get; set; }

        /// <summary>
        /// decide whether show or not to show DepthImage in ShaderEffect
        /// </summary>
        bool ShowDepth { get; set; }

        /// <summary>
        /// hold all the Data of on ActionPoint
        /// </summary>
        ActionPoint Action { get; set; }
    }
}
