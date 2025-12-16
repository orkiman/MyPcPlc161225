using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using MyPcPlc.Core;

namespace MyPcPlc.Infrastructure
{
    public class SimulatedIoController : IDigitalIoController
    {
        public event EventHandler<InputChangedEventArgs>? InputChanged;

        private readonly bool[] _inputs = new bool[16];
        private readonly bool[] _outputs = new bool[16];

        public SimulatedIoController()
        {
        }

        public void SetInput(int channel, bool value)
        {
            if (channel < 0 || channel >= _inputs.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(channel));
            }

            if (_inputs[channel] != value)
            {
                _inputs[channel] = value;
                OnInputChanged(new InputChangedEventArgs(channel, value));
            }
        }

        public bool ReadInput(int channel)
        {
            return _inputs[channel];
        }

        public void WriteOutput(int channel, bool value)
        {
            _outputs[channel] = value;
        }

        public bool IsSimulationRunning { get; set; }

        public bool InputHeld(int channel, int ms, CancellationToken cancellationToken)
        {
            if (channel < 0 || channel >= _inputs.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(channel));
            }

            var stopwatch = Stopwatch.StartNew();
            while (stopwatch.ElapsedMilliseconds < ms)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return false;
                }

                if (!_inputs[channel])
                {
                    return false;
                }

                // Small delay to prevent a tight loop from consuming too much CPU
                Thread.Sleep(10);
            }

            return true;
        }

        protected virtual void OnInputChanged(InputChangedEventArgs e)
        {
            InputChanged?.Invoke(this, e);
        }
    }
}
