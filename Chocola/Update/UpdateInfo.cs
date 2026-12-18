using System.Xml.Serialization;

namespace Chocola.Update
{
    [XmlRoot("UpdateInfo")]
    public struct UpdateInfo
    {
        [XmlElement("Version")]
        public string[] Versions;

        [XmlIgnore]
        public string Version => Versions is { Length: > 0 } ? Versions[^1]?.Trim() : null;

        public string Description;
        public string PackageUrl;
        
        public static UpdateInfo Empty
        {
            get { return default(UpdateInfo); }
        }
    }
}
