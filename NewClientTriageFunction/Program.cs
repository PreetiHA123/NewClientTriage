using Azure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NewClientTriageFunction.Data;
using NewClientTriageFunction.Services;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices((context, services) =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        // Service principal credential used for accessing Azure resources
        var tenantId = Environment.GetEnvironmentVariable("TenantId")!;
        var clientId = Environment.GetEnvironmentVariable("ClientId")!;
        var clientSecret = Environment.GetEnvironmentVariable("ClientSecret")!;
        services.AddSingleton<ClientSecretCredential>(
            _ => new ClientSecretCredential(tenantId, clientId, clientSecret));

        // PostgreSQL via EF Core
        var pgConn = Environment.GetEnvironmentVariable("POSTGRESQLCONNSTR_AZURE_DB_CONNECTIONSTRING");
        if (!string.IsNullOrWhiteSpace(pgConn))
        {
            services.AddDbContext<TriageDbContext>(options =>
                options.UseNpgsql(pgConn));
        }

        services.AddSingleton<OnnxInferenceService>();
        services.AddScoped<ClientDataRepository>();
    })
    .Build();

host.Run();
