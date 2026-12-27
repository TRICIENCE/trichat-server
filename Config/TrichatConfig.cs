using System.Xml.Serialization;

namespace Trichat.Config;

public record TrichatConfig
{
    [XmlElement("server-info")] public PublicServerInfo PublicServerInfo = new PublicServerInfo();
}