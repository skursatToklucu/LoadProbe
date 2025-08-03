using System.Diagnostics;
using System.Text.Json;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddOpenTelemetry()                  // ← eskisi yerine
    .WithMetrics(b =>
    {
        b.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("LoadProbe.Api"))
         .AddAspNetCoreInstrumentation()
         .AddHttpClientInstrumentation()
         .AddPrometheusExporter();
    });
var app = builder.Build();

app.MapPrometheusScrapingEndpoint("/metrics");
app.MapGet("/health", () => Results.Ok("OK"));
app.MapPost("/echo", async (HttpContext ctx) =>
{
    using var reader = new StreamReader(ctx.Request.Body);
    var body = await reader.ReadToEndAsync();
    return Results.Text(body, "application/json");
});
app.MapPost("/bulk", async (HttpContext ctx) =>
{
    ctx.Request.EnableBuffering();
    using var sr = new StreamReader(ctx.Request.Body);
    var content = await sr.ReadToEndAsync();
    int count = content.Trim().StartsWith("[")
        ? JsonSerializer.Deserialize<JsonElement>(content).GetArrayLength()
        : content.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
    return Results.StatusCode(202);
});
app.MapGet("/work", (int ms, bool cpu = false, bool mem = false) =>
{
    if (cpu)
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < ms) { }
    }
    if (mem)
    {
        _ = new byte[ms * 1000];
    }
    return Results.Ok(new { ms, cpu, mem });
});
app.Run();
