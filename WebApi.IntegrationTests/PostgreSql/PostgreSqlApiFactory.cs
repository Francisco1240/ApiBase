using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace WebApi.IntegrationTests.PostgreSql;

internal sealed class PostgreSqlApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Production prevents Program from applying migrations or loading Development User Secrets.
        builder.UseEnvironment("Production");
        builder.UseSetting("DbProvider", "postgresql");
        builder.UseSetting("ConnectionStrings:Database", connectionString);
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["DbProvider"] = "postgresql",
                ["ConnectionStrings:Database"] = connectionString
            }));
    }
}
