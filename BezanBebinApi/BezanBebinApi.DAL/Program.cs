
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using System;
using System.IO;
using System.Threading.Tasks;
namespace rentazon.DAL
{
    partial class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                var builder = new ConfigurationBuilder();
                BuildConfig(builder);

                Log.Logger = new LoggerConfiguration()
                        .MinimumLevel.Error()
                        .MinimumLevel.Override("Microsoft", LogEventLevel.Error)
                        .Enrich.FromLogContext()
                        .Filter.ByIncludingOnly(x => x.Level >= LogEventLevel.Error)
                        .WriteTo.File(
                            Path.Combine("logs", "diagnostics.txt"),
                            rollingInterval: RollingInterval.Hour,
                            shared: true,
                            flushToDiskInterval: TimeSpan.FromSeconds(1),
                            fileSizeLimitBytes: 524288000)
                        .CreateLogger();

                Log.Logger.Information("Apllication Starting");

                var host = Host.CreateDefaultBuilder()
                    .ConfigureServices
                    ((context, services) =>
                    {

                    })
                    .Build();
            }
            catch (Exception E)
            {
                Console.WriteLine($"Error:{E.Message}");
            }
        }


        static void BuildConfig(IConfigurationBuilder builder)
        {
            builder.SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIROMENT") ?? ""}.json", optional: true)
                .AddEnvironmentVariables();
        }

    }
}
