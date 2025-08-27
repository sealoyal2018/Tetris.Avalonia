using Avalonia.Controls;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace Tetris
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Container.GameOver += Container_GameOver;
        }

        private async void Container_GameOver(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var box = MessageBoxManager
                      .GetMessageBoxStandard("游戏提示", $"游戏结束！得分:{Container.Scope}",
                          ButtonEnum.Ok);

            var result = await box.ShowAsync();
        }
    }
}