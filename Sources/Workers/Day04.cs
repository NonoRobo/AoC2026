using AoCTools.Loggers;
using AoCTools.Workers;

namespace AoC2026.Workers
{
    public class Day04 : WorkerBase
    {
        public override object Data => _barcodes;
        private List<Barcode> _barcodes;

        override protected void ProcessDataLines()
        {
            _barcodes = DataLines.Select(l => new Barcode(l)).ToList();
        }

        protected override long WorkOneStar_Implementation()
        {
            long total = 0;
            foreach (var barcode in _barcodes)
            {
                var program = barcode.ComputeShortestProgram();
                Logger.Log($"Shortest program for {barcode} : {string.Join("", program)}", SeverityLevel.Always);
                total += program.Length;
            }
            return total;
        }

        protected override long WorkTwoStars_Implementation()
        {
            var megaBarcode = new Barcode(string.Join("", _barcodes.Select(b => b.CodeString)));
            var prog = megaBarcode.ComputeShortestProgram();
            Logger.Log($"Shortest program for {megaBarcode} : {string.Join("", prog)}", SeverityLevel.Always);
            return prog.Length;
        }
    }

    public class Barcode
    {
        public char[] Chars { get; private set; }
        public string CodeString { get; private set; }
        public Barcode(string code)
        {
            code = code.Trim().Replace('?', '.');

            CodeString = code;
            Chars = code.ToCharArray();

            ContainsAny = Chars.Contains('.');
            DifferentCharCount = Chars.Distinct().Count() - (ContainsAny ? 1 : 0);
        }

        public bool ContainsAny = false;
        public int DifferentCharCount = 0;

        public override string ToString()
        {
            return CodeString.Replace('.', '?');
        }

        public char[] ComputeShortestProgram()
        {
            for (int l = DifferentCharCount; l < Chars.Length; l++)
            {
                if (l == 0)
                    continue;

                Logger.Log($"Trying program length {l}...");
                var program = new string('.', l).ToCharArray();
                if (ValidateProgram(program, Chars.ToArray(), out char[] alteredProgram))
                    return alteredProgram;
            }

            return Chars;
        }

        private bool ValidateProgram(char[] program, char[] code, out char[] alteredProgram)
        {
            if (code.Length == 0)
            {
                alteredProgram = program;
                return true;
            }

            var editedProgram = program.ToArray();

            if (program.Length > code.Length)
            {
                if (Logger.ShowAboveSeverity >= SeverityLevel.Never)
                    Logger.Log($"Program {string.Join("", program)} is longer than code {string.Join("", code)}, finishing...");

                var subProg = program.Take(code.Length).ToArray();
                var success = IsProgramMatching(subProg, code, out char[] shortAlteration);

                for (int x = 0; x < shortAlteration.Length; x++)
                    editedProgram[x] = shortAlteration[x];
                alteredProgram = editedProgram;

                if (Logger.ShowAboveSeverity >= SeverityLevel.Never)
                    Logger.Log($"Program {string.Join("", alteredProgram)} validate with {success.ToString().ToUpper()} on {string.Join("", code)}.");

                return success;
            }

            if (!IsProgramMatching(program, code.Take(program.Length).ToArray(), out var alteration))
            {
                if (Logger.ShowAboveSeverity >= SeverityLevel.Never)
                    Logger.Log($"Program {string.Join("", program)} doesn't work on {string.Join("", code)}.");
                alteredProgram = program.ToArray();
                return false;
            }

            return ValidateProgram(alteration, code.Skip(program.Length).ToArray(), out alteredProgram);
        }

        private bool IsProgramMatching(char[] program, char[] code, out char[] alteredProgram)
        {
            alteredProgram = program.ToArray();

            if (program.Length != code.Length)
            {
                //if (Logger.ShowAboveSeverity >= SeverityLevel.Never)
                //    Logger.Log($"CAN'T PROCESS {string.Join("", program)} ON {string.Join("", code)}.");
                return false;
            }

            for (int i = 0; i < program.Length; i++)
            {
                // program char is valid
                if (program[i] == code[i] || code[i] == '.')
                    continue;

                // program char is not allowed to be different
                if (program[i] != '.')
                {
                    //if (Logger.ShowAboveSeverity >= SeverityLevel.Never)
                    //    Logger.Log($"Program {string.Join("", program)} doesn't work on {string.Join("", code)}.");
                    return false;
                }

                alteredProgram[i] = code[i];
            }

            //if (Logger.ShowAboveSeverity >= SeverityLevel.Never)
            //    Logger.Log($"Program {string.Join("", program)} worked on {string.Join("", code)} => altered into {string.Join("", alteredProgram)}");
            return true;
        }
    }
}
