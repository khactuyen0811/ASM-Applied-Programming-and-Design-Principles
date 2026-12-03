using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Domain.Abstractions;

namespace SIMS.Tests.Integration;

public sealed class SimsWebApplicationFactory : WebApplicationFactory<SIMS.Program>
{
    private readonly string _dataDirectory;
    private readonly string? _previousDataDirectory;

    public SimsWebApplicationFactory()
    {
        _dataDirectory = Path.Combine(Path.GetTempPath(), "sims-it-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dataDirectory);

        _previousDataDirectory = Environment.GetEnvironmentVariable("Sims__DataDirectory");
        Environment.SetEnvironmentVariable("Sims__DataDirectory", _dataDirectory);

        using var scope = Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
        seeder.SeedAsync().GetAwaiter().GetResult();
    }

    public string DataDirectory => _dataDirectory;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Sims:DataDirectory"] = _dataDirectory
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Environment.SetEnvironmentVariable("Sims__DataDirectory", _previousDataDirectory);

            try
            {
                if (Directory.Exists(_dataDirectory))
                {
                    Directory.Delete(_dataDirectory, recursive: true);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        base.Dispose(disposing);
    }
}

[CollectionDefinition("SimsIntegration")]
public sealed class SimsIntegrationCollection : ICollectionFixture<SimsWebApplicationFactory>
{
}
