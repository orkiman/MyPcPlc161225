using MyPcPlc.Core;

namespace MyPcPlc.Core.Interfaces
{
    public interface ISettingsService
    {
        AppSettings LoadSettings();
        void SaveSettings(AppSettings settings);
    }
}