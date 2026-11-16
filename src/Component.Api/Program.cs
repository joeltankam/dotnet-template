namespace Component.Api;

/// <summary>
/// Entry point for the Component Api host.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Builds and runs the web host.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var app = builder.Build();

        app.MapGet("/", () => "Component.Api");

        app.Run();
    }
}
