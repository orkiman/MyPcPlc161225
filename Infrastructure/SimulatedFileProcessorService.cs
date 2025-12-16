using System.Collections.Generic;
using MyPcPlc.Core;

namespace MyPcPlc.Infrastructure
{
    public class SimulatedFileProcessorService : IFileProcessorService
    {
        public HashSet<string> LoadCsvToHashSet(string filePath)
        {
            // Return a predefined HashSet for simulation
            return new HashSet<string>
            {
                "simulated_value_1",
                "simulated_value_2",
                "simulated_value_3"
            };
        }
    }
}
