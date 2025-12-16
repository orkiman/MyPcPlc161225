using System.IO;
using System.Text.Json;
using MyPcPlc.Core;
using MyPcPlc.Core.Interfaces;

namespace MyPcPlc.Infrastructure
{
    public class SettingsService : ISettingsService
    {
        private const string SettingsFileName = "settings.json";

        public AppSettings LoadSettings()
        {
            if (File.Exists(SettingsFileName))
            {
                var json = File.ReadAllText(SettingsFileName);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }

            return new AppSettings();
        }

        public void SaveSettings(AppSettings settings)
        {
            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsFileName, json);
        }
    }
}
