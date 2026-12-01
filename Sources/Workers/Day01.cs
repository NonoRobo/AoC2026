using AoCTools.Loggers;
using AoCTools.Workers;

namespace AoC2026.Workers
{
    public class Day01 : WorkerBase
    {
        public override object Data => _inputs;
        private List<int> _inputs;

        protected override void ProcessDataLines()
        {
            _inputs = new List<int>();
            foreach (var line in DataLines)
            {
                _inputs.Add(int.Parse(line));
            }
        }

        protected override long WorkOneStar_Implementation()
        {
            var counts = _inputs
                .CountBy(x => x)
                .OrderByDescending(x => x.Value)
                .Take(3)
                .ToList();

            var id = counts.Aggregate(1L, (acc, x) => acc * x.Key);
            Logger.Log($"Most common IDs: {string.Join(", ", counts.Select(x => $"{x.Key} ({x.Value})"))} - MUL = {id}", SeverityLevel.Always);
            return id;
        }

        protected override long WorkTwoStars_Implementation()
        {
            var counts = _inputs
                .CountBy(x => x)
                .OrderBy(x => x.Value)
                .Take(3)
                .ToList();

            var id = counts.Aggregate(1L, (acc, x) => acc * x.Key);
            Logger.Log($"Least common IDs: {string.Join(", ", counts.Select(x => $"{x.Key} ({x.Value})"))} - MUL = {id}", SeverityLevel.Always);
            return id;
        }
    }
}
