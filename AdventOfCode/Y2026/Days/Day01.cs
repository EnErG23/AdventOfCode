using AdventOfCode.Models;

namespace AdventOfCode.Y2026.Days
{
    public class Day01 : Day
    {
        public Day01(int year, int day, bool test) : base(year, day, test) { }

        private Dictionary<long, long> dictionary = new();            

        public override string RunPart1()
        {
            Initialize();

            // Select the three numbers with the highest counts and multiply them
            var result = dictionary
                .OrderByDescending(kvp => kvp.Value)
                .Take(3)
                .Select(kvp => kvp.Key)
                .Aggregate(1L, (a, b) => a * b);

            return result.ToString();
        }

        public override string RunPart2()
        {
            if(dictionary.Count < 1)
                Initialize();

            // Select the three numbers with the lowest counts and multiply them
            var result = dictionary
                .OrderBy(kvp => kvp.Value)
                .Take(3)
                .Select(kvp => kvp.Key)
                .Aggregate(1L, (a, b) => a * b);
            
            return result.ToString();
        }

        private void Initialize()
        {
            // Count the occurrences of each number
            foreach (var input in Inputs)
            {
                var number = long.Parse(input);
                if (dictionary.ContainsKey(number))
                    dictionary[number]++;
                else
                    dictionary[number] = 1;
            }
        }
    }
}