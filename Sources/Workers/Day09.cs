using AoCTools.Frame.TwoDimensions.Map.Abstracts;
using AoCTools.Loggers;
using AoCTools.Workers;
using System.Runtime.ConstrainedExecution;

namespace AoC2026.Workers
{
    public class Day09 : WorkerBase
    {
        public override object Data => _board;
        private MainBoard _board;

        protected override void ProcessDataLines()
        {
            _board = new MainBoard(DataLines.Select(l => l.ToArray()).ToArray());
        }

        protected override long WorkOneStar_Implementation()
        {
            var needMoreEdit = true;
            while (needMoreEdit)
            {
                needMoreEdit = false;
                for (var r = 0; r < _board.RowCount; r++)
                {
                    for (var c = 0; c < _board.ColCount; c++)
                    {
                        var cell = _board.GetCell(r, c);
                        if (cell.Content != MainBoardCellType.Damage)
                            continue;

                        // propagate neighboring block or close
                        if (_board.TryGetCell(r, c - 1, out var leftCell) && leftCell.RightConnection != BoardConnectionType.Open)
                            cell.LeftConnection = leftCell.RightConnection;
                        if (_board.TryGetCell(r, c + 1, out var rightCell) && rightCell.LeftConnection != BoardConnectionType.Open)
                            cell.RightConnection = rightCell.LeftConnection;
                        if (_board.TryGetCell(r - 1, c, out var topCell) && topCell.BottomConnection != BoardConnectionType.Open)
                            cell.TopConnection = topCell.BottomConnection;
                        if (_board.TryGetCell(r + 1, c, out var botCell) && botCell.TopConnection != BoardConnectionType.Open)
                            cell.BottomConnection = botCell.TopConnection;

                        var cellIsEdited = cell.SetObviousContent();
                        if (cellIsEdited)
                        {
                            needMoreEdit = true;
                            continue;
                        }
                    }
                }
            }

            if (Logger.ShowAboveSeverity <= SeverityLevel.Low)
                Logger.Log(_board.ToString());

            return _board.Cost;
        }
    }

    public class MainBoard : Map<MainBoardCell>
    {
        public MainBoard(char[][] mapCells) : base(mapCells)
        {
            for (var r = 0; r < RowCount; r++)
            {
                for (var c = 0; c < ColCount; c++)
                {
                    var cell = GetCell(r, c);
                    cell.UpdateConnections();
                }
            }

            for (var r = 0; r < RowCount; r++)
            {
                var leftCell = GetCell(r, 0);
                leftCell.LeftConnection = BoardConnectionType.Blocked;
                var rightCell = GetCell(r, ColCount - 1);
                rightCell.RightConnection = BoardConnectionType.Blocked;
            }
            for (var c = 0; c < ColCount; c++)
            {
                var topCell = GetCell(0, c);
                topCell.TopConnection = BoardConnectionType.Blocked;
                var botCell = GetCell(RowCount - 1, c);
                botCell.BottomConnection = BoardConnectionType.Blocked;
            }
        }

        public long Cost => AllCells.Sum(c => c.Cost);
    }

    public class MainBoardCell : MapCell<MainBoardCellType>
    {
        public int MaxRow { get; set; }
        public int MaxCol { get; set; }

        public BoardConnectionType TopConnection { get; set; } = BoardConnectionType.Open;
        public BoardConnectionType RightConnection { get; set; } = BoardConnectionType.Open;
        public BoardConnectionType LeftConnection { get; set; } = BoardConnectionType.Open;
        public BoardConnectionType BottomConnection { get; set; } = BoardConnectionType.Open;

        public long Cost => ((Coordinates.Row + 1) + Coordinates.Row * MaxRow + Coordinates.Col * 1000) * ContentToMicroseconds();

        public int BlockedConnectionCount =>
              (TopConnection == BoardConnectionType.Blocked ? 1 : 0)
            + (RightConnection == BoardConnectionType.Blocked ? 1 : 0)
            + (LeftConnection == BoardConnectionType.Blocked ? 1 : 0)
            + (BottomConnection == BoardConnectionType.Blocked ? 1 : 0);
        public int ClosedConnectionCount =>
              (TopConnection == BoardConnectionType.Closed ? 1 : 0)
            + (RightConnection == BoardConnectionType.Closed ? 1 : 0)
            + (LeftConnection == BoardConnectionType.Closed ? 1 : 0)
            + (BottomConnection == BoardConnectionType.Closed ? 1 : 0);

        public MainBoardCell(MainBoardCellType content, int row, int col) : base(content, row, col) { }
        public MainBoardCell(char c, int row, int col) : this((MainBoardCellType)c, row, col) { }

