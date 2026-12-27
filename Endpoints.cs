using System.Buffers.Binary;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;

namespace Trichat;

public static class Endpoints
{
    public static async Task Chat(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest) { context.Response.StatusCode = 400; return; }
        using var sock = await context.WebSockets.AcceptWebSocketAsync();
    
        var code = new byte[64];
        var res = await sock.ReceiveAsync(code, CancellationToken.None);

        if (!Globals.Codes.Contains(code))
        {
            await sock.CloseAsync(WebSocketCloseStatus.PolicyViolation, "Unauthorized", CancellationToken.None);
        }

        Globals.Codes.Remove(code);
    }

    public static async Task Incoming(HttpContext context, string ilmpDomain, string username)
    {
        var remoteIp = context.Connection.RemoteIpAddress;
        if (remoteIp == null)
        {
            context.Response.StatusCode = 500;
            return;
        }

        var bytes = remoteIp.GetAddressBytes();
        if (BitConverter.IsLittleEndian)
        {
            bytes = [.. bytes.Reverse()];
        }

        switch (remoteIp.AddressFamily)
        {
            case AddressFamily.InterNetwork:
            {
                if (Globals.BlockedIpv4.Contains(BitConverter.ToUInt32(bytes, 0)))
                {
                    context.Response.StatusCode = 403;
                    return;
                }

                break;
            }
            case AddressFamily.InterNetworkV6:
            {
                if (Globals.BlockedIpv6.Contains(BinaryPrimitives.ReadUInt128BigEndian(bytes)))
                {
                    context.Response.StatusCode = 403;
                    return;
                }

                break;
            }
            default:
                context.Response.StatusCode = 400;
                return;
        }

        if (Globals.BannedDomains.Contains(ilmpDomain.ToLowerInvariant()))
        {
            context.Response.StatusCode = 403;
            return;
        }

        if (Globals.BannedUsers.Contains(username.ToLowerInvariant() + "@" + ilmpDomain.ToLowerInvariant()))
        {
            context.Response.StatusCode = 403;
            return;
        }

        var code = RandomNumberGenerator.GetBytes(64);
    
        Globals.Codes.Add(code);

        context.Response.StatusCode = 200;
        await context.Response.Body.WriteAsync(code, 0, code.Length);

        context.Response.OnCompleted(async () =>
        {
            await Task.Delay(60000);
            Globals.Codes.Remove(code);
        });
    }
}