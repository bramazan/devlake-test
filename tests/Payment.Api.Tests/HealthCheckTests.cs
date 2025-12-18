using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Xunit;

namespace Payment.Api.Tests;

public class HealthCheckTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HealthCheckTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, config) =>
            {
                // Override configuration to use in-memory/test values
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=test;Username=test;Password=test",
                    ["ConnectionStrings:Redis"] = "localhost:6379",
                    ["RabbitMQ:HostName"] = "localhost",
                    ["RabbitMQ:Port"] = "5672",
                    ["RabbitMQ:UserName"] = "guest",
                    ["RabbitMQ:Password"] = "guest",
                    ["HealthChecksUI:UseInMemoryStorage"] = "true",
                    ["HealthChecksUI:Enable"] = "false"
                }!);
            });
            
            builder.ConfigureTestServices(services =>
            {
                // Replace health checks with dummy checks that always succeed
                var healthCheckDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(HealthCheckService));
                if (healthCheckDescriptor != null)
                {
                    services.Remove(healthCheckDescriptor);
                }

                services.AddHealthChecks()
                    .AddCheck("dummy", new HealthyCheck(), tags: new[] { "ready", "db", "redis" });
            });
        });
    }

    private class HealthyCheck : IHealthCheck
    {
        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(HealthCheckResult.Healthy());
        }
    }

    [Fact]
    public async Task Get_HealthLive_ReturnsOk()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health/live");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Equal("Healthy", content);
    }

    [Fact]
    public async Task Get_Health_ReturnsOkAndJson()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var contentType = response.Content.Headers.ContentType?.ToString();
        Assert.Contains("application/json", contentType);
    }
}
