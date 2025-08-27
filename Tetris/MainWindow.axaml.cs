using Avalonia.Controls;

namespace Tetris
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Container.GameOver += Container_GameOver;
        }

        private void Container_GameOver(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            
        }
    }
}