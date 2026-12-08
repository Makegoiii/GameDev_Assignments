using System.Collections.Generic;
using System.Text.RegularExpressions;

// Every UI text of the game in three languages. The builder writes them into the "UI" String Table.
// Kazakh texts: check them with a native speaker before the release (A14-15 rule).
public static class ReleaseStrings
{
    public readonly struct Entry
    {
        public readonly string Key, En, Ru, Kk;
        public Entry(string key, string en, string ru, string kk) { Key = key; En = en; Ru = ru; Kk = kk; }

        public string For(string code) => code == "kk" ? Kk : code == "ru" ? Ru : En;
    }

    public static readonly Entry[] ALL =
    {
        // Main menu
        new Entry("btn_play",            "Play",              "Играть",              "Ойнау"),
        new Entry("btn_settings",        "Settings",          "Настройки",           "Баптаулар"),
        new Entry("btn_levels",          "Levels",            "Уровни",              "Деңгейлер"),
        new Entry("btn_quit",            "Quit",              "Выход",               "Шығу"),
        new Entry("btn_back",            "Back",              "Назад",               "Артқа"),
        new Entry("btn_how_to_play",     "How to play",       "Как играть",          "Қалай ойнау керек"),
        new Entry("lbl_music",           "Music",             "Музыка",              "Музыка"),
        new Entry("lbl_sfx",             "SFX",               "Звуки",               "Дыбыстар"),
        new Entry("lbl_music_volume",    "Music volume",      "Громкость музыки",    "Музыка қаттылығы"),
        new Entry("btn_reset_progress",  "Reset progress",    "Сбросить прогресс",   "Прогресті өшіру"),
        new Entry("btn_reset_yes",       "Yes, reset",        "Да, сбросить",        "Иә, өшіру"),
        new Entry("btn_no",              "No",                "Нет",                 "Жоқ"),
        new Entry("lbl_select_level",    "Select level",      "Выбери уровень",      "Деңгейді таңда"),
        new Entry("msg_reset_confirm",
            "Reset all progress?\n<size=70%>Unlocked levels and best scores will be deleted. Settings stay.</size>",
            "Сбросить весь прогресс?\n<size=70%>Открытые уровни и рекорды будут удалены. Настройки останутся.</size>",
            "Барлық прогресті өшіру керек пе?\n<size=70%>Ашылған деңгейлер мен үздік ұпайлар өшеді. Баптаулар сақталады.</size>"),
        new Entry("lbl_name_placeholder", "Your name...",     "Твоё имя...",         "Атың..."),
        new Entry("lbl_language",        "Language",          "Язык",                "Тіл"),
        new Entry("btn_privacy_policy",  "Privacy policy",    "Конфиденциальность",  "Құпиялылық саясаты"),
        new Entry("btn_privacy_options", "Privacy options",   "Настройки данных",    "Деректер баптауы"),
        new Entry("lbl_level_unlocked",  "{0}. {1}\nBest: {2}", "{0}. {1}\nРекорд: {2}", "{0}. {1}\nҮздік: {2}"),
        new Entry("lbl_level_locked",    "{0}. LOCKED",       "{0}. ЗАКРЫТ",         "{0}. ЖАБЫҚ"),
        new Entry("lbl_best_score",      "Best score: {0}",   "Рекорд: {0}",         "Үздік ұпай: {0}"),
        new Entry("level_title_1",       "Desert Outpost",    "Пустынный форпост",   "Шөлдегі бекет"),
        new Entry("level_title_2",       "Snow Base",         "Снежная база",        "Қарлы база"),
        new Entry("level_title_3",       "Night Factory",     "Ночная фабрика",      "Түнгі зауыт"),

        // Level HUD + pause
        new Entry("btn_resume",          "Resume",            "Продолжить",          "Жалғастыру"),
        new Entry("btn_restart",         "Restart",           "Заново",              "Қайта бастау"),
        new Entry("btn_menu",            "Menu",              "Меню",                "Мәзір"),
        new Entry("btn_fire",            "Fire",              "Огонь",               "Ату"),
        new Entry("btn_jump",            "Jump",              "Прыжок",              "Секіру"),
        new Entry("lbl_paused",          "PAUSED",            "ПАУЗА",               "ҮЗІЛІС"),
        new Entry("msg_level_title",     "Level {0}: {1}",    "Уровень {0}: {1}",    "{0}-деңгей: {1}"),
        new Entry("lbl_enemies",         "Enemies: {0}",      "Враги: {0}",          "Жаулар: {0}"),
        new Entry("msg_exit_open",       "Exit open!",        "Выход открыт!",       "Шығу ашық!"),
        new Entry("msg_level_done_score", "Level complete!\nScore {0}{1}", "Уровень пройден!\nОчки {0}{1}", "Деңгей аяқталды!\nҰпай {0}{1}"),
        new Entry("msg_new_best",        "   NEW BEST!",      "   НОВЫЙ РЕКОРД!",    "   ЖАҢА РЕКОРД!"),
        new Entry("lbl_time",            "Time: {0}",         "Время: {0}",          "Уақыт: {0}"),
        new Entry("msg_time_up",         "Time's up!",        "Время вышло!",        "Уақыт бітті!"),
        new Entry("msg_collect_coins_first", "Collect all the coins first!", "Сначала соберите все монеты!", "Алдымен барлық тиынды жина!"),
        new Entry("msg_game_over",       "Game Over!",        "Игра окончена!",      "Ойын бітті!"),
        new Entry("lbl_coins",           "Coins: {0} / {1}",  "Монеты: {0} / {1}",   "Тиындар: {0} / {1}"),
        new Entry("lbl_reloading",       "RELOADING...",      "ПЕРЕЗАРЯДКА...",      "ОҚТАЛУДА..."),

        // Death screen (rewarded ad)
        new Entry("msg_you_died",        "You died",          "Ты погиб",            "Сен жеңілдің"),
        new Entry("btn_extra_life",      "+1 life (ad)",      "+1 жизнь (реклама)",  "+1 өмір (жарнама)"),

        // Win scene
        new Entry("btn_play_again",      "Play again",        "Играть снова",        "Қайта ойнау"),
        new Entry("msg_you_win",         "YOU WIN!",          "ПОБЕДА!",             "ЖЕҢІС!"),
        new Entry("msg_all_levels_done", "The boss is defeated! All levels complete", "Босс повержен! Все уровни пройдены", "Босс жеңілді! Барлық деңгей өтілді"),
    };

    // Texts already typed in the scenes / HUD prefab → their key. Matched after collapsing whitespace.
    public static readonly Dictionary<string, string> SCENE_TEXT_KEYS = new Dictionary<string, string>
    {
        { "Play", "btn_play" }, { "Settings", "btn_settings" }, { "Levels", "btn_levels" }, { "Quit", "btn_quit" },
        { "Back", "btn_back" }, { "How to play", "btn_how_to_play" }, { "Music", "lbl_music" }, { "SFX", "lbl_sfx" },
        { "Music volume", "lbl_music_volume" }, { "Reset progress", "btn_reset_progress" }, { "Yes, reset", "btn_reset_yes" },
        { "No", "btn_no" }, { "Select level", "lbl_select_level" }, { "Enter text...", "lbl_name_placeholder" },
        { "Reset all progress? <size=70%>Unlocked levels and best scores will be deleted. Settings stay.</size>", "msg_reset_confirm" },
        { "Resume", "btn_resume" }, { "Restart", "btn_restart" }, { "Menu", "btn_menu" }, { "Fire", "btn_fire" },
        { "Jump", "btn_jump" }, { "PAUSED", "lbl_paused" },
        { "ИГРАТЬ СНОВА", "btn_play_again" }, { "В МЕНЮ", "btn_menu" }, { "YOU WIN!", "msg_you_win" },
        { "Босс повержен! Все уровни пройдены", "msg_all_levels_done" },
    };

    // The nine Kazakh letters that many "Cyrillic" fonts miss.
    public const string KAZAKH_LETTERS = "ӘәҒғҚқҢңӨөҰұҮүҺһІі";

    public static string Normalize(string text) => Regex.Replace(text ?? "", @"\s+", " ").Trim();

    public static bool TryGetSceneKey(string text, out string key) => SCENE_TEXT_KEYS.TryGetValue(Normalize(text), out key);
}
