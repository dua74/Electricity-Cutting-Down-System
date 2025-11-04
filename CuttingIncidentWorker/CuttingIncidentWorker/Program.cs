using CuttingIncidentWorker.Models;
using CuttingIncidentWorker.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();
        await host.RunAsync();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            // 1. Tell the Host to use our WorkerService
            .ConfigureServices((hostContext, services) =>
            {
                // 2. Load settings from appsettings.json
                var configuration = hostContext.Configuration;
                services.Configure<WorkerSettings>(configuration.GetSection("WorkerSettings"));
                services.Configure<GeneratorApiUrls>(configuration.GetSection("GeneratorApiUrls"));

                // 3. Register the HttpClientFactory (Best Practice)
                services.AddHttpClient();

                // 4. Register our main logic (WorkerService) as a "Hosted Service"
                // This tells the Host to run it in the background
                services.AddHostedService<WorkerService>();
            })
            // 5. Tell the Host to read the appsettings.json file
            .ConfigureAppConfiguration((hostingContext, config) =>
            {
                config.SetBasePath(Directory.GetCurrentDirectory());
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            });
}
