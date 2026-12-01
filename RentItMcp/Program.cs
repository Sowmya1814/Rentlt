using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Net.Http.Headers;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();

[McpServerToolType]
public static class RentItTools
{
    private static readonly HttpClient Client = new()
    {
        BaseAddress = new Uri("http://localhost:5236/"),
        Timeout = TimeSpan.FromSeconds(30)
    };

    [McpServerTool]
    [Description("Retrieve equipment listings from RentIt.")]
    public static Task<string> GetEquipmentListings()
    {
        return GetData("api/listing/Equipments");
    }

    [McpServerTool]
    [Description("Retrieve bookings. Requires administrator access.")]
    public static Task<string> GetBookings()
    {
        return GetData("api/booking/Bookings");
    }

    [McpServerTool]
    [Description("Retrieve relevant RentIt project documentation to answer questions.")]
    public static string SearchDocumentation(string query)
    {
        var path = @"E:\RentIt\README.md";

        if (!File.Exists(path))
            return "Documentation not found.";

        var keywords = query.Split(
            ' ', StringSplitOptions.RemoveEmptyEntries);

        var results = File.ReadAllLines(path)
            .Select(line => new
            {
                Line = line,
                Score = keywords.Count(word =>
                    line.Contains(word,
                        StringComparison.OrdinalIgnoreCase))
            })
            .Where(item => item.Score > 0)
            .OrderByDescending(item => item.Score)
            .Take(15)
            .Select(item => item.Line);

        var context = string.Join("\n", results);

        return string.IsNullOrWhiteSpace(context)
            ? "No relevant documentation found."
            : context;
    }

    private static async Task<string> GetData(string endpoint)
    {
        var token = Environment.GetEnvironmentVariable(
            "RENTIT_API_TOKEN")?.Trim();

        Console.Error.WriteLine(
            $"JWT length: {token?.Length ?? 0}, " +
            $"Segments: {token?.Split('.').Length ?? 0}");

        if (string.IsNullOrWhiteSpace(token))
            return "Authentication required.";

        if (token.Split('.').Length != 3)
            return "Invalid JWT token format.";

        using var request = new HttpRequestMessage(
            HttpMethod.Get, endpoint);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        try
        {
            using var response = await Client.SendAsync(request);

            Console.Error.WriteLine(
                $"API Status: {(int)response.StatusCode}");

            if (!response.IsSuccessStatusCode)
                return $"API request failed: {(int)response.StatusCode}";

            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException)
        {
            return "RentIt API is unavailable.";
        }
        catch (TaskCanceledException)
        {
            return "RentIt API request timed out.";
        }
    }
}