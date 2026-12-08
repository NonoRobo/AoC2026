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
            int iterations = 0;
            long completeLength = _password.Seed.Length;
            long requiredLength = _password.Start + _password.Length;
            while (completeLength < requiredLength)
            {
                iterations++;
                completeLength += iterations;
            }
            Logger.Log($"We need {iterations} iterations to have the full length {completeLength} (required {requiredLength})");

            var fullSeed = new List<char>(_password.Seed);
            int seedIndex = 0;
            for (int i = 0; i < iterations; i++)
            {
                var append = fullSeed.Skip(i - seedIndex).Take(i + 1).Reverse();
                fullSeed.AddRange(append);
                if (Logger.ShowAboveSeverity >= SeverityLevel.Never)
                    Logger.Log(new string(fullSeed.ToArray()));
            }

            return new string(fullSeed.Skip(_password.Start - seedIndex - 1).Take(_password.Length).ToArray());
        }
    }

    public class PasswordData
    {
        public string Seed { get; set; }
        public int Start { get; set; }
        public int Length { get; set; }

        public override string ToString()
        {
            return $"Seed: {Seed} - Start: {Start} - Length: {Length}";
        }
    }
}
