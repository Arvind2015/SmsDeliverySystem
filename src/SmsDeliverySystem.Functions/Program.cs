//using Microsoft.Azure.Functions.Worker;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using SmsDeliverySystem.Core.Interfaces;
//using SmsDeliverySystem.Functions.Services;

using Microsoft.Extensions.Hosting;
using SmsDeliverySystem.Functions.IoC;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        services.RegisterServices();
    })
    .Build();

host.Run();


//var host = new HostBuilder()
//    .ConfigureFunctionsWebApplication()
//    .ConfigureServices((context, services) =>
//    {
//        services.AddApplicationInsightsTelemetryWorkerService();
//        services.ConfigureFunctionsApplicationInsights();

//        var useTwilio = context.Configuration.GetValue<bool>("UseTwilio");
//        if (useTwilio)
//            services.AddSingleton<ISmsProvider, TwilioSmsProvider>();
//        else
//            services.AddSingleton<ISmsProvider, LoggingSmsProvider>();
//    })
//    .Build();

//host.Run();
