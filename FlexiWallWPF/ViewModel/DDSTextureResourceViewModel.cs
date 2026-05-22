using FlexiWallWPF.Model;
using SharpDX.Direct3D11;
using UtilityLibrary.Reflection;

namespace FlexiWallWPF.ViewModel
{
    public class DDSTextureResourceViewModel : TextureResourceViewModel
    {
        private readonly Device _device;

        public Texture3D Texture { get; private set; }

        public DDSTextureResourceViewModel(ITextureResource resource, string formatString, Device device)
            : base(resource, formatString)
        {
            _device = device;
        }

        public override void Load()
        {
            var path = RetrievePath(FormatString);
            Texture = Resource.FromFile<Texture3D>(_device, path + TextureResource.Textures[0]);
            OnPropertyChanged(this.GetMemberName(vm => vm.Texture));
        }

        public override void Unload()
        {
            if (Texture == null)
                return;
            Texture.Dispose();
        }
    }
}