using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using Npgsql;
using System.ComponentModel;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddConsole(o =>
{
    o.LogToStandardErrorThreshold = LogLevel.Trace;
});

var connectionString = Environment.GetEnvironmentVariable("PROTEIN_DB_CONNECTION")
    ?? throw new InvalidOperationException(
        "PROTEIN_DB_CONNECTION is not set. Configure it in the MCP client's environment variables.");

builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));

builder.Services.AddHttpClient("backend", c =>
    c.BaseAddress = new Uri(
        Environment.GetEnvironmentVariable("PROTEIN_API_URL") ?? "http://localhost:5000"));

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();

[McpServerToolType]
public static class EchoTool
{
    [McpServerTool, Description("Echoes the message back to the client.")]
    public static string Echo(string message) => $"hello {message}";
}