using System.Collections.Generic;

namespace FlexiWallWPF.Model
{
    /// <summary>
    /// 
    /// </summary>
    public interface ITextureResource
    {
        List<string> Formats { get; }

        List<string> Textures { get; }

        string Name { get; set; }

        string Folder { get; set; }

        bool ShowLegend { get; set; }
    }
}
