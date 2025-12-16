using System;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using MyPcPlc.Core;
using MyPcPlc.Core.Interfaces;
using MyPcPlc.Infrastructure.Comms;

namespace MyPcPlc.UI
{
    public class MainViewModel
    {
        private readonly IDigitalIoController _ioController;
        private readonly ISettingsService _settingsService;
        private readonly ICommsManager _commsManager;
        
        public ILogViewerStore LogStore { get; }
        public ObservableCollection<IoPointViewModel> Inputs { get; } = new ObservableCollection<IoPointViewModel>();
        public ObservableCollection<IoPointViewModel> Outputs { get; } = new ObservableCollection<IoPointViewModel>();
        
        // Configuration Properties
        public AppSettings Settings { get; set; }
        public ObservableCollection<string> AvailableComPorts { get; } = new ObservableCollection<string>();
        public ObservableCollection<string> ParityOptions { get; } = new ObservableCollection<string>(Enum.GetNames(typeof(Parity)));
        public ObservableCollection<string> StopBitsOptions { get; } = new ObservableCollection<string>(Enum.GetNames(typeof(StopBits)));
        
        public string TestMessage { get; set; } = "TEST_MSG";

        // Commands
        public ICommand SaveSettingsCommand { get; }
        public ICommand TestSendCommand { get; }

        public MainViewModel(
            IDigitalIoController ioController, 
            ILogViewerStore logStore,
            ISettingsService settingsService,
            ICommsManager commsManager)
        {
            _ioController = ioController;
            LogStore = logStore;
            _settingsService = settingsService;
            _commsManager = commsManager;

            // Load Settings
            Settings = _settingsService.LoadSettings();
            RefreshComPorts();

            // Initialize Commands
            SaveSettingsCommand = new RelayCommand(_ => SaveSettings());
            TestSendCommand = new RelayCommand(_ => TestSend());

            InitializeIo();
            
            // Subscribe to hardware events
            _ioController.InputChanged += OnInputChanged;
        }

        private void RefreshComPorts()
        {
            AvailableComPorts.Clear();
            foreach (var port in SerialPort.GetPortNames().OrderBy(p => p))
            {
                AvailableComPorts.Add(port);
            }
            if (!AvailableComPorts.Contains(Settings.ComPort) && AvailableComPorts.Count > 0)
            {
                Settings.ComPort = AvailableComPorts[0];
            }
        }

        private void SaveSettings()
        {
            _settingsService.SaveSettings(Settings);
            LogStore.AddEntry("[CFG] Settings saved.");

            // Apply settings to Comms Manager if it's the RS232 one
            if (_commsManager is Rs232CommsManager rs232)
            {
                try
                {
                    rs232.Configure(Settings);
                    rs232.Connect();
                    LogStore.AddEntry($"[CFG] Connected to {Settings.ComPort}");
                }
                catch (Exception ex)
                {
                    LogStore.AddEntry($"[ERR] Failed to connect: {ex.Message}");
                }
            }
        }

        private void TestSend()
        {
            _commsManager.Send(TestMessage);
            LogStore.AddEntry($"[TX] {TestMessage}");
        }

        private void InitializeIo()
        {
            for (int i = 0; i < 16; i++)
            {
                Inputs.Add(new IoPointViewModel { Index = i, Name = $"DI {i}", IsOutput = false, State = _ioController.ReadInput(i) });
            }

            for (int i = 0; i < 16; i++)
            {
                var vm = new IoPointViewModel { Index = i, Name = $"DO {i}", IsOutput = true };
                vm.ToggleCommand = new RelayCommand(param => 
                {
                    bool newState = !vm.State;
                    _ioController.WriteOutput(vm.Index, newState);
                    vm.State = newState;
                });
                Outputs.Add(vm);
            }
        }

        private void OnInputChanged(object? sender, InputChangedEventArgs e)
        {
            if (e.Channel >= 0 && e.Channel < Inputs.Count)
            {
                Application.Current?.Dispatcher.Invoke(() => Inputs[e.Channel].State = e.Value);
            }
        }
    }
}