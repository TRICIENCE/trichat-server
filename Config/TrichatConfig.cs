using System.Xml.Serialization;

namespace Trichat;

public record TrichatConfig
{
    [XmlElement("server-info")]
    public required PublicServerInfo PublicServerInfo { get; set; }
}