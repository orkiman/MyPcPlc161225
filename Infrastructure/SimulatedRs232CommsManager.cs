using System;
using MyPcPlc.Core;

namespace MyPcPlc.Infrastructure
{
    public class SimulatedRs232CommsManager : ICommsManager
    {
        public event EventHandler<DataReceivedEventArgs>? OnDataReceived;

        public void Connect()
        {
            Console.WriteLine("Simulated RS232 connection established.");
        }

        public void Disconnect()
        {
            Console.WriteLine("Simulated RS232 connection closed.");
        }

        public void Send(string message)
        {
            Console.WriteLine($"Simulated RS232 sending: {message}");
            // Simulate receiving a response
            OnDataReceived?.Invoke(this, new DataReceivedEventArgs($"Simulated echo: {message}"));
        }
    }
}
