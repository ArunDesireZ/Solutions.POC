using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace PaymentService.Core.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
           var host =  CreateHostBuilder(args).Build();//.Run();
           var logger = host.Services.GetRequiredService<ILogger< Program >> ();
            logger.LogInformation("PaymentService.Core.WebAPI Application Has started");
            host.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
            .ConfigureLogging((context, logging) =>
            {
                logging.ClearProviders(); //Clear the listening to any provider.
                logging.AddConfiguration(context.Configuration.GetSection("Logging"));// Get configuration from Appsettings
                logging.AddConsole(); //ENable console based logging.
                logging.AddDebug(); //Enable Debugeer output logging.
            })
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseStartup<Startup>();
            });
    }
}
