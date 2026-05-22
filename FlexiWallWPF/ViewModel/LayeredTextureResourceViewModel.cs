using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CommonClassesLib.Util;
using FlexiWallWPF.Event;
using FlexiWallWPF.Model;
using UtilityLibrary.Reflection;

namespace FlexiWallWPF.ViewModel
{
    public class LayeredTextureResourceViewModel : TextureResourceViewModel
    {
        private readonly List<ImageSource> _textures;

        public List<ImageSource> Textures
        {
            get { return _textures; }
        }

        public LayeredTextureResourceViewModel(ITextureResource resource, string formatString)
            : base(resource, formatString)  
        {
            _textures = new List<ImageSource>();
            OnPropertyChanged(this.GetMemberName(vm => vm.Textures));
        }

        public override void Load()
        {
            var path = RetrievePath(FormatString);

            // TODO: Load should be done elsewhere --> are dds textures loaded this way ? are they of type ImageSource ?
            TextureResource.Textures.ForEach(img =>
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnDemand;
                bmp.UriSource = new Uri(path + img, UriKind.Relative);
                bmp.EndInit();
                bmp.Freeze();
                _textures.Add(bmp);
            });
            
            DataProvider.Instance.EventAggregatorInstance.GetEvent<ShowLegendChangedEvent>().Publish(ShowLegend);
        }

        public override void Unload()
        {
            _textures.Clear();
        }
    }
}
