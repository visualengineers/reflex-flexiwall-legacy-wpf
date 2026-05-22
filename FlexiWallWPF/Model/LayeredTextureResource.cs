using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FlexiWallWPF.Model
{
    [Serializable]
    public class LayeredTextureResource : ITextureResource
    {
        [XmlArray(IsNullable = false)]
        public List<string> Formats { get; set; }

        public List<string> Textures { get; set; }

        [XmlAttribute]
        public string Name { get; set; }

        [XmlAttribute]
        public string Folder { get; set; }

        [XmlAttribute]
        public bool ShowLegend { get; set; }
    }
}
