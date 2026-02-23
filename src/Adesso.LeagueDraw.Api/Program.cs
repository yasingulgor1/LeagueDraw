using Adesso.LeagueDraw.Application.Draw;
using Adesso.LeagueDraw.Infrastructure;

namespace Adesso.LeagueDraw.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddScoped<DrawService>();

        var app = builder.Build();
        await app.Services.EnsureDatabaseAsync();

        app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
        app.UseHttpsRedirection();
        app.MapControllers();
        await app.RunAsync();
    }
}
