using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using MyPcPlc.Core.Interfaces;
using MyPcPlc.Infrastructure.Logging;
// Assuming these namespaces exist from your previous setup
using MyPcPlc.Logic; 
using MyPcPlc.Infrastructure.IO; 
using MyPcPlc.Infrastructure.Comms;

namespace MyPcPlc.UI
{
    public partial class App : Application
    {
        private IHost _host;

        public App()
        {
            _host = Host.CreateDefaultBuilder()
                .UseSerilog((context, services, configuration) =>
                {
                    // Get the LogStore from DI to pass to the Sink
                    var logStore = services.GetService<ILogViewerStore>();
                    
                    configuration
                        .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
                        .WriteTo.Sink(new UiLogSink(null, logStore!)); // Custom UI Sink
                })
                .ConfigureServices((context, services) =>
                {
                    // Core Services
                    services.AddSingleton<ILogViewerStore, LogViewerStore>();
                    services.AddSingleton<ISettingsService, SettingsService>();

                    // Communications (Using Real RS232 Manager now)
                    services.AddSingleton<ICommsManager, Rs232CommsManager>();
                    
                    // Hardware (Simulated as default per prompt)
                    services.AddSingleton<IDigitalIoController, SimulatedIoController>();
                    
                    // Logic
                    services.AddSingleton<MachineController>();
                    
                    // ViewModels
                    services.AddSingleton<MainViewModel>();

                    // UI
                    services.AddSingleton<MainWindow>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            // Instantiate MachineController to start the background logic
            var machineController = _host.Services.GetRequiredService<MachineController>();

            // Show the Main Window
            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
            base.OnExit(e);
        }
    }
}