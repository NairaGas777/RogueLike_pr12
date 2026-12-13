using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RogueLike.Converters;
using RogueLike.Rooms;
using RogueLike.Models.Characters;
using RogueLike.Services;

namespace RogueLike.Views
{
    /// <summary>
    /// Экран игры. Только показывает состояние GameSession и передаёт ей нажатия кнопок.
    /// Правил игры здесь нет.
    /// </summary>
    public partial class GamePage : Page
    {
        private readonly GameSession _session = new GameSession();

        public GamePage()
        {
            InitializeComponent();

            LogList.ItemsSource = _session.Log.Entries;
            _session.Log.Entries.CollectionChanged += (s, e) => ScrollLogToEnd();

            HpBar.Maximum = _session.Player.MaxHp;
            Refresh();
        }

        // ---------- обработчики кнопок ----------

        private void Attack_Click(object sender, RoutedEventArgs e)
        {
            var room = (EnemyRoom)_session.CurrentRoom;

            // цель: выбранная карточка, а если она не выбрана или уже побеждена — первый живой враг
            var target = EnemiesList.SelectedItem as Enemy;
            if (target == null || !target.IsAlive)
                target = room.Enemies.First(en => en.IsAlive);

            _session.PlayerAttack(target);
            AfterAction();
        }

        private void Defend_Click(object sender, RoutedEventArgs e)
        {
            _session.PlayerDefend();
            AfterAction();
        }

        private void OpenChest_Click(object sender, RoutedEventArgs e)
        {
            _session.OpenChest();
            AfterAction();
        }

        private void TakeItem_Click(object sender, RoutedEventArgs e)
        {
            _session.TakePendingItem();
            AfterAction();
        }

        private void DiscardItem_Click(object sender, RoutedEventArgs e)
        {
            _session.DiscardPendingItem();
            AfterAction();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            _session.NextFloor();
            AfterAction();
        }

        // После любого действия: проверить смерть, иначе перерисовать экран
        private void AfterAction()
        {
            if (_session.IsGameOver)
            {
                NavigationService?.Navigate(new GameOverPage(_session));
                return;
            }
            Refresh();
        }

        // ---------- отрисовка ----------

        private void Refresh()
        {
            RefreshPlayerPanel();
            RefreshRoom();
        }

        private void RefreshPlayerPanel()
        {
            var player = _session.Player;

            FloorText.Text = $"Этаж: {_session.Floor}";
            HpBar.Value = player.Hp;
            HpText.Text = $"{player.Hp} / {player.MaxHp}";

            WeaponImage.Source = ImageStore.Get(player.Weapon.ImageFile);
            WeaponText.Text = player.Weapon.Describe();
            ArmorImage.Source = ImageStore.Get(player.Armor.ImageFile);
            ArmorText.Text = player.Armor.Describe();
        }

        private void RefreshRoom()
        {
            // сначала прячем всё, потом показываем нужное
            EnemiesList.Visibility = Visibility.Collapsed;
            ChestPanel.Visibility = Visibility.Collapsed;
            ItemChoicePanel.Visibility = Visibility.Collapsed;
            AttackButton.Visibility = Visibility.Collapsed;
            DefendButton.Visibility = Visibility.Collapsed;
            OpenChestButton.Visibility = Visibility.Collapsed;
            NextButton.Visibility = Visibility.Collapsed;

            if (_session.CurrentRoom is EnemyRoom battle)
            {
                ShowBattle(battle);
            }
            else if (_session.CurrentRoom is ChestRoom chest)
            {
                ShowChest(chest);
            }
        }

        private void ShowBattle(EnemyRoom room)
        {
            RoomTitle.Text = room.HasBoss ? "БОСС!" : "Бой";
            EnemiesList.Visibility = Visibility.Visible;

            // обновляем карточки и сохраняем выбранную цель
            var previous = EnemiesList.SelectedItem as Enemy;
            EnemiesList.ItemsSource = null;
            EnemiesList.ItemsSource = room.Enemies;
            EnemiesList.SelectedItem = (previous != null && previous.IsAlive)
                ? previous
                : room.Enemies.FirstOrDefault(en => en.IsAlive);

            if (room.IsResolved)
            {
                RoomTitle.Text += " — победа!";
                NextButton.Visibility = Visibility.Visible;
            }
            else
            {
                AttackButton.Visibility = Visibility.Visible;
                DefendButton.Visibility = Visibility.Visible;
            }
        }

        private void ShowChest(ChestRoom chest)
        {
            RoomTitle.Text = "Сундук";
            ChestPanel.Visibility = Visibility.Visible;
            ChestImage.Source = ImageStore.Get(chest.IsOpened ? "chest_open.png" : "chest.png");

            if (!chest.IsOpened)
            {
                ChestText.Text = "Перед вами сундук.";
                OpenChestButton.Visibility = Visibility.Visible;
                return;
            }

            ChestText.Text = $"В сундуке: {chest.Content.Name}";

            var pending = _session.PendingItem;
            if (pending != null)
            {
                // показываем новый предмет рядом с текущим и даём выбор
                NewItemImage.Source = ImageStore.Get(pending.ImageFile);
                NewItemText.Text = "Найдено: " + pending.Describe();
                CurrentItemText.Text = "Сейчас: " + pending.GetEquippedBy(_session.Player).Describe();
                ItemChoicePanel.Visibility = Visibility.Visible;
            }
            else
            {
                NextButton.Visibility = Visibility.Visible;
            }
        }

        private void ScrollLogToEnd()
        {
            // откладываем, чтобы список успел добавить новую строку
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (LogList.Items.Count > 0)
                    LogList.ScrollIntoView(LogList.Items[LogList.Items.Count - 1]);
            }));
        }
    }
}
