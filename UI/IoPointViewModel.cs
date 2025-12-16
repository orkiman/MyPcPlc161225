using System.ComponentModel;
using System.Windows.Input;
using System.Windows.Media;

namespace MyPcPlc.UI
{
    public class IoPointViewModel : INotifyPropertyChanged
    {
        private bool _state;

        public int Index { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsOutput { get; set; }
        public ICommand? ToggleCommand { get; set; }

        public bool State
        {
            get => _state;
            set
            {
                if (_state != value)
                {
                    _state = value;
                    OnPropertyChanged(nameof(State));
                    OnPropertyChanged(nameof(Color));
                }
            }
        }

        // Simple color property for the UI (Green for True, Red for False)
        public string Color => State ? "Green" : "Red";

        public IoPointViewModel()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
