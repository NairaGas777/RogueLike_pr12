using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RogueLike.Services;

namespace RogueLike.Views
{
    public partial class GameOverPage : Page
    {
        public GameOverPage(GameSession finishedSession)
        {
            InitializeComponent();

            ResultText.Text = $"Вы дошли до этажа {finishedSession.Floor}";
            LastEventsList.ItemsSource = finishedSession.Log.Entries.Skip(System.Math.Max(0, finishedSession.Log.Entries.Count - 8)).ToList();
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new GamePage());   // новая GameSession = новый забег
        }
    }
}
