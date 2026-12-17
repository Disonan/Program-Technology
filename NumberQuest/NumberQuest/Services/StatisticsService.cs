using NumberQuest.Interfaces;
using NumberQuest.Models;

namespace NumberQuest.Services
{
    public class StatisticsService
    {
        private readonly IStatisticsStorage _storage;

        public StatisticsService(IStatisticsStorage storage)
        {
            _storage = storage;
        }

        public GameStatistics GetStatistics()
        {
            return _storage.Load();
        }

        public void AddResult(GameResult result)
        {
            GameStatistics statistics = _storage.Load();

            statistics.Results.Add(result);
            statistics.TotalGames++;

            if (result.IsWin)
            {
                statistics.Wins++;

                // 0 означает, что побед ещё не было
                if (statistics.BestAttempts == 0 ||
                    result.Attempts < statistics.BestAttempts)
                {
                    statistics.BestAttempts = result.Attempts;
                }
            }
            else
            {
                statistics.Losses++;
            }

            _storage.Save(statistics);
        }
    }
}