using System;
using System.Net.Sockets;
using MyPcPlc.Core;

namespace MyPcPlc.Infrastructure.Comms
{
    public class TcpIpClientCommsManager : ICommsManager
    {
        // Fix CS8618: Mark event as nullable
        public event EventHandler<DataReceivedEventArgs>? OnDataReceived;

        public void Connect()
        {
            // Skeleton implementation
        }

        public void Disconnect()
        {
            // Skeleton implementation
        }

        public void Send(string message)
        {
            // Skeleton implementation
        }

        // Fix CS0067: Create a protected method to invoke the event
        protected virtual void RaiseDataReceived(string data)
        {
            OnDataReceived?.Invoke(this, new DataReceivedEventArgs(data));
        }
    }
}
