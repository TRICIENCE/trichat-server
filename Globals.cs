using System.Collections.Concurrent;
using System.Xml.Serialization;
using Trichat.ChattingStuff;
using System.Collections.Generic;
using Trichat.Config;
using Trichat.Helpers;
using Trichat.Helpers.Trichat.ChattingStuff;

namespace Trichat;

public class Globals
{
    public static async Task Setup()
    {
        var serializer = new XmlSerializer(typeof(TrichatConfig));
        
        serializer.Serialize(Console.Out, new TrichatConfig());
    }

    public static ConcurrentList<byte[]> Codes;
    public static ConcurrentList<UInt128> BlockedIpv6;
    public static ConcurrentList<uint> BlockedIpv4;
    public static ConcurrentList<string> BannedDomains;
    public static ConcurrentList<string> BannedUsers;
}