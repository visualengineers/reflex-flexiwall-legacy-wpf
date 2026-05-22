using DepthSensorModule.Interface.EventArgs;
using DepthSensorModule.Interface.Models;

namespace DepthSensorModule.Summary.Models
{
    public interface IDepthFrameDataProcessor
    {
        DepthFrameProperties ProcessDepthImage(DepthFrameUpdatedEventArgs args, FrameDataProcessingProperties processingProperties);
    }
}
