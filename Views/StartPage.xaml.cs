using System.Windows;
using System.Windows.Controls;

namespace RogueLike.Views
{
    public partial class StartPage : Page
    {
        public StartPage()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new GamePage());
        }
    }
}
