using System;
using System.Collections.Generic;

namespace FlexiWallWPF.Model
{
    [Serializable]
    public class LayeredTextureRepository : ITextureRepository<LayeredTextureResource>
    {
        public List<LayeredTextureResource> TextureResources { get; set; }
    }
}
