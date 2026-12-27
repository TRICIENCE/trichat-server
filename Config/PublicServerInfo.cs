using System.Xml.Serialization;

namespace Trichat;

public class PublicServerInfo
{
    [XmlElement("country")]
    public required string CountryCode { get; set; }
    [XmlElement("territory")]
    public string? Territory { get; set; }
    
    [XmlElement("name")]
    public required string Name { get; set; }
    [XmlElement("description")]
    public required string Description { get; set; }
    [XmlElement("icon")]
    public required string IconUrl { get; set; }
    
    
}