using System;
using MyPcPlc.Core;

namespace MyPcPlc.Infrastructure
{
    public class SimulatedTcpIpClientCommsManager : ICommsManager
    {
        public event EventHandler<DataReceivedEventArgs>? OnDataReceived;

        public void Connect()
        {
            Console.WriteLine("Simulated TCP/IP connection established.");
        }

        public void Disconnect()
        {
            Console.WriteLine("Simulated TCP/IP connection closed.");
        }

        public void Send(string message)
        {
            Console.WriteLine($"Simulated TCP/IP sending: {message}");
            // Simulate receiving a response
            OnDataReceived?.Invoke(this, new DataReceivedEventArgs($"Simulated echo: {message}"));
        }
    }
}
