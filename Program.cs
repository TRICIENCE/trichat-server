using System.Buffers.Binary;
using System.Net.Sockets;
using System.Net.WebSockets;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseWebSockets();

var codes = new List<long>();
var blockedIpv6 = new List<UInt128> {};
var blockedIpv4 = new List<uint> {};

async Task<WebSocketReceiveResult> Receive(WebSocket sock, byte[] buf)
{
    return await sock.ReceiveAsync(buf, CancellationToken.None);
}



app.Map("", async ctx =>
{
    if (!ctx.WebSockets.IsWebSocketRequest) { ctx.Response.StatusCode = 400; return; }
    using var sock = await ctx.WebSockets.AcceptWebSocketAsync();
    
    var responseBuffer = new byte[1024];
    var res = await Receive(sock, responseBuffer);
});

app.MapPost("/incoming", async (
    [FromHeader(Name = "X-Ilmp-Domain")] string ilmpDomain,
    [FromHeader(Name = "X-Username")] string username,
    HttpContext context) =>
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

    if (remoteIp.AddressFamily == AddressFamily.InterNetwork)
    {
        if (blockedIpv4.Contains(BitConverter.ToUInt32(bytes, 0)))
        {
            context.Response.StatusCode = 403;
            return;
        }
    } else if (remoteIp.AddressFamily == AddressFamily.InterNetworkV6)
    {
        if (blockedIpv6.Contains(BinaryPrimitives.ReadUInt128BigEndian(bytes)))
        {
            context.Response.StatusCode = 403;
            return;
        }
    }
    else
    {
        context.Response.StatusCode = 400;
        return;
    }
});

app.Run();