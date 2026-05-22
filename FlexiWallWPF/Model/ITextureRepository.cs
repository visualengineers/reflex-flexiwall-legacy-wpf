using System.Collections.Generic;

namespace FlexiWallWPF.Model
{
    public interface ITextureRepository<T> where T: ITextureResource
    {
        List<T> TextureResources { get; set; }
    }
}