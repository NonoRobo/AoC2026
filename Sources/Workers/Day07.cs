using AoCTools.Frame.TwoDimensions;
using AoCTools.Loggers;
using AoCTools.Workers;
using System.Dynamic;

namespace AoC2026.Workers
{
    public class Day07 : WorkerBase
    {
        public override object Data => _instructions;
        private List<IInstruction> _instructions = new List<IInstruction>();

        protected override void ProcessDataLines()
        {
            foreach (var line in DataLines)
            {
                if (line.Contains("is at"))
                {
                    var parts = line.Split(" is at ");
                    var coords = parts[1].Split(",");
                    _instructions.Add(new LocationInstruction(parts[0], new Coordinates(long.Parse(coords[0]), long.Parse(coords[1]))));
                }
                else if (line.Contains("is between"))
                {
                    var parts = line.Split(" is between ");
                    var betweens = parts[1].Split(" and ");
                    _instructions.Add(new BetweenInstruction(parts[0], betweens[0], betweens[1]));
                }
                else
                {
                    var parts = line.Split(" is ");
                    var froms = parts[1].Split(" from ");
                    var coords = froms[0].Split(",");
                    _instructions.Add(new RelativeInstruction(parts[0], new Coordinates(long.Parse(coords[0]), long.Parse(coords[1])), froms[1]));
                }
            }
        }

        protected override string WorkOneStar_String_Implementation()
        {
            var shovelInstruction = _instructions.First(i => i.Subject == "SHOVEL");
            var shovelCoords = shovelInstruction.GetLocation(_instructions);
            return $"{shovelCoords.Row},{shovelCoords.Col}";
        }
    }

    public interface IInstruction
    {
        string Subject { get; }

        Coordinates GetLocation(List<IInstruction> allInstructions);
    }

    public class LocationInstruction : IInstruction
    {
        public string Subject { get; private set; }
        public Coordinates Coords { get; private set; }


        public LocationInstruction(string subject, Coordinates coords)
        {
            Subject = subject;
            Coords = coords;
        }

        public virtual Coordinates GetLocation(List<IInstruction> allInstructions)
        {
            return Coords;
        }

        public override string ToString()
        {
            return $"{Subject} is at {Coords}";
        }
    }

    public class RelativeInstruction : LocationInstruction
    {
        public string RelativeSubject { get; private set; }

        public RelativeInstruction(string subject, Coordinates relativeCoords, string relativeSubject)
            : base(subject, relativeCoords)
        {
            RelativeSubject = relativeSubject;
        }

        public override Coordinates GetLocation(List<IInstruction> allInstructions)
        {
            var relativeInstruction = allInstructions.First(i => i.Subject == RelativeSubject);
            return Coords + relativeInstruction.GetLocation(allInstructions);
        }

        public override string ToString()
        {
            return $"{Subject} is {Coords} from {RelativeSubject}";
        }
    }

    public class BetweenInstruction : IInstruction
    {
        public string Subject { get; private set; }
        public string BetweenSubjectA { get; private set; }
        public string BetweenSubjectB { get; private set; }

        public BetweenInstruction(string subject, string betweenA, string betweenB)
        {
            Subject = subject;
            BetweenSubjectA = betweenA;
            BetweenSubjectB = betweenB;
        }

        public virtual Coordinates GetLocation(List<IInstruction> allInstructions)
        {
            var aInstruction = allInstructions.First(i => i.Subject == BetweenSubjectA);
            var bInstruction = allInstructions.First(i => i.Subject == BetweenSubjectB);

            var aCoord = aInstruction.GetLocation(allInstructions);
            var bCoord = bInstruction.GetLocation(allInstructions);

            return Coordinates.GetCenter(aCoord, bCoord);
        }

        public override string ToString()
        {
            return $"{Subject} is between {BetweenSubjectA} and {BetweenSubjectB}";
        }
    }
}
