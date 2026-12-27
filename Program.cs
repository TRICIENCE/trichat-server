using System.Buffers.Binary;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Trichat;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseWebSockets();

app.Map("/", async (HttpContext context) => Endpoints.Chat);

app.MapPost(
    "/incoming",
    async (
        HttpContext context,
        [FromHeader(Name = "X-ILMP-Domain")] string ilmpDomain,
        [FromHeader(Name = "X-ILMP-Username")] string username
    ) => Endpoints.Incoming
);

app.Run();