using System.Collections.Generic;

namespace MyPcPlc.Core
{
    public interface IFileProcessorService
    {
        HashSet<string> LoadCsvToHashSet(string filePath);
    }
}
