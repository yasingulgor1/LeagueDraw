using Adesso.LeagueDraw.Api;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Adesso.LeagueDraw.IntegrationTests;

public class LeagueDrawApiFixture : WebApplicationFactory<Program>
{
    private static readonly string TestDbPath = Path.Combine(Path.GetTempPath(), $"AdessoLeagueDraw_IntegrationTests_{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = $"Data Source={TestDbPath}"
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;

        foreach (var f in new[] { TestDbPath, TestDbPath + "-wal", TestDbPath + "-shm" })
        {
            try { if (File.Exists(f)) File.Delete(f); }
            catch { /* best effort */ }
        }
    }
}
