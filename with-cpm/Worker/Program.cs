using SharedLibrary.Models;
using SharedLibrary.Services;
using SharedLibrary;
using SharedLibrary.Abstractions;
using Worker;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        services.AddHostedService<OrderProcessingWorker>();
        services.AddSingleton<IPricingService, PricingService>();
        services.AddSingleton<ILoggerAdapter, LoggerAdapter>();
    })
    .Build();

await host.RunAsync();

