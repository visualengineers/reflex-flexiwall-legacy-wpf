using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;

namespace ZUIFramework
{
    /// <summary>
    /// The main class which initialize the framework
    /// </summary>
    [Module(ModuleName = "ZUIFramework")]
    public class ZUIModule : IModule
    {
        /// <summary>
        /// Hold information about all parts of the main window. Can add and replace given Region by new ones
        /// </summary>
        public RegionManager Manager;

        /// <summary>
        /// Basic Constructor which injects a RegionManager from outside
        /// </summary>
        /// <param name="manager">RegionManager from FlexiWall-project</param>
        public ZUIModule(RegionManager manager)
        {
            this.Manager = manager;
        }

        /// <summary>
        /// Called when module is loaded
        /// Change Content of the Region "ZoomRegion" in the main window
        /// </summary>
        public void Initialize()
        {
            Manager.RegisterViewWithRegion("ZoomRegion", typeof(Views.ZoomLens));
        }
    }
}
