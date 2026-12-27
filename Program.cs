using Microsoft.AspNetCore.Mvc;
using Trichat;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseWebSockets();

await Globals.Setup();

app.Map("/", async (HttpContext context) => Endpoints.Chat);

app.MapPost(
    "/incoming",
    async (
        HttpContext context,
        [FromHeader(Name = "X-ILMP-Domain")] string ilmpDomain,
        [FromHeader(Name = "X-ILMP-Username")] string username
    ) => Endpoints.Incoming
);

app.MapGet("/", async (HttpContext context) =>
{
    context.Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
    context.Response.Headers.Allow = "CONNECT";
    await context.Response.WriteAsync("""
                                      <!DOCTYPE html>
                                      <html lang="en">
                                        <head>
                                            <title>Trichat</title>
                                        </head>
                                        <body>
                                            <h1>this endpoint is not for web browsers, sorry :(</h1>
                                        </body>
                                      </html>
                                      """);
});

app.Run();