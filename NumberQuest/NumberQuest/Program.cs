using NumberQuest.Interfaces;
using NumberQuest.Models;
using NumberQuest.Services;
using NumberQuest.Storage;

GameSettingsService settingsService = new GameSettingsService();

string statisticsPath =
    Path.Combine(AppContext.BaseDirectory, "statistics.json");

StatisticsService statisticsService =
    new StatisticsService(new StatisticsStorage(statisticsPath));

IGame game = new GameService(new RandomNumberGeneratorService());

// Подписываемся до Start, чтобы получить уведомление о начале игры
game.GameEvent += (sender, e) => Console.WriteLine(e.Message);

while (true)
{
    Console.WriteLine("==============================");
    Console.WriteLine("       NUMBER QUEST");
    Console.WriteLine("==============================");
    Console.WriteLine();
    Console.WriteLine("1. Лёгкий");
    Console.WriteLine("2. Средний");
    Console.WriteLine("3. Сложный");
    Console.WriteLine("4. Свои настройки");
    Console.WriteLine("5. Статистика");
    Console.WriteLine("0. Выход");
    Console.WriteLine();

    int choice = ReadNumber("Ваш выбор: ", 0, 5);
    Console.WriteLine();

    if (choice == 0)
    {
        break;
    }

    try
    {
        if (choice == 5)
        {
            ShowStatistics(statisticsService.GetStatistics());
            continue;
        }

        GameSettings settings = choice == 4
            ? ReadCustomSettings(settingsService)
            : settingsService.GetSettings(choice);

        statisticsService.AddResult(Play(game, settings));
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine("Ошибка: " + ex.Message);
    }
    catch (Exception ex) when (
        ex is IOException || ex is UnauthorizedAccessException)
    {
        Console.WriteLine("Не удалось работать с файлом статистики: " +
            ex.Message);
    }

    Console.WriteLine();
}

Console.WriteLine("Спасибо за игру!");

static GameSettings ReadCustomSettings(GameSettingsService service)
{
    int min = ReadNumber("Минимальное число: ");
    int max = ReadNumber("Максимальное число: ");
    int attempts = ReadNumber("Количество попыток: ", 1, 1000);

    return service.CreateCustomSettings(min, max, attempts);
}

static GameResult Play(IGame game, GameSettings settings)
{
    Console.WriteLine("Сложность: " + settings.Difficulty);
    Console.WriteLine("Диапазон: " + settings.MinNumber +
                      " - " + settings.MaxNumber);
    Console.WriteLine("Попыток: " + settings.MaxAttempts);
    Console.WriteLine();

    game.Start(settings);

    while (!game.IsFinished)
    {
        int guess = ReadNumber(
            "Введите число: ",
            settings.MinNumber,
            settings.MaxNumber);

        game.MakeGuess(guess);

        Console.WriteLine("Использовано попыток: " +
            game.AttemptsUsed + "/" + settings.MaxAttempts);
        Console.WriteLine();
    }

    return new GameResult
    {
        Date = DateTime.Now,
        IsWin = game.IsWon,
        Attempts = game.AttemptsUsed,
        Difficulty = settings.Difficulty
    };
}

static void ShowStatistics(GameStatistics statistics)
{
    Console.WriteLine("СТАТИСТИКА");
    Console.WriteLine("Всего игр: " + statistics.TotalGames);
    Console.WriteLine("Побед: " + statistics.Wins);
    Console.WriteLine("Поражений: " + statistics.Losses);
    Console.WriteLine("Лучший результат: " +
        (statistics.BestAttempts == 0
            ? "пока нет побед"
            : "попыток — " + statistics.BestAttempts));
    Console.WriteLine();
}

static int ReadNumber(
    string message, int? min = null, int? max = null)
{
    while (true)
    {
        Console.Write(message);

        if (int.TryParse(Console.ReadLine(), out int number))
        {
            if ((!min.HasValue || number >= min.Value) &&
                (!max.HasValue || number <= max.Value))
            {
                return number;
            }
        }

        Console.WriteLine(
            "Некорректное значение. Попробуйте ещё раз.");
    }
}