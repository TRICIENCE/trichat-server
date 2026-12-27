using Trichat.ChattingStuff;

namespace Trichat;

public class Globals
{
    public static async Task Setup()
    {
        
    }

    public static List<byte[]> Codes;
    public static List<UInt128> BlockedIpv6;
    public static List<uint> BlockedIpv4;
    public static List<string> BannedDomains;
    public static List<string> BannedUsers;

    public static List<Channel> Channels;
}