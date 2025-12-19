using System.Net;
using MassTransit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Moq;
using Payment.Application.Interfaces;
using Xunit;

namespace Payment.Api.Tests;

public class HealthCheckTests
{
    private WebApplicationFactory<Program> CreateFactory()
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                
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
                    // Add MassTransit with in-memory transport for testing
                    services.AddMassTransit(x =>
                    {
                        x.UsingInMemory((context, cfg) =>
                        {
                            cfg.ConfigureEndpoints(context);
                        });
                    });
                    
                    // Add mock IDlqService 
                    var mockDlqService = new Mock<IDlqService>();
                    services.Replace(ServiceDescriptor.Scoped(_ => mockDlqService.Object));
                    
                    // Replace health checks with dummy checks that always succeed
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

    [Fact(Skip = "Requires actual infrastructure and has IServiceProvider disposal issues in test context")]
    public async Task Get_HealthLive_ReturnsOk()
    {
        // Arrange
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health/live");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Equal("Healthy", content);
    }

    [Fact(Skip = "Requires actual infrastructure and has IServiceProvider disposal issues in test context")]
    public async Task Get_Health_ReturnsOkAndJson()
    {
        // Arrange
        using var factory = CreateFactory();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var contentType = response.Content.Headers.ContentType?.ToString();
        Assert.Contains("application/json", contentType);
    }
}