        public bool SetObviousContent()
        {
            // two closed connections
            if (ClosedConnectionCount == 2)
            {
                if (TopConnection == BoardConnectionType.Closed)
                {
                    if (RightConnection == BoardConnectionType.Closed)
                        Content = MainBoardCellType.CornerBotLeft;
                    else if (BottomConnection == BoardConnectionType.Closed)
                        Content = MainBoardCellType.Vertical;
                    else if (LeftConnection == BoardConnectionType.Closed)
                        Content = MainBoardCellType.CornerBotRight;
                }
                else if (RightConnection == BoardConnectionType.Closed)
                {
                    if (BottomConnection == BoardConnectionType.Closed)
                        Content = MainBoardCellType.CornerTopLeft;
                    else if (LeftConnection == BoardConnectionType.Closed)
                        Content = MainBoardCellType.Horizontal;
                }
                else if (BottomConnection == BoardConnectionType.Closed && LeftConnection == BoardConnectionType.Closed)
                    Content = MainBoardCellType.CornerTopRight;

                UpdateConnections();
                return true;
            }

            // two blocked connections
            if (BlockedConnectionCount == 2)
            {
                if (TopConnection != BoardConnectionType.Blocked)
                {
                    if (RightConnection != BoardConnectionType.Blocked)
                        Content = MainBoardCellType.CornerBotLeft;
                    else if (BottomConnection != BoardConnectionType.Blocked)
                        Content = MainBoardCellType.Vertical;
                    else if (LeftConnection != BoardConnectionType.Blocked)
                        Content = MainBoardCellType.CornerBotRight;
                }
                else if (RightConnection != BoardConnectionType.Blocked)
                {
                    if (BottomConnection != BoardConnectionType.Blocked)
                        Content = MainBoardCellType.CornerTopLeft;
                    else if (LeftConnection != BoardConnectionType.Blocked)
                        Content = MainBoardCellType.Horizontal;
                }
                else if (BottomConnection != BoardConnectionType.Blocked && LeftConnection != BoardConnectionType.Blocked)
                    Content = MainBoardCellType.CornerTopRight;

                UpdateConnections();
                return true;
            }

            return false;
        }

        public void UpdateConnections()
        {
            switch (Content)
            {
                case MainBoardCellType.CornerBotRight:
                    TopConnection = BoardConnectionType.Closed;
                    RightConnection = BoardConnectionType.Blocked;
                    LeftConnection = BoardConnectionType.Closed;
                    BottomConnection = BoardConnectionType.Blocked;
                    break;
                case MainBoardCellType.CornerBotLeft:
                    TopConnection = BoardConnectionType.Closed;
                    RightConnection = BoardConnectionType.Closed;
                    LeftConnection = BoardConnectionType.Blocked;
                    BottomConnection = BoardConnectionType.Blocked;
                    break;
                case MainBoardCellType.CornerTopRight:
                    TopConnection = BoardConnectionType.Blocked;
                    RightConnection = BoardConnectionType.Blocked;
                    LeftConnection = BoardConnectionType.Closed;
                    BottomConnection = BoardConnectionType.Closed;
                    break;
                case MainBoardCellType.CornerTopLeft:
                    TopConnection = BoardConnectionType.Blocked;
                    RightConnection = BoardConnectionType.Closed;
                    LeftConnection = BoardConnectionType.Blocked;
                    BottomConnection = BoardConnectionType.Closed;
                    break;
                case MainBoardCellType.Horizontal:
                    TopConnection = BoardConnectionType.Blocked;
                    RightConnection = BoardConnectionType.Closed;
                    LeftConnection = BoardConnectionType.Closed;
                    BottomConnection = BoardConnectionType.Blocked;
                    break;
                case MainBoardCellType.Vertical:
                    TopConnection = BoardConnectionType.Closed;
                    RightConnection = BoardConnectionType.Blocked;
                    LeftConnection = BoardConnectionType.Blocked;
                    BottomConnection = BoardConnectionType.Closed;
                    break;
                case MainBoardCellType.Obstruction:
                    TopConnection = BoardConnectionType.Blocked;
                    RightConnection = BoardConnectionType.Blocked;
                    LeftConnection = BoardConnectionType.Blocked;
                    BottomConnection = BoardConnectionType.Blocked;
                    break;
            }
        }

        public override string ToString()
        {
            return $"{(char)Content}";
        }

        private long ContentToMicroseconds()
        {
            switch (Content)
            {
                case MainBoardCellType.Vertical: return 2;
                case MainBoardCellType.Horizontal: return 3;
                case MainBoardCellType.CornerTopLeft: return 5;
                case MainBoardCellType.CornerTopRight: return 7;
                case MainBoardCellType.CornerBotLeft: return 11;
                case MainBoardCellType.CornerBotRight: return 13;
                default: return 0;
            }
        }
    }

    public enum MainBoardCellType
    {
        Damage = '.',
        Obstruction = '#',
        Vertical = '|',
        Horizontal = '-',
        CornerTopLeft = 'F',
        CornerTopRight = '7',
        CornerBotLeft = 'L',
        CornerBotRight = 'J',
    }

    public enum BoardConnectionType
    {
        Open,
        Closed,
        Blocked
    }
}
