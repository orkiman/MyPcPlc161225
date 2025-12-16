using System.Collections.ObjectModel;
using System.Windows;
using MyPcPlc.Core.Interfaces;

namespace MyPcPlc.UI.Logging
{
    public class LogViewerStore : ILogViewerStore
    {
        public ObservableCollection<string> LogEntries { get; } = new ObservableCollection<string>();

        public void AddEntry(string message)
        {
            Application.Current?.Dispatcher.InvokeAsync(() =>
            {
                if (LogEntries.Count > 1000) LogEntries.RemoveAt(0);
                LogEntries.Add(message);
            });
        }
    }
}