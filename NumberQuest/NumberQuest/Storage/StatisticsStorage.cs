using System.Text.Json;
using NumberQuest.Interfaces;
using NumberQuest.Models;

namespace NumberQuest.Storage
{
    public class StatisticsStorage : IStatisticsStorage
    {
        private readonly string _filePath;

        public StatisticsStorage(string filePath)
        {
            _filePath = filePath;
        }

        public GameStatistics Load()
        {
            if (!File.Exists(_filePath))
            {
                return new GameStatistics();
            }

            try
            {
                string json = File.ReadAllText(_filePath);

                return JsonSerializer.Deserialize<GameStatistics>(json)
                    ?? new GameStatistics();
            }
            catch (JsonException)
            {
                // Повреждённый файл сохраняем в копию, чтобы не потерять данные
                File.Copy(_filePath, _filePath + ".bak", true);
                return new GameStatistics();
            }
        }

        public void Save(GameStatistics statistics)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };

            File.WriteAllText(
                _filePath,
                JsonSerializer.Serialize(statistics, options));
        }
    }
}