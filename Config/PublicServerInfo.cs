using System.Xml.Serialization;

namespace Trichat.Config;

public class PublicServerInfo
{
    [XmlElement("country")] public string CountryCode = "US";
    [XmlElement("territory")] public string Territory = "DC";

    [XmlElement("name")] public string Name = "MyCoolILMPNode";
    [XmlElement("description")] public string Description = "";
    [XmlElement("icon")] public string IconUrl = "";

    [XmlElement("supports-hosted-dms")] public bool SupportsHostedDms = false;
    [XmlElement("supports-hosted-resources")] public bool SupportsHostedResources = true;
    [XmlElement("hosted-resources-upload-endpoint")] public string HostedResourcesUploadEndpoint = "/upload";
}