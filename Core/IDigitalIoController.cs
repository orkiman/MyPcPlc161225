using System;
using System.Threading;

namespace MyPcPlc.Core
{
    public interface IDigitalIoController
    {
        event EventHandler<InputChangedEventArgs> InputChanged;
        bool ReadInput(int channel);
        void WriteOutput(int channel, bool value);
        bool InputHeld(int channel, int ms, CancellationToken cancellationToken);
        bool IsSimulationRunning { get; set; }
    }

    public class InputChangedEventArgs : EventArgs
    {
        public int Channel { get; }
        public bool Value { get; }

        public InputChangedEventArgs(int channel, bool value)
        {
            Channel = channel;
            Value = value;
        }
    }
}
