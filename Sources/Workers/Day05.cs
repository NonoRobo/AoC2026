using AoCTools.Loggers;
using AoCTools.Workers;
using Microsoft.VisualBasic;

namespace AoC2026.Workers
{
    public class Day05 : WorkerBase
    {
        public override object Data => _buttons;
        private List<IButton> _buttons = new List<IButton>();

        protected override void ProcessDataLines()
        {
            var line = DataLines[0];
            var buttonsStr = line.Split(' ');
            foreach (var buttonStr in buttonsStr)
            {
                var buttonTrim = buttonStr.Substring(1, buttonStr.Length - 2);
                if (buttonTrim == "bksp")
                {
                    _buttons.Add(new BackspaceButton());
                }
                else if (buttonTrim == "oct")
                {
                    _buttons.Add(new OctalButton());
                }
                else if (buttonTrim[0] == '*')
                {
                    _buttons.Add(new MultiplyButton(long.Parse(buttonTrim.Substring(1))));
                }
                else if (buttonTrim[0] == '/')
                {
                    _buttons.Add(new DivideButton(long.Parse(buttonTrim.Substring(1))));
                }
                else if (buttonTrim.Contains("->"))
                {
                    var split = buttonTrim.Split("->");
                    _buttons.Add(new ReplaceButton(long.Parse(split[0]), long.Parse(split[1])));
                }
                else
                {
                    _buttons.Add(new AppendButton(long.Parse(buttonTrim)));
                }
            }
        }

        protected override long WorkOneStar_Implementation()
        {
            var allResults = new List<long>() { 0 };

            for (int i = 0; i < _buttons.Count; i++)
            {
                long displayA = 0;
                displayA = _buttons[i].Press(displayA);
                
                if (!allResults.Contains(displayA))
                    allResults.Add(displayA);

                for (int j = 0; j < _buttons.Count; j++)
                {
                    long displayB = displayA;
                    displayB = _buttons[j].Press(displayB);

                    if (!allResults.Contains(displayB))
                        allResults.Add(displayB);

                    for (int k = 0; k < _buttons.Count; k++)
                    {
                        long displayC = displayB;
                        displayC = _buttons[k].Press(displayC);

                        if (!allResults.Contains(displayC))
                            allResults.Add(displayC);
                    }
                }
            }

            return allResults.Sum();
        }

        protected override long WorkTwoStars_Implementation()
        {
            var allResults = new List<long>() { 0 };
            PressRecursively(0, ref allResults);
            return allResults.Sum();
        }

        private void PressRecursively(long display, ref List<long> results)
        {
            for (int i = 0; i < _buttons.Count; i++)
            {
                var success = _buttons[i].PressRestrict(display, out long newDisplay);

                if (!success)
                    continue;

                if (!results.Contains(newDisplay))
                {
                    results.Add(newDisplay);
                    PressRecursively(newDisplay, ref results);
                }
            }
        }
    }

    public interface IButton
    {
        long Press(long val);
        public bool PressRestrict(in long val, out long result)
        {
            result = Press(val);
            return result < 10000;
        }
    }

    public class AppendButton : IButton
    {
        private long _buttonValue;
        public AppendButton(long buttonValue)
        {
            _buttonValue = buttonValue;
        }
        public long Press(long val)
        {
            return val * 10 + _buttonValue;
        }

        override public string ToString()
        {
            return $"[{_buttonValue}]";
        }
    }

    public class MultiplyButton : IButton
    {
        private long _buttonValue;
        public MultiplyButton(long buttonValue)
        {
            _buttonValue = buttonValue;
        }
        public long Press(long val)
        {
            return val * _buttonValue;
        }

        public override string ToString()
        {
            return $"[*{_buttonValue}]";
        }
    }

    public class DivideButton : IButton
    {
        private long _buttonValue;
        public DivideButton(long buttonValue)
        {
            _buttonValue = buttonValue;
        }
        public long Press(long val)
        {
            // truncated result
            return val / _buttonValue;
        }

        public override string ToString()
        {
            return $"[/{_buttonValue}]";
        }
    }

    public class ReplaceButton : IButton
    {
        private char _buttonValueA;
        private char _buttonValueB;
        public ReplaceButton(long buttonValueA, long buttonValueB)
        {
            _buttonValueA = buttonValueA.ToString()[0];
            _buttonValueB = buttonValueB.ToString()[0];
        }
        public long Press(long val)
        {
            var valStr = val.ToString();
            valStr = valStr.Replace(_buttonValueA, _buttonValueB);
            return long.Parse(valStr);
        }

        public override string ToString()
        {
            return $"[{_buttonValueA}->{_buttonValueB}]";
        }
    }

    public class OctalButton : IButton
    {
        public OctalButton() { }
        public long Press(long val)
        {
            var octStr = Conversion.Oct(val);
            return long.Parse(octStr);
        }

        override public string ToString()
        {
            return "[oct]";
        }
    }

    public class BackspaceButton : IButton
    {
        public BackspaceButton() { }
        public long Press(long val)
        {
            // remove last digit
            return val / 10;
        }

        override public string ToString()
        {
            return "[bksp]";
        }
    }
}
