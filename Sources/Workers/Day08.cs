using AoCTools.Loggers;
using AoCTools.Workers;

namespace AoC2026.Workers
{
    public class Day08 : WorkerBase
    {
        public override object Data => _password;
        private PasswordData _password;

        protected override void ProcessDataLines()
        {
            _password = new PasswordData
            {
                Seed = DataLines[0].Substring(6),
                Start = int.Parse(DataLines[1].Substring(16)),
                Length = int.Parse(DataLines[2].Substring(17))
            };
        }

        protected override string WorkOneStar_String_Implementation()
        {
            return ComputePassword();
        }

        protected override string WorkTwoStars_String_Implementation()
        {
            _password.Start += 100000000000000;
            return ComputePassword();
        }

        private string ComputePassword()
        {
            long iterationCount = 0;
            long completeLength = _password.Seed.Length;
            long requiredLength = _password.Start + _password.Length;
            while (completeLength < requiredLength)
            {
                iterationCount++;
                completeLength += iterationCount;
            }
            Logger.Log($"We need {iterationCount} iterations to have the full length {completeLength} (required {requiredLength})");

            var fullSeed = new List<char>(_password.Seed);
            long doubleSeedLength = iterationCount * 2;
            var fullResult = new List<char>(_password.Seed);
            long resultIndex = 0;
            int doubleResultLength = _password.Length * 2;
            for (int i = 0; i < iterationCount; i++)
            {
                var append = fullSeed.Skip(i).Take(i + 1).Reverse();

                // append to seed if necessary
                if (fullSeed.Count < doubleSeedLength)
                    fullSeed.AddRange(append);

                // append to result and reduce if necessary
                fullResult.AddRange(append);
                if (fullResult.Count > doubleResultLength)
                {
                    resultIndex += fullResult.Count - doubleResultLength;
                    fullResult = fullResult.TakeLast(doubleResultLength).ToList();
                }

                if (Logger.ShowAboveSeverity >= SeverityLevel.Never)
                    Logger.Log($"{i+1}: {new string(fullSeed.ToArray())} - {new string(fullResult.ToArray())} ({resultIndex})");
            }

            return new string(fullResult.Skip((int)(_password.Start - resultIndex - 1)).Take(_password.Length).ToArray());
        }
    }

    public class PasswordData
    {
        public string Seed { get; set; }
        public long Start { get; set; }
        public int Length { get; set; }

        public override string ToString()
        {
            return $"Seed: {Seed} - Start: {Start} - Length: {Length}";
        }
    }
}
