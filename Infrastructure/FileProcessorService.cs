using System.Collections.Generic;
using System.IO;
using MyPcPlc.Core;

namespace MyPcPlc.Infrastructure
{
    public class FileProcessorService : IFileProcessorService
    {
        public HashSet<string> LoadCsvToHashSet(string filePath)
        {
            var hashSet = new HashSet<string>();

            if (File.Exists(filePath))
            {
                using (var reader = new StreamReader(filePath))
                {
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        if (line == null) continue;
                        var values = line.Split(',');
                        foreach (var value in values)
                        {
                            hashSet.Add(value.Trim());
                        }
                    }
                }
            }

            return hashSet;
        }
    }
}
