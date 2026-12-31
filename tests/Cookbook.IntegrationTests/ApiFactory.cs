using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace Cookbook.IntegrationTests;

/// <summary>Avvia l'API contro un PostgreSQL temporaneo in Docker, con le stesse migrazioni della produzione.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _mediaDir = Path.Combine(Path.GetTempPath(), "cookbook-tests-" + Guid.NewGuid().ToString("N"));
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        Environment.SetEnvironmentVariable("ConnectionStrings__Default", _postgres.GetConnectionString());
        Environment.SetEnvironmentVariable("Storage__MediaPath", _mediaDir);
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
        try { Directory.Delete(_mediaDir, true); } catch (IOException) { }
    }
}
