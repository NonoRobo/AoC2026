using AoCTools.Frame.TwoDimensions.Map.Abstracts;
using AoCTools.Loggers;
using AoCTools.Workers;

namespace AoC2026.Workers
{
    public class Day03 : WorkerBase
    {
        public override object Data => _map;
        private ForestMap _map;

        protected override void ProcessDataLines()
        {
            _map = new ForestMap(DataLines.Select(l => l.ToCharArray()).ToArray());
        }

        protected override long WorkOneStar_Implementation()
        {
            return CountStraightSquares();
        }

        protected override long WorkTwoStars_Implementation()
        {
            return CountRotatedSquares();
        }

        private long CountStraightSquares()
        {
            var squareCount = 0;
            Logger.Log("Looking for straight squares...");
            for (int i = 0; i < _map.RowCount; i++)
            {
                for (int j = 0; j < _map.ColCount; j++)
                {
                    var cell = _map.MapCells[i][j];
                    if (cell.Content == ForestCellType.Nothing)
                        continue;

                    Logger.Log($"> Found a tree at {cell.Coordinates}...");
                    for (int k = 1; i + k < _map.RowCount && j + k < _map.ColCount; k++)
                    {
                        var cornerCell = _map.MapCells[i + k][j + k];
                        if (cornerCell.Content == ForestCellType.Nothing)
                            continue;

                        Logger.Log($">> Found an opposing tree at {cornerCell.Coordinates}...");
                        var rightCell = _map.MapCells[i + k][j];
                        var leftCell = _map.MapCells[i][j + k];
                        if (cornerCell.Content == ForestCellType.Tree && rightCell.Content == ForestCellType.Tree && leftCell.Content == ForestCellType.Tree)
                        {
                            Logger.Log($">>> Found a square of trees!");
                            squareCount++;
                        }
                    }
                }
            }
            return squareCount;
        }

        private long CountRotatedSquares()
        {
            var squareCount = 0;
            Logger.Log("Looking for rotated squares...");
            for (int i = 0; i < _map.RowCount; i++)
            {
                for (int j = 0; j < _map.ColCount; j++)
                {
                    for (int w = 1; i + w < _map.RowCount && j + w < _map.ColCount; w++)
                    {
                        Logger.Log($"> Scouting in square of size {w} with reference at ({i},{j})...");

                        for (int x = 0; x < w; x++)
                        {
                            var topCell = _map.MapCells[i + x][j];
                            if (topCell.Content == ForestCellType.Nothing)
                                continue;

                            Logger.Log($">> Found a top tree at {topCell.Coordinates}...");
                            var rightCell = _map.MapCells[i + w][j + x];
                            if (rightCell.Content == ForestCellType.Nothing)
                                continue;

                            Logger.Log($">> Found a right tree at {rightCell.Coordinates}...");
                            var bottomCell = _map.MapCells[i + w - x][j + w];
                            if (bottomCell.Content == ForestCellType.Nothing)
                                continue;

                            Logger.Log($">> Found a bottom tree at {bottomCell.Coordinates}...");
                            var leftCell = _map.MapCells[i][j + w - x];
                            if (leftCell.Content == ForestCellType.Nothing)
                                continue;

                            Logger.Log($">> Found a left tree at {leftCell.Coordinates}...");
                            Logger.Log($">>> >>> >>> >>> Found a rotated square!! {i},{j} with size {w} and rot {x}");
                            squareCount++;
                        }
                    }
                }
            }
            return squareCount;
        }
    }

    public class ForestMap : Map<ForestCell>
    {
        public ForestMap(ForestCell[][] mapCells) : base(mapCells)
        { }
        public ForestMap(char[][] charCells) : base(charCells)
        { }
    }

    public class ForestCell : MapCell<ForestCellType>
    {
        public ForestCell(char content, int row, int col) : base((ForestCellType)content, row, col)
        { }

        public override string ToString()
        {
            return Content switch
            {
                ForestCellType.Nothing => ".",
                ForestCellType.Tree => "#",
                _ => "?"
            };
        }
    }

    public enum ForestCellType
    {
        Nothing = '.',
        Tree = '#'
    }
}
