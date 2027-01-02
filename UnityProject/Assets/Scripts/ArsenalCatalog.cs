using System;
using System.Collections.Generic;
using UnityEngine;

namespace OstanniyRubizh.Arsenal
{
    public enum ArsenalCategory
    {
        AssaultRifle, SubmachineGun, SniperRifle, MarksmanRifle,
        Shotgun, LightMachineGun, Sidearm, Melee, Tactical
    }

    public enum WeaponEvolution
    {
        Standard, Rare, Epic, Legendary, Mythic
    }

    [Serializable]
    public sealed class ArsenalItem
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public ArsenalCategory Category { get; private set; }
        public string Description { get; private set; }
        public bool CanHaveFiveVisualEvolutions { get; private set; }
        public string KillChatEffect { get; private set; }
        public string KillBoxEffect { get; private set; }

        public ArsenalItem(int id, string name, ArsenalCategory category, string description,
            bool canHaveFiveVisualEvolutions, string killChatEffect, string killBoxEffect)
        {
            Id = id;
            Name = name;
            Category = category;
            Description = description;
            CanHaveFiveVisualEvolutions = canHaveFiveVisualEvolutions;
            KillChatEffect = killChatEffect;
            KillBoxEffect = killBoxEffect;
        }
    }

    /// <summary>
    /// Original 70-item launch-catalogue concept for Ostanniy Rubizh.
    /// Names and visual identities are original project concepts, not PUBG assets.
    /// This catalogue is data only; models, animations, effects and gameplay tuning
    /// are added and tested in later implementation milestones.
    /// </summary>
    public static class ArsenalCatalog
    {
        public const int ExpectedItemCount = 70;

        public static readonly string[] EvolutionNames =
        {
            "Звичайний", "Рідкісний", "Епічний", "Легендарний", "Міфічний"
        };

        private static readonly ArsenalItem[] Items =
        {
            // 12 assault rifles
            Item(1, "Фантом", ArsenalCategory.AssaultRifle, "Універсальна штурмова гвинтівка."),
            Item(2, "Грім", ArsenalCategory.AssaultRifle, "Потужна гвинтівка для середньої дистанції."),
            Item(3, "Вектор-7", ArsenalCategory.AssaultRifle, "Легка й маневрена платформа."),
            Item(4, "Скальд", ArsenalCategory.AssaultRifle, "Стабільна зброя для контрольованих черг."),
            Item(5, "Іскра", ArsenalCategory.AssaultRifle, "Швидка гвинтівка з компактним корпусом."),
            Item(6, "Кварц", ArsenalCategory.AssaultRifle, "Точна модульна гвинтівка."),
            Item(7, "Буревій", ArsenalCategory.AssaultRifle, "Збалансована зброя для штурму."),
            Item(8, "Кобра", ArsenalCategory.AssaultRifle, "Різка й агресивна платформа."),
            Item(9, "Рубін", ArsenalCategory.AssaultRifle, "Важка гвинтівка з виразною віддачею."),
            Item(10, "Морок", ArsenalCategory.AssaultRifle, "Компактна гвинтівка для ближнього бою."),
            Item(11, "Сапфір", ArsenalCategory.AssaultRifle, "Гвинтівка з акцентом на точність."),
            Item(12, "Титан", ArsenalCategory.AssaultRifle, "Міцна важка штурмова платформа."),

            // 8 submachine guns
            Item(13, "Шершень", ArsenalCategory.SubmachineGun, "Дуже мобільний автомат для ближньої дистанції."),
            Item(14, "Спалах", ArsenalCategory.SubmachineGun, "Швидкий темп стрільби."),
            Item(15, "Нічник", ArsenalCategory.SubmachineGun, "Легка компактна модель."),
            Item(16, "Рись", ArsenalCategory.SubmachineGun, "Маневрений автомат для переміщення."),
            Item(17, "Пульс", ArsenalCategory.SubmachineGun, "Контрольована черга на короткій дистанції."),
            Item(18, "Жало", ArsenalCategory.SubmachineGun, "Агресивний ближній бій."),
            Item(19, "Комета", ArsenalCategory.SubmachineGun, "Швидке наведення та легкий корпус."),
            Item(20, "Тінь", ArsenalCategory.SubmachineGun, "Прихований тактичний дизайн."),

            // 8 sniper rifles
            Item(21, "Далекогляд", ArsenalCategory.SniperRifle, "Потужна далекобійна гвинтівка."),
            Item(22, "Полярис", ArsenalCategory.SniperRifle, "Точна гвинтівка для великих дистанцій."),
            Item(23, "Крижень", ArsenalCategory.SniperRifle, "Важка модель із повільним циклом пострілу."),
            Item(24, "Горизонт", ArsenalCategory.SniperRifle, "Стабільна далекобійна платформа."),
            Item(25, "Вартовий", ArsenalCategory.SniperRifle, "Гвинтівка для терплячого точного пострілу."),
            Item(26, "Астра", ArsenalCategory.SniperRifle, "Високоточна модель преміального класу."),
            Item(27, "Грифон", ArsenalCategory.SniperRifle, "Потужна модель із масивним корпусом."),
            Item(28, "Зорепад", ArsenalCategory.SniperRifle, "Елітна гвинтівка з унікальним силуетом."),

            // 6 marksman rifles
            Item(29, "Меридіан", ArsenalCategory.MarksmanRifle, "Напівавтоматична точна гвинтівка."),
            Item(30, "Клин", ArsenalCategory.MarksmanRifle, "Легка зброя для швидких повторних пострілів."),
            Item(31, "Орбіта", ArsenalCategory.MarksmanRifle, "Збалансована далекобійна модель."),
            Item(32, "Сокіл", ArsenalCategory.MarksmanRifle, "Точна гвинтівка для підтримки команди."),
            Item(33, "Резонанс", ArsenalCategory.MarksmanRifle, "Модель із контрольованою віддачею."),
            Item(34, "Аргус", ArsenalCategory.MarksmanRifle, "Модульна гвинтівка спостерігача."),

            // 6 shotguns
            Item(35, "Таран", ArsenalCategory.Shotgun, "Потужна зброя ближнього бою."),
            Item(36, "Гроза-12", ArsenalCategory.Shotgun, "Швидка модель для зачистки приміщень."),
            Item(37, "Коваль", ArsenalCategory.Shotgun, "Важка помпова платформа."),
            Item(38, "Розлом", ArsenalCategory.Shotgun, "Компактна тактична рушниця."),
            Item(39, "Вулкан", ArsenalCategory.Shotgun, "Напівавтоматична модель із високою потужністю."),
            Item(40, "Каратель", ArsenalCategory.Shotgun, "Рідкісна важка рушниця."),

            // 5 light machine guns
            Item(41, "Бастіон", ArsenalCategory.LightMachineGun, "Зброя тривалої вогневої підтримки."),
            Item(42, "Молот", ArsenalCategory.LightMachineGun, "Важка платформа з великим магазином."),
            Item(43, "Голіаф", ArsenalCategory.LightMachineGun, "Потужний кулемет для утримання позиції."),
            Item(44, "Рубіж", ArsenalCategory.LightMachineGun, "Стійка зброя підтримки загону."),
            Item(45, "Шторм", ArsenalCategory.LightMachineGun, "Мобільніший кулемет підтримки."),

            // 5 sidearms
            Item(46, "Імпульс", ArsenalCategory.Sidearm, "Компактний службовий пістолет."),
            Item(47, "Кремінь", ArsenalCategory.Sidearm, "Потужний одиночний постріл."),
            Item(48, "Стриж", ArsenalCategory.Sidearm, "Легкий швидкий пістолет."),
            Item(49, "Маяк", ArsenalCategory.Sidearm, "Точна компактна модель."),
            Item(50, "Факел", ArsenalCategory.Sidearm, "Резервна зброя з характерним дизайном."),

            // 7 melee weapons
            Item(51, "Ніж «Іскра»", ArsenalCategory.Melee, "Легкий бойовий ніж."),
            Item(52, "Ніж «Крижаний слід»", ArsenalCategory.Melee, "Вузький клинок із холодним дизайном."),
            Item(53, "Ніж «Червоний штрих»", ArsenalCategory.Melee, "Короткий клинок із агресивним силуетом."),
            Item(54, "Керамбіт «Вихор»", ArsenalCategory.Melee, "Вигнутий ніж для швидких рухів."),
            Item(55, "Мачете «Зарево»", ArsenalCategory.Melee, "Довгий важкий клинок."),
            Item(56, "Тонфа «Гарт»", ArsenalCategory.Melee, "Ударний інструмент ближнього бою."),
            Item(57, "Сокира «Грім»", ArsenalCategory.Melee, "Важка сокира для ближнього бою."),

            // 13 tactical items
            Item(58, "Осколкова граната", ArsenalCategory.Tactical, "Метальний вибуховий предмет."),
            Item(59, "Димова капсула", ArsenalCategory.Tactical, "Створює димову завісу."),
            Item(60, "Світлова граната", ArsenalCategory.Tactical, "Тимчасово дезорієнтує супротивників."),
            Item(61, "Імпульсна граната", ArsenalCategory.Tactical, "Тактичний імпульсний ефект."),
            Item(62, "Липучий заряд", ArsenalCategory.Tactical, "Заряд, що кріпиться до поверхні."),
            Item(63, "Медичний набір", ArsenalCategory.Tactical, "Відновлення здоров'я поза боєм."),
            Item(64, "Швидка аптечка", ArsenalCategory.Tactical, "Швидке часткове відновлення."),
            Item(65, "Бронепластина", ArsenalCategory.Tactical, "Поповнює захист броні."),
            Item(66, "Тактичний маяк", ArsenalCategory.Tactical, "Позначає точку для команди."),
            Item(67, "Розвідувальний дрон", ArsenalCategory.Tactical, "Допомагає оглянути ділянку."),
            Item(68, "Пастка-датчик", ArsenalCategory.Tactical, "Сигналізує про наближення ворога."),
            Item(69, "Портативний щит", ArsenalCategory.Tactical, "Тимчасове укриття."),
            Item(70, "Трос-гачок", ArsenalCategory.Tactical, "Допоміжний засіб для переміщення.")
        };

        private static readonly IReadOnlyList<ArsenalItem> ReadOnlyItems = Array.AsReadOnly(Items);

        public static IReadOnlyList<ArsenalItem> All
        {
            get { return ReadOnlyItems; }
        }

        public static int Count
        {
            get { return Items.Length; }
        }

        public static ArsenalItem FindById(int id)
        {
            for (int i = 0; i < Items.Length; i++)
                if (Items[i].Id == id) return Items[i];
            return null;
        }

        public static List<ArsenalItem> GetByCategory(ArsenalCategory category)
        {
            var result = new List<ArsenalItem>();
            for (int i = 0; i < Items.Length; i++)
                if (Items[i].Category == category) result.Add(Items[i]);
            return result;
        }

        public static bool ValidateCount()
        {
            if (Items.Length != ExpectedItemCount)
            {
                Debug.LogError("Arsenal catalogue must contain exactly 70 items; found " + Items.Length);
                return false;
            }

            var ids = new HashSet<int>();
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var killChatEffects = new HashSet<string>(StringComparer.Ordinal);
            var killBoxEffects = new HashSet<string>(StringComparer.Ordinal);
            var categoryCounts = new Dictionary<ArsenalCategory, int>();
            for (int i = 0; i < Items.Length; i++)
            {
                ArsenalItem item = Items[i];
                if (item == null)
                {
                    Debug.LogError("Arsenal catalogue contains a null entry at index " + i);
                    return false;
                }

                if (item.Id < 1 || item.Id > ExpectedItemCount || !ids.Add(item.Id))
                {
                    Debug.LogError("Invalid or duplicate arsenal item id: " + item.Id);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(item.Name) || string.IsNullOrWhiteSpace(item.Description))
                {
                    Debug.LogError("Arsenal item " + item.Id + " is missing its name or description.");
                    return false;
                }

                if (!names.Add(item.Name.Trim()))
                {
                    Debug.LogError("Arsenal catalogue contains a duplicate item name: " + item.Name);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(item.KillChatEffect) ||
                    !killChatEffects.Add(item.KillChatEffect))
                {
                    Debug.LogError("Arsenal item " + item.Id + " has a missing or duplicate Kill Chat effect ID.");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(item.KillBoxEffect) ||
                    !killBoxEffects.Add(item.KillBoxEffect))
                {
                    Debug.LogError("Arsenal item " + item.Id + " has a missing or duplicate Kill Box effect ID.");
                    return false;
                }

                if (!Enum.IsDefined(typeof(ArsenalCategory), item.Category))
                {
                    Debug.LogError("Arsenal item " + item.Id + " has an unknown category.");
                    return false;
                }

                if (!categoryCounts.ContainsKey(item.Category))
                    categoryCounts[item.Category] = 0;
                categoryCounts[item.Category]++;
            }

            for (int id = 1; id <= ExpectedItemCount; id++)
            {
                if (!ids.Contains(id))
                {
                    Debug.LogError("Arsenal catalogue is missing item id: " + id);
                    return false;
                }
            }

            var expected = new Dictionary<ArsenalCategory, int>
            {
                { ArsenalCategory.AssaultRifle, 12 },
                { ArsenalCategory.SubmachineGun, 8 },
                { ArsenalCategory.SniperRifle, 8 },
                { ArsenalCategory.MarksmanRifle, 6 },
                { ArsenalCategory.Shotgun, 6 },
                { ArsenalCategory.LightMachineGun, 5 },
                { ArsenalCategory.Sidearm, 5 },
                { ArsenalCategory.Melee, 7 },
                { ArsenalCategory.Tactical, 13 }
            };

            foreach (KeyValuePair<ArsenalCategory, int> pair in expected)
            {
                int actual = categoryCounts.ContainsKey(pair.Key) ? categoryCounts[pair.Key] : 0;
                if (actual != pair.Value)
                {
                    Debug.LogError("Arsenal category " + pair.Key + " must contain " +
                        pair.Value + " items; found " + actual);
                    return false;
                }
            }

            return true;
        }

        private static ArsenalItem Item(int id, string name, ArsenalCategory category, string description)
        {
            return new ArsenalItem(
                id,
                name,
                category,
                description,
                true,
                "KillChat_" + id.ToString("00"),
                "KillBox_" + id.ToString("00"));
        }
    }
}
