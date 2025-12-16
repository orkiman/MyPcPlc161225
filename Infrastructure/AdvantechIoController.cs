using System;
using System.Diagnostics;
using System.Threading;
using Automation.BDaq;
using MyPcPlc.Core;

namespace MyPcPlc.Infrastructure.IO
{
    public class AdvantechIoController : IDigitalIoController, IDisposable
    {
        private readonly InstantDiCtrl _instantDiCtrl;
        private readonly InstantDoCtrl _instantDoCtrl;
        private bool _disposed;
        private readonly bool[] _outputBuffer = new bool[16];

        // Fix CS8618: Initialize as nullable
        public event EventHandler<InputChangedEventArgs>? InputChanged;

        public bool IsSimulationRunning { get; set; }

        public AdvantechIoController()
        {
            _instantDiCtrl = new InstantDiCtrl();
            _instantDoCtrl = new InstantDoCtrl();

            try 
            {
                // Attempt to select the device (Simulation or Real Hardware ID)
                // In production, this string usually comes from a config file
                string deviceDescription = "PCIE-1730,BID#0"; 
                _instantDiCtrl.SelectedDevice = new DeviceInformation(deviceDescription);
                _instantDoCtrl.SelectedDevice = new DeviceInformation(deviceDescription);

                // Setup Interrupts (Example configuration)
                if (_instantDiCtrl.Initialized)
                {
                    _instantDiCtrl.Interrupt += OnInterrupt;
                }
            }
            catch
            {
                // Handle initialization failure (log it or ignore if using simulation fallback)
            }
        }

        // Fix CS8622: Match the expected event handler signature (object? sender)
        private void OnInterrupt(object? sender, DiSnapEventArgs e)
        {
            // Map BDaq event to Core event
            // e.SrcNum usually indicates the pin/port causing the interrupt
            InputChanged?.Invoke(this, new InputChangedEventArgs(e.SrcNum, true)); 
        }

        public bool ReadInput(int channel)
        {
            if (!_instantDiCtrl.Initialized) return false;

            // Fix CS1620: The Read method requires the 'out' keyword
            int port = channel / 8;
            int bit = channel % 8;
            byte portData;
            
            _instantDiCtrl.Read(port, out portData);
            return (portData & (1 << bit)) != 0;
        }

        public void WriteOutput(int channel, bool value)
        {
            if (!_instantDoCtrl.Initialized) return;

            _outputBuffer[channel] = value;
            int port = channel / 8;
            byte portData = 0;

            for (int i = 0; i < 8; i++)
            {
                int index = (port * 8) + i;
                if (_outputBuffer[index])
                {
                    portData |= (byte)(1 << i);
                }
            }

            // Fix CS1503: Write expects a single byte for the data, not an array
            _instantDoCtrl.Write(port, portData);
        }

        public bool InputHeld(int channel, int ms, CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            while (stopwatch.ElapsedMilliseconds < ms)
            {
                if (cancellationToken.IsCancellationRequested) return false;
                if (!ReadInput(channel)) return false;
                Thread.Sleep(1);
            }
            return true;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _instantDiCtrl?.Dispose();
                _instantDoCtrl?.Dispose();
                _disposed = true;
            }
        }
    }
}
