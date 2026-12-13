using System;
using System.Linq;
using RogueLike.Combat;
using RogueLike.Models.Characters;
using RogueLike.Models.Items;
using RogueLike.Rooms;

namespace RogueLike.Services
{
    /// <summary>
    /// Один забег: игрок, текущий этаж и комната, журнал. Связывает остальные
    /// классы между собой, а сам правил боя и генерации не содержит.
    /// Про окна и кнопки он ничего не знает.
    /// </summary>
    public class GameSession
    {
        private readonly CombatService _combat;
        private readonly RoomGenerator _rooms;

        public GameSession() : this(new RandomSource()) { }

        public GameSession(IRandomSource random)
        {
            var items = new ItemFactory(random);
            _combat = new CombatService(random);
            _rooms = new RoomGenerator(random, new EnemyFactory(random), items);

            Player = new Player(items.CreateStartingWeapon(), items.CreateStartingArmor());
            Log = new GameLog();
            Floor = 1;
            EnterRoom();
        }

        public Player Player { get; }
        public GameLog Log { get; }
        public int Floor { get; private set; }
        public Room CurrentRoom { get; private set; }

        /// <summary>Найденное оружие/доспех, по которому игрок ещё не принял решение.</summary>
        public EquipmentItem PendingItem { get; private set; }

        public bool IsGameOver => !Player.IsAlive;

        public bool CanProceed => !IsGameOver && CurrentRoom.IsResolved && PendingItem == null;

        // ---------- этажи ----------

        public void NextFloor()
        {
            if (!CanProceed) throw new InvalidOperationException("Комната ещё не пройдена.");
            Floor++;
            EnterRoom();
        }

        private void EnterRoom()
        {
            CurrentRoom = _rooms.Generate(Floor);
            Log.Add($"— Этаж {Floor} —");

            if (CurrentRoom is EnemyRoom battle)
            {
                string names = string.Join(", ", battle.Enemies.Select(e => e.Name));
                Log.Add(battle.HasBoss ? $"БОСС! Вас ждёт {names}." : $"Вам преградили путь: {names}.");
            }
            else
            {
                Log.Add("Вы нашли сундук.");
            }
        }

        // ---------- бой ----------

        public void PlayerAttack(Enemy target)
        {
            var room = RequireBattle();
            if (!target.IsAlive) throw new InvalidOperationException("Цель уже повержена.");

            Log.Add(CombatNarrator.Describe(_combat.PlayerAttack(Player, target)));
            EnemiesRespond(room, playerDefends: false);
        }

        public void PlayerDefend()
        {
            var room = RequireBattle();
            Log.Add("Вы принимаете защитную стойку.");
            EnemiesRespond(room, playerDefends: true);
        }

        private EnemyRoom RequireBattle()
        {
            if (IsGameOver) throw new InvalidOperationException("Игра окончена.");
            if (!(CurrentRoom is EnemyRoom room) || room.IsResolved)
                throw new InvalidOperationException("Сейчас боя нет.");
            return room;
        }

        // После хода игрока все живые враги атакуют. Заморозка заставляет
        // игрока пропустить ход: враги бьют ещё раз.
        private void EnemiesRespond(EnemyRoom room, bool playerDefends)
        {
            if (room.IsResolved)
            {
                Log.Add("Бой выигран!");
                return;
            }

            EnemyAttacks(room, playerDefends);

            while (Player.IsAlive && Player.IsFrozen)
            {
                Player.IsFrozen = false;
                Log.Add("Вы заморожены и пропускаете ход!");
                EnemyAttacks(room, playerDefends: false);
            }

            if (!Player.IsAlive)
                Log.Add($"Вы погибли на этаже {Floor}.");
        }

        private void EnemyAttacks(EnemyRoom room, bool playerDefends)
        {
            foreach (var enemy in room.Enemies.Where(e => e.IsAlive))
            {
                Log.Add(CombatNarrator.Describe(_combat.EnemyAttack(enemy, Player, playerDefends)));
                if (!Player.IsAlive) return;
            }
        }

        // ---------- сундук ----------

        public void OpenChest()
        {
            if (!(CurrentRoom is ChestRoom chest) || chest.IsOpened)
                throw new InvalidOperationException("Сундука нет или он уже открыт.");

            Item item = chest.Open();
            Log.Add($"В сундуке: {item.Name}.");

            if (item is IConsumable consumable)
            {
                consumable.Use(Player);
                Log.Add("Здоровье полностью восстановлено!");
            }
            else if (item is EquipmentItem equipment)
            {
                PendingItem = equipment;   // дальше игрок выбирает: взять или выбросить
            }
        }

        public void TakePendingItem()
        {
            if (PendingItem == null) return;
            PendingItem.EquipTo(Player);
            Log.Add($"Вы экипировали: {PendingItem.Describe()}.");
            PendingItem = null;
        }

        public void DiscardPendingItem()
        {
            if (PendingItem == null) return;
            Log.Add($"Вы выбросили: {PendingItem.Name}.");
            PendingItem = null;
        }
    }
}
