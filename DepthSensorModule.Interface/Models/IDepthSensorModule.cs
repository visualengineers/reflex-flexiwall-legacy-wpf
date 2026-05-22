using Microsoft.Practices.Prism.Modularity;

namespace DepthSensorModule.Interface.Models
{
    /// <summary>
    /// Marker interface for depth sensor modules to get filtered out of the
    /// module list in summary module.
    /// </summary>
    public interface IDepthSensorModule : IModule
    {
    }
}
