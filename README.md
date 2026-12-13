# Подземелье багов — Roguelike на WPF (практическая работа №12)

Запуск: открыть `RogueLike.sln` в Visual Studio 2022 (нужен .NET 8 SDK и рабочая нагрузка
«Разработка классических приложений .NET»), нажать F5. База данных не нужна.

## Структура проекта

| Папка | Что внутри | За что отвечает |
|---|---|---|
| `Models/Characters` | `Character`, `Player`, `Enemy` | данные и здоровье существ |
| `Models/Items` | `Item`, `EquipmentItem`, `Weapon`, `Armor`, `HealthPotion`, `IConsumable` | предметы |
| `Abilities` | `ISpecialAbility`, `CriticalStrikeAbility`, `IgnoreDefenseAbility`, `FreezeAbility`, `AttackContext` | особые способности врагов |
| `Rooms` | `Room`, `EnemyRoom`, `ChestRoom` | что ждёт на этаже |
| `Combat` | `CombatService`, `AttackReport`, `CombatNarrator` | правила боя и текст для журнала |
| `Services` | `IRandomSource`, `RandomSource`, `EnemyFactory`, `ItemFactory`, `RoomGenerator`, `GameLog`, `GameSession` | генерация и управление забегом |
| `Converters` | `ImageStore`, `ImageFileConverter` | загрузка картинок |
| `Views` | `StartPage`, `GamePage`, `GameOverPage` | экраны |
| `Assets` | PNG | картинки |

Всё, что лежит вне `Views`, не знает про WPF и работает без окна.

## Правила, как они реализованы

* Каждый этаж = один ход. Этаж, кратный 10, — босс (случайный из четырёх), иначе 50/50 сундук или 1–3 врага.
* Игрок ходит первым: «Атака» по выбранной карточке врага или «Защита».
* «Защита»: 40% полностью уклониться от каждой атаки; не вышло — блок гасит 70–100% защиты брони.
  Скелет и боссы с «игнором защиты» блок не учитывают (уклониться от них всё равно можно).
* Враги всегда атакуют после хода игрока. Крит ×2, заморозка — игрок пропускает ход (враги бьют ещё раз).
* Сундук: зелье (полное лечение), оружие или доспех (сравнение с текущим, «Взять» / «Выбросить»).
* Все шансы идут через `IRandomSource` (`Random` внутри `RandomSource`).

## Что легко подкрутить

* Здоровье героя — `Player.StartingHp`; урон оружия и защита брони — `ItemFactory`.
* Шанс уклонения и диапазон блока — константы в `CombatService`.
* Шаг босса и шанс сундука — константы в `RoomGenerator`.
