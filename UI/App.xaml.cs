using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyPcPlc.Core;
using MyPcPlc.Core.Interfaces;
using MyPcPlc.Infrastructure;
using MyPcPlc.UI.Logging;
using MyPcPlc.Logic;
using Serilog;
using Serilog.Extensions.Logging;

namespace MyPcPlc.UI
{
    public partial class App : Application
    {
        private readonly IHost _host;

        public App()
        {
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            
            // Create LogStore early to share between Serilog and DI
            var logStore = new LogViewerStore();

            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    ConfigureServices(services, logStore);
                })
                .ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    logging.AddSerilog(CreateSerilogLogger(logStore));
                })
                .Build();
        }

        private void ConfigureServices(IServiceCollection services, ILogViewerStore logStore)
        {
            // Register services
            services.AddSingleton<IDigitalIoController, SimulatedIoController>();
            services.AddSingleton<ICommsManager, SimulatedRs232CommsManager>();
            services.AddSingleton<ILogViewerStore>(logStore);
            services.AddSingleton<ISettingsService, SettingsService>();
            services.AddSingleton<IFileProcessorService, SimulatedFileProcessorService>();
            services.AddSingleton<MachineController>();
            services.AddSingleton<MainViewModel>();

            // Register the main window
            services.AddSingleton<MainWindow>();
        }

        private Serilog.ILogger CreateSerilogLogger(ILogViewerStore logStore)
        {
            return new LoggerConfiguration()
                .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
                .WriteTo.Sink(new UiLogSink(null, logStore))
                .CreateLogger();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            ShutdownMode = ShutdownMode.OnLastWindowClose;

            var machineController = _host.Services.GetRequiredService<MachineController>();
            machineController.Start();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            using (_host)
            {
                await _host.StopAsync();
            }

            base.OnExit(e);
        }
    }
}
