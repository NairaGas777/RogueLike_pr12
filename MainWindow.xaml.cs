using System.Windows;
using RogueLike.Views;

namespace RogueLike
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // История переходов не нужна: после смерти нельзя вернуться назад кнопкой мыши
            MainFrame.Navigated += (s, e) =>
            {
                while (MainFrame.CanGoBack) MainFrame.RemoveBackEntry();
            };

            MainFrame.Navigate(new StartPage());
        }
    }
}
