using System;

namespace MyPcPlc.Core
{
    public interface ICommsManager
    {
        event EventHandler<DataReceivedEventArgs> OnDataReceived;
        void Connect();
        void Disconnect();
        void Send(string message);
    }

    public class DataReceivedEventArgs : EventArgs
    {
        public string Data { get; }

        public DataReceivedEventArgs(string data)
        {
            Data = data;
        }
    }
}
