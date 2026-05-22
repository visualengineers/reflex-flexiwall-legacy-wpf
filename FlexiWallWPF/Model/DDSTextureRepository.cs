using System;
using System.Collections.Generic;

namespace FlexiWallWPF.Model
{
    [Serializable]
    public class DDSTextureRepository : ITextureRepository<DDSTextureResource>
    {
        public List<DDSTextureResource> TextureResources { get; set; }
    }
}
