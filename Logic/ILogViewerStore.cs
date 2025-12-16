using System.Collections.ObjectModel;

namespace MyPcPlc.Core.Interfaces
{
    public interface ILogViewerStore
    {
        ObservableCollection<string> LogEntries { get; }
        void AddEntry(string message);
    }
}