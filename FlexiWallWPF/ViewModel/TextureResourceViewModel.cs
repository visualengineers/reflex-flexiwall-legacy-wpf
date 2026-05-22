using FlexiWallWPF.Model;
using UtilityLibrary.Reflection;
using UtilityLibrary.ViewModel;

namespace FlexiWallWPF.ViewModel
{
    public abstract class TextureResourceViewModel : BaseViewModel
    {
        #region Fields

        protected readonly ITextureResource TextureResource;
        protected readonly string FormatString;

        #endregion

        #region Properties

        public string Title
        {
            get { return TextureResource.Name; }
        }

        public bool ShowLegend
        {
            get { return TextureResource.ShowLegend; }
        }

        #endregion

        #region Constructor

        public TextureResourceViewModel(ITextureResource resource, string formatString)
        {
            TextureResource = resource;
            FormatString = formatString;

            OnPropertyChanged(this.GetMemberName(vm => vm.Title));
            OnPropertyChanged(this.GetMemberName(vm => vm.ShowLegend));
            
        }

        #endregion

        #region abstract Methods

        public abstract void Load();

        public abstract void Unload();

        #endregion

        #region Auxiliary Methods

        protected string RetrievePath(string format)
        {
            var idx = TextureResource.Formats.Contains(format) ? TextureResource.Formats.IndexOf(format) : 0;

            var fn = TextureResource.Folder + "/" + TextureResource.Formats[idx] + "/";

            return fn;
        }

        #endregion
    }
}
