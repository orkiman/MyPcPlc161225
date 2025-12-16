using System;
using System.IO.Ports;
using System.Text;
using MyPcPlc.Core;
using MyPcPlc.Core.Interfaces;

namespace MyPcPlc.Infrastructure.Comms
{
    public class Rs232CommsManager : ICommsManager
    {
        private SerialPort? _serialPort;
        private AppSettings? _settings;

        // Fix CS8618: Mark event as nullable
        public event EventHandler<DataReceivedEventArgs>? OnDataReceived;

        public void Configure(AppSettings settings)
        {
            _settings = settings;
        }

        public void Connect()
        {
            if (_settings == null) throw new InvalidOperationException("Settings not configured.");

            Disconnect();

            _serialPort = new SerialPort
            {
                PortName = _settings.ComPort,
                BaudRate = _settings.BaudRate,
                DataBits = _settings.DataBits,
                Parity = Enum.Parse<Parity>(_settings.Parity),
                StopBits = Enum.Parse<StopBits>(_settings.StopBits),
                Handshake = Handshake.None
            };

            _serialPort.DataReceived += SerialPort_DataReceived;
            _serialPort.Open();
        }

        public void Disconnect()
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.DataReceived -= SerialPort_DataReceived;
                _serialPort.Close();
                _serialPort.Dispose();
            }
            _serialPort = null;
        }

        public void Send(string message)
        {
            if (_serialPort == null || !_serialPort.IsOpen) return;

            // Wrap with STX/ETX if configured
            string stx = string.Empty;
            string etx = string.Empty;

            if (!string.IsNullOrEmpty(_settings?.Stx)) 
                stx = ((char)Convert.ToByte(_settings.Stx, 16)).ToString();
            
            if (!string.IsNullOrEmpty(_settings?.Etx)) 
                etx = ((char)Convert.ToByte(_settings.Etx, 16)).ToString();

            _serialPort.Write(stx + message + etx);
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (_serialPort == null) return;
            string data = _serialPort.ReadExisting();
            // In a real app, you would buffer and parse STX/ETX here
            RaiseDataReceived(data);
        }

        // Fix CS0067: Create a protected method to invoke the event, preventing the "unused" warning
        protected virtual void RaiseDataReceived(string data)
        {
            OnDataReceived?.Invoke(this, new DataReceivedEventArgs(data));
        }
    }
}
