using NumberQuest.Events;
using NumberQuest.Interfaces;
using NumberQuest.Models;

namespace NumberQuest.Services
{
    public class GameService : IGame
    {
        private readonly IRandomNumberGenerator _randomGenerator;

        private GameSettings _settings = new GameSettings();
        private int _secretNumber;
        private bool _isStarted;

        public event EventHandler<GameEventArgs>? GameEvent;

        public int AttemptsUsed { get; private set; }

        public bool IsFinished { get; private set; }

        public bool IsWon { get; private set; }

        public string LastMessage { get; private set; } = "";

        public GameService(IRandomNumberGenerator randomGenerator)
        {
            _randomGenerator = randomGenerator;
        }

        public void Start(GameSettings settings)
        {
            _settings = settings;

            _secretNumber = _randomGenerator.Generate(
                settings.MinNumber,
                settings.MaxNumber);

            AttemptsUsed = 0;
            IsFinished = false;
            IsWon = false;
            _isStarted = true;

            Notify("Игра началась! Угадайте число от " +
                settings.MinNumber + " до " + settings.MaxNumber + ".");
        }

        public bool MakeGuess(int number)
        {
            if (!_isStarted || IsFinished)
            {
                throw new InvalidOperationException(
                    "Игра не запущена или уже завершена.");
            }

            if (number < _settings.MinNumber ||
                number > _settings.MaxNumber)
            {
                Notify("Число находится вне заданного диапазона.");
                return false;
            }

            AttemptsUsed++;

            if (number == _secretNumber)
            {
                IsWon = true;
                IsFinished = true;
                Notify("Поздравляем! Вы угадали число!");
                return true;
            }

            string hint = number < _secretNumber
                ? "Загаданное число больше."
                : "Загаданное число меньше.";

            if (AttemptsUsed >= _settings.MaxAttempts)
            {
                IsFinished = true;
                Notify(hint + " Попытки закончились! Было загадано число " +
                    _secretNumber + ".");
            }
            else
            {
                Notify(hint);
            }

            return false;
        }

        private void Notify(string message)
        {
            LastMessage = message;
            GameEvent?.Invoke(this, new GameEventArgs(message));
        }
    }
}