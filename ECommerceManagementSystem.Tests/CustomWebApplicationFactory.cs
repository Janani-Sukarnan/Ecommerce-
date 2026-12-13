
using ECommerceManagementSystem.API.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ECommerceManagementSystem.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly Dictionary<string, string?> _originalEnvironment = new()
    {
        ["ConnectionStrings__DefaultConnection"] =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection"),
        ["Jwt__Key"] = Environment.GetEnvironmentVariable("Jwt__Key"),
        ["Jwt__Issuer"] = Environment.GetEnvironmentVariable("Jwt__Issuer"),
        ["Jwt__Audience"] = Environment.GetEnvironmentVariable("Jwt__Audience"),
        ["Admin__Email"] = Environment.GetEnvironmentVariable("Admin__Email"),
        ["Admin__Password"] = Environment.GetEnvironmentVariable("Admin__Password")
    };

    private readonly string _databaseName = $"ECommerceTests_{Guid.NewGuid()}";

    public CustomWebApplicationFactory()
    {
        // Startup requires a connection string.
        // The actual test database is replaced with InMemory below.
        Environment.SetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection",
            "Server=(localdb)\\MSSQLLocalDB;Database=ECommerceIntegrationTests;Trusted_Connection=True;TrustServerCertificate=True;");

        Environment.SetEnvironmentVariable(
            "Jwt__Key",
            "VGhpc0lzQVRlc3RPbmx5S2V5Rm9ySldUVmFsaWRhdGlvbiEhISE=");

        Environment.SetEnvironmentVariable(
            "Jwt__Issuer",
            "ECommerceTestIssuer");

        Environment.SetEnvironmentVariable(
            "Jwt__Audience",
            "ECommerceTestAudience");

        Environment.SetEnvironmentVariable(
            "Admin__Email",
            "admin@test.local");

        Environment.SetEnvironmentVariable(
            "Admin__Password",
            "TestAdmin@12345");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ApplicationDbContext>();
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase(_databaseName);

                options.ConfigureWarnings(warnings =>
                    warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var setting in _originalEnvironment)
            {
                Environment.SetEnvironmentVariable(
                    setting.Key,
                    setting.Value);
            }
        }

        base.Dispose(disposing);
    }
}
