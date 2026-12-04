using System;
using System.Collections.Generic;

namespace SeaBattle
{
    /// <summary>
    /// Tiny localization layer. English is the default language; Russian is
    /// selected from the in-game settings and persisted by AppSettings.
    /// </summary>
    public static class Loc
    {
        private static readonly Dictionary<string, string> English = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> Russian = new Dictionary<string, string>();
        private static Dictionary<string, string> current = English;
        private static string languageCode = "en";

        static Loc()
        {
            Add("app.window_title", "Sea Battle — Classic Naval Duel", "Морской бой — классическая дуэль");
            Add("app.header_title", "SEA BATTLE", "МОРСКОЙ БОЙ");
            Add("app.header_subtitle", "CLASSIC NAVAL DUEL", "КЛАССИЧЕСКАЯ МОРСКАЯ ДУЭЛЬ");
            Add("app.phase.placement", "PLACEMENT", "РАССТАНОВКА");
            Add("app.phase.player", "YOUR TURN", "ВАШ ХОД");
            Add("app.phase.ai", "AI TURN", "ХОД ИИ");
            Add("app.phase.finished", "FINISHED", "ЗАВЕРШЕНО");
            Add("app.phase.paused", "PAUSED", "ПАУЗА");

            Add("board.your_fleet", "YOUR FLEET", "ВАШ ФЛОТ");
            Add("board.enemy_fleet", "ENEMY FLEET", "ФЛОТ ПРОТИВНИКА");
            Add("board.defense_line", "DEFENSE LINE", "ЛИНИЯ ОБОРОНЫ");
            Add("board.search_sector", "SEARCH SECTOR", "СЕКТОР ПОИСКА");
            Add("board.fleet_hidden", "FLEET HIDDEN", "ФЛОТ СКРЫТ");
            Add("board.placed", "PLACED: {0} / 10", "РАЗМЕЩЕНО: {0} / 10");
            Add("board.left", "LEFT: {0}", "ОСТАЛОСЬ: {0}");
            Add("board.sector_closed", "SECTOR CLOSED", "СЕКТОР ЗАКРЫТ");
            Add("board.awaiting", "AWAITING BATTLE", "ОЖИДАНИЕ БОЯ");
            Add("board.losses", "LOSSES: {0} / 10", "ПОТЕРИ: {0} / 10");
            Add("board.ai_accuracy", "AI ACCURACY: {0}", "ТОЧНОСТЬ ИИ: {0}");
            Add("board.shots", "SHOTS: {0}", "ВЫСТРЕЛОВ: {0}");
            Add("board.accuracy", "ACCURACY: {0}", "ТОЧНОСТЬ: {0}");

            Add("footer.placement_title", "FLEET PLACEMENT", "РАССТАНОВКА ФЛОТА");
            Add("footer.turn_title", "CURRENT TURN", "ТЕКУЩИЙ ХОД");
            Add("footer.random", "RANDOM", "СЛУЧАЙНО");
            Add("footer.clear", "CLEAR", "ОЧИСТИТЬ");
            Add("footer.start", "BATTLE", "В БОЙ");
            Add("footer.rules", "RULES", "ПРАВИЛА");
            Add("footer.new_game", "NEW GAME", "НОВАЯ ИГРА");
            Add("footer.confirm", "CONFIRM", "ПОДТВЕРДИТЬ");
            Add("footer.done", "GOT IT", "ПОНЯТНО");

            Add("placement.hint_default", "Drag ships from the dock · R / RMB — rotate",
                "Перетащите корабли из дока · R / ПКМ — поворот");
            Add("placement.hint_drag", "R / RMB — rotate · drop the ship on the board",
                "R / ПКМ — поворот · отпустите корабль на поле");
            Add("placement.hint_ready", "Fleet ready. Press “Battle”.",
                "Флот готов. Нажмите «В бой».");
            Add("placement.all_deployed", "All ships deployed", "Все корабли расставлены");
            Add("placement.drop_on_board", "Drop on the board to place the ship · R / RMB — rotate",
                "Отпустите на поле, чтобы разместить корабль · R / ПКМ — поворот");
            Add("placement.valid", "Can place at {0} · R / RMB — rotate",
                "Можно поставить {0} · R / ПКМ — поворот");
            Add("placement.occupied", "Occupied at {0} · R / RMB — rotate",
                "Здесь занято {0} · R / ПКМ — поворот");
            Add("placement.no_fit", "This ship doesn't fit here. Try another spot.",
                "Здесь корабль не помещается. Попробуйте другое место.");
            Add("placement.returned", "Ship returned to the dock.", "Корабль возвращён в док.");
            Add("placement.random_done", "Random placement ready. You can start the battle.",
                "Случайная расстановка готова. Можно начинать бой.");
            Add("placement.cleared", "Board cleared. Drag ships from the dock.",
                "Поле очищено. Перетащите корабли из дока.");
            Add("placement.place_all", "Place all ships first.", "Сначала расставьте все корабли.");

            Add("status.your_turn", "Your turn", "Ваш ход");
            Add("status.choose_target", "Choose a target in the enemy sector.",
                "Выберите цель в секторе противника.");
            Add("status.hit", "Hit at {0}", "Попадание в {0}");
            Add("status.fire_again", "Fire again — you keep your turn.",
                "Стреляйте ещё — ход остаётся у вас.");
            Add("status.enemy_ship_sunk", "Enemy ship sunk", "Корабль противника потоплен");
            Add("status.hit_fire_again", "Hit at {0}. Fire again.", "Попадание в {0}. Стреляйте ещё.");
            Add("status.miss", "Miss ({0})", "Мимо ({0})");
            Add("status.turn_to_enemy", "Turn passes to the enemy.", "Ход переходит к противнику.");
            Add("status.miss_enemy_choosing", "Miss ({0}). Enemy is choosing a target...",
                "Мимо ({0}). Противник выбирает цель...");
            Add("status.ai_scanning", "Enemy is scanning the sector", "Противник анализирует сектор");
            Add("status.ai_aiming", "Enemy is aiming at {0}", "Противник целится в {0}");
            Add("status.incoming_salvo", "Incoming salvo...", "Залп через мгновение...");
            Add("status.your_ship_sunk", "Your ship sunk ({0})", "Ваш корабль потоплен ({0})");
            Add("status.your_ship_hit", "Your ship hit ({0})", "Попадание в ваш корабль ({0})");
            Add("status.enemy_fires_again", "Enemy fires again.", "Противник стреляет ещё раз.");
            Add("status.enemy_missed", "Enemy missed ({0})", "Противник промахнулся ({0})");
            Add("status.your_turn_again", "Your turn again.", "Ход возвращается к вам.");
            Add("status.enemy_fleet_destroyed", "Enemy fleet destroyed", "Флот противника уничтожен");
            Add("status.your_fleet_destroyed", "Your fleet destroyed", "Ваш флот уничтожен");
            Add("status.victory", "Game over. Victory!", "Партия завершена. Победа!");
            Add("status.defeat", "Game over. Defeat.", "Партия завершена. Поражение.");
            Add("status.already_shot", "Cell already targeted", "Клетка уже обстреляна");
            Add("status.choose_another", "Choose another cell.", "Выберите другую клетку.");
            Add("status.last_ship", "The last enemy ship is destroyed.", "Последний корабль уничтожен.");
            Add("status.enemy_choosing", "Enemy chooses a target...", "Противник выбирает цель...");
            Add("status.enemy_keeps_firing", "Enemy keeps firing.", "Противник продолжает атаку.");
            Add("status.enemy_missed_turn", "Enemy missed ({0}). Choose a target.",
                "Противник промахнулся ({0}). Выберите цель.");

            Add("help.kicker", "HELP", "СПРАВКА");
            Add("help.title", "RULES OF BATTLE", "ПРАВИЛА БОЯ");
            Add("help.subtitle", "Classic sea battle", "Классический морской бой");
            Add("help.goal.heading", "OBJECTIVE", "ЦЕЛЬ");
            Add("help.goal.body", "Sink all 10 enemy ships before the enemy sinks your fleet.",
                "Потопите все 10 кораблей противника раньше, чем он уничтожит ваш флот.");
            Add("help.fleet.heading", "FLEET", "ФЛОТ");
            Add("help.fleet.body", "1 four-deck, 2 three-deck, 3 two-deck and 4 single-deck ships. Ships cannot touch each other, even diagonally.",
                "1 четырёхпалубный, 2 трёхпалубных, 3 двухпалубных и 4 однопалубных корабля. Корабли не могут касаться друг друга даже углами.");
            Add("help.turn.heading", "TURN", "ХОД");
            Add("help.turn.body", "Click a cell in the enemy sector. A hit gives another shot; a miss passes the turn to the enemy.",
                "Кликните по клетке в секторе противника. Попадание даёт ещё один выстрел, промах передаёт ход сопернику.");
            Add("help.sink.heading", "SUNK SHIPS", "ПОТОПЛЕНИЕ");
            Add("help.sink.body", "When a ship is sunk, the surrounding water is marked automatically because ships cannot stand close to each other.",
                "Вокруг уничтоженного корабля вода отмечается автоматически: корабли не могут стоять вплотную.");
            Add("help.place.heading", "PLACEMENT", "РАССТАНОВКА");
            Add("help.place.body", "Drag a ship from the dock onto your board. R or the right mouse button rotates it. Drag it off the board to return it to the dock.",
                "Перетащите корабль из дока на своё поле. R или правая кнопка мыши поворачивают его. Перетаскивание за пределы поля убирает корабль.");
            Add("help.tip.heading", "TIP", "СОВЕТ");
            Add("help.tip.body", "Large ships are harder to sink but easier to find. Change your layout between games.",
                "Крупные корабли сложнее потопить, но и найти их проще. Меняйте расстановку между партиями.");
            Add("help.keys.heading", "HOTKEYS", "КЛАВИШИ");
            Add("help.keys.body", "R — rotate, Esc — cancel, Enter — new game after the battle.",
                "R — поворот, Esc — отмена, Enter — новая партия после завершения боя.");
            Add("help.close", "GOT IT", "ПОНЯТНО");

            Add("result.kicker", "GAME OVER", "ПАРТИЯ ЗАВЕРШЕНА");
            Add("result.victory", "VICTORY", "ПОБЕДА");
            Add("result.defeat", "DEFEAT", "ПОРАЖЕНИЕ");
            Add("result.enemy_destroyed", "Enemy fleet destroyed", "Флот противника уничтожен");
            Add("result.fleet_destroyed", "Your fleet destroyed", "Ваш флот уничтожен");
            Add("result.your_shots", "YOUR SHOTS", "ВАШИ ВЫСТРЕЛЫ");
            Add("result.enemy_shots", "ENEMY SHOTS", "ВЫСТРЕЛЫ ИИ");
            Add("result.your_accuracy", "YOUR ACCURACY", "ВАША ТОЧНОСТЬ");
            Add("result.enemy_accuracy", "ENEMY ACCURACY", "ТОЧНОСТЬ ИИ");
            Add("result.battle_time", "BATTLE TIME", "ВРЕМЯ БОЯ");
            Add("result.sunk_by_you", "SUNK BY YOU", "ПОТОПЛЕНО ВАМИ");
            Add("result.your_fleet", "YOUR FLEET", "ВАШ ФЛОТ");
            Add("result.enemy_fleet", "ENEMY FLEET", "ФЛОТ ИИ");
            Add("result.new_game", "NEW GAME", "НОВАЯ ПАРТИЯ");
            Add("result.enter_hint", "or press Enter", "или нажмите Enter");

            Add("settings.kicker", "OPTIONS", "ПАРАМЕТРЫ");
            Add("settings.title", "SETTINGS", "НАСТРОЙКИ");
            Add("settings.subtitle", "Language & appearance", "Язык и оформление");
            Add("settings.language", "LANGUAGE", "ЯЗЫК");
            Add("settings.theme", "THEME", "ТЕМА");
            Add("settings.english", "ENGLISH", "АНГЛИЙСКИЙ");
            Add("settings.russian", "РУССКИЙ", "РУССКИЙ");
            Add("settings.dark", "DARK", "ТЁМНАЯ");
            Add("settings.light", "LIGHT", "СВЕТЛАЯ");
            Add("settings.auto_saved", "Changes are saved automatically", "Изменения сохраняются автоматически");
            Add("settings.done", "DONE", "ГОТОВО");
        }

        private static void Add(string key, string en, string ru)
        {
            English[key] = en;
            Russian[key] = ru;
        }

        public static string LanguageCode
        {
            get { return languageCode; }
        }

        public static bool IsRussian
        {
            get { return languageCode == "ru"; }
        }

        public static string Alphabet
        {
            get { return languageCode == "ru" ? "АБВГДЕЖЗИК" : "ABCDEFGHIJ"; }
        }

        public static void SetLanguage(string code)
        {
            languageCode = (code == "ru") ? "ru" : "en";
            current = (languageCode == "ru") ? Russian : English;
        }

        public static string T(string key)
        {
            string value;
            if (current.TryGetValue(key, out value))
                return value;
            if (English.TryGetValue(key, out value))
                return value;
            return key;
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(T(key), args);
        }

        public static string FormatDuration(int seconds)
        {
            if (seconds < 0)
                seconds = 0;
            int minutes = seconds / 60;
            int rest = seconds % 60;
            if (minutes > 0)
                return minutes.ToString() + ":" + (rest < 10 ? "0" + rest.ToString() : rest.ToString());
            return rest.ToString() + (languageCode == "ru" ? " сек" : " s");
        }
    }
}
