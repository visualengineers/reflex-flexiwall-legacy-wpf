using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FlexiWallWPF.Model
{
    [Serializable]
    public class DDSTextureResource : ITextureResource
    {
        #region Fields

        [XmlIgnore]
        private string _texture;

        #endregion

        #region Properties

        [XmlAttribute]
        public string Texture
        {
            get { return _texture; }
            set
            {
                _texture = value;
                Textures.Clear();
                Textures.Add(value);
            }
        }

        [XmlIgnore]
        public List<string> Formats { get; private set; }

        public List<string> Textures { get; private set; }

        [XmlAttribute]
        public string Name { get; set; }

        [XmlAttribute]
        public string Folder { get; set; }

        [XmlAttribute]
        public bool ShowLegend { get; set; }

        #endregion

        #region Constructor

        public DDSTextureResource()
        {
            Textures = new List<string>();
            Formats = new List<string> { "3DTexture" };
        }

        #endregion


    }
}
