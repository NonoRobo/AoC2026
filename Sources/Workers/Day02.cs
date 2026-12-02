using AoCTools.Loggers;
using AoCTools.Workers;

namespace AoC2026.Workers
{
    public class Day02 : WorkerBase
    {
        private Dictionary<char, int> _waypoints = new Dictionary<char, int>
        {
            { 'r', 1 },
            { 'o', 2 },
            { 'y', 3 },
            { 'g', 4 },
            { 'b', 5 },
            { 'v', 6 }
        };

        public override object Data => _program;
        private char[] _program;

        protected override void ProcessDataLines()
        {
            _program = DataLines[0].ToCharArray();
        }

        protected override long WorkOneStar_Implementation()
        {
            return ComputeDistance(_program);
        }

        private static Dictionary<char, int> wpOrder = new Dictionary<char, int>
        {
            { 'r', 0 },
            { 'v', 1 },
            { 'b', 2 },
            { 'g', 3 },
            { 'y', 4 },
            { 'o', 5 }
        };
        protected override long WorkTwoStars_Implementation()
        {

            var rearrangedProgram = _program
                .OrderBy(p => p, Comparer<char>.Create((a, b) =>
                    {
                        var da = wpOrder[a];
                        var db = wpOrder[b];
                        if (da < db) return -1;
                        if (da > db) return 1;
                        return 0;
                    }))
                .ToArray();
            Logger.Log(string.Join("", rearrangedProgram), SeverityLevel.Low);

            return ComputeDistance(rearrangedProgram);
        }

        private long ComputeDistance(char[] program)
        {
            int distance = 0;
            char curwp = 'r';
            foreach (var p in program)
            {
                var d = _waypoints[p] - _waypoints[curwp];
                if (d <= 0) d += 6;
                distance += d;
                Logger.Log($"Moving from {curwp} to {p} => distance = {d} => total = {distance}", SeverityLevel.Low);
                curwp = p;
            }
            return distance;
        }
    }
}
