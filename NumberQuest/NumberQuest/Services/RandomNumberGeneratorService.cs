using NumberQuest.Interfaces;

namespace NumberQuest.Services
{
    public class RandomNumberGeneratorService : IRandomNumberGenerator
    {
        private readonly Random _random = new Random();

        public int Generate(int min, int max)
        {
            return (int)_random.NextInt64(min, (long)max + 1);
        }
    }
}