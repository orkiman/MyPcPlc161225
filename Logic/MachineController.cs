using Microsoft.Extensions.Logging;
using MyPcPlc.Core;

namespace MyPcPlc.Logic
{
    public class MachineController
    {
        private readonly IDigitalIoController _digitalIo;
        private readonly ILogger<MachineController> _logger;

        public MachineController(IDigitalIoController digitalIo, ILogger<MachineController> logger)
        {
            _digitalIo = digitalIo;
            _logger = logger;

            _digitalIo.InputChanged += OnInputChanged;
        }

        private void OnInputChanged(object? sender, InputChangedEventArgs e)
        {
            _logger.LogInformation($"Input {e.Channel} changed to {e.Value}");

            // Example of machine logic
            if (e.Channel == 1 && e.Value)
            {
                _logger.LogInformation("Input 1 is true, starting process...");
                // Scan Barcode, etc.
            }
        }

        public void Start()
        {
            _logger.LogInformation("Machine Controller Started");
        }
    }
}
