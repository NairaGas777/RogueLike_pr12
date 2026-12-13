using System.Collections.ObjectModel;

namespace RogueLike.Services
{
    /// <summary>Журнал событий. ObservableCollection сама сообщает списку на экране об изменениях.</summary>
    public class GameLog
    {
        public ObservableCollection<string> Entries { get; } = new ObservableCollection<string>();

        public void Add(string message) => Entries.Add(message);
    }
}
