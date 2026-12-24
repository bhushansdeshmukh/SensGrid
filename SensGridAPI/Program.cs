using LazyCache;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SensGrid.src.Entities;
using SensGrid.src.Services;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((context, services) =>
    {
        services.AddDbContext<SensgridContext>(options =>
        {
            var configuration = context.Configuration;
            var connectionString = configuration["EmployeeDbConnectionString"]
                ?? configuration["SqlConnectionString"]
                ?? configuration.GetConnectionString("EmployeeDbConnectionString")
                ?? configuration.GetConnectionString("SqlConnectionString")
                ?? throw new InvalidOperationException("No SQL connection string found. Set EmployeeDbConnectionString or SqlConnectionString in local.settings.json.");

            options.UseSqlServer(connectionString);
        });

        services.AddMemoryCache();
        services.AddLazyCache();
        services.AddScoped<EmployeesService>();
        services.AddScoped<UsersService>();
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
    })
    .Build();

host.Run();
