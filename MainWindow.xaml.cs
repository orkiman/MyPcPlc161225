using System.Windows;
using MyPcPlc.Core.Interfaces;

namespace MyPcPlc.UI
{
    public partial class MainWindow : Window
    {
        // Constructor Injection
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            
            // Simple binding for now (MVVM can be added later)
            this.DataContext = viewModel;
        }
    }
}