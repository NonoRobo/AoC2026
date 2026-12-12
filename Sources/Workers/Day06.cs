using AoCTools.Frame.TwoDimensions;
using AoCTools.Loggers;
using AoCTools.Workers;
using NonoRange = AoCTools.Numbers.Range;

namespace AoC2026.Workers
{
    public class Day06 : WorkerBase
    {
        public override object Data => _graph;
        private Graph _graph = new Graph();

        public Coordinates Coord1 { get; set; }
        public Coordinates Coord2 { get; set; }
        public Coordinates Coord3 { get; set; }
        public long NodeIdToLocate { get; set; }

        private GraphNode Node1;
        private GraphNode Node2;
        private GraphNode Node3;

        protected override void ProcessDataLines()
        {
            foreach (var line in DataLines)
            {
                var parts = line.Split('-');
                long id1 = long.Parse(parts[0]);
                
                var connectParts = parts[1].Split(',');
                foreach (var connectPart in connectParts)
                {
                    _graph.AddEdge(id1, long.Parse(connectPart));
                }
            }
        }

        protected override long WorkOneStar_Implementation()
        {
            return FindCenter().Id;
        }

        private GraphNode FindCenter()
        {
            var corners = _graph.Nodes.Where(n => n.Weight == 2).ToList();
            foreach (var corner in corners)
                WeightedWalkFrom(corner);

            if (Logger.ShowAboveSeverity <= SeverityLevel.Low)
                LogTheGraph();

            return _graph.Nodes.OrderByDescending(n => n.VisitedWeightFrom.Values.Sum()).First();
        }

        protected override string WorkTwoStars_String_Implementation()
        {
            var nodeToLocate = _graph.Nodes.First(n => n.Id == NodeIdToLocate);
            Logger.Log($"ATTEMPTING TO LOCATE NODE #{NodeIdToLocate}...");

            Node1 = _graph.Nodes.First(n => n.Id == 1);
            Node2 = _graph.Nodes.First(n => n.Id == 2);
            Node3 = _graph.Nodes.First(n => n.Id == 3);

            Logger.Log("STEP ONE: Locate the node segment...");
            var coordsToLocate = FindPossibleCoordinatesForNode(nodeToLocate);
            if (coordsToLocate.Count <= 1)
            {
                return $"{coordsToLocate[0].Row},{coordsToLocate[0].Col}";
            }

            Logger.Log("STEP TWO: Locate the corners...");
            var cornerNodes = _graph.Nodes.Where(n => n.Neighbors.Count == 2).ToList();
            var possibleCornerCoordRanges = new Dictionary<GraphNode, NonoRange[]>();
            var possibleCornerCoords = new Dictionary<GraphNode, Coordinates[]>();
            foreach (var cornerNode in cornerNodes)
            {
                var allCornerCoords = FindPossibleCoordinatesForNode(cornerNode);
                possibleCornerCoords.Add(cornerNode, allCornerCoords.ToArray());
                possibleCornerCoordRanges.Add(cornerNode,
                    [
                        NonoRange.CreateFromMinMax(allCornerCoords.Min(acc => acc.Row), allCornerCoords.Max(acc => acc.Row)),
                        NonoRange.CreateFromMinMax(allCornerCoords.Min(acc => acc.Col), allCornerCoords.Max(acc => acc.Col)),
                    ]);
            }

            var topCorners = possibleCornerCoordRanges.OrderBy(pcc => pcc.Value[0].Max).Take(2).ToList();
            var topLeftCornerNode = topCorners.OrderBy(tc => tc.Value[1].Min).First().Key;
            Logger.Log($"TOP LEFT #{topLeftCornerNode.Id}");
            var topRightCornerNode = topCorners.First(tc => tc.Key.Id != topLeftCornerNode.Id).Key;
            Logger.Log($"TOP RIGHT #{topRightCornerNode.Id}");

            Logger.Log("STEP THREE: Determine segment orientation...");
            var orderedCoords = coordsToLocate.OrderBy(ctl => ctl.Row).Take(2).ToArray();
            GraphNode cornerToUse;
            if (orderedCoords[0].Col < orderedCoords[1].Col)
            {
                cornerToUse = topLeftCornerNode;
                Logger.Log($"Descending diagonal: using top left corner #{cornerToUse.Id}");
            }
            else
            {
                cornerToUse = topRightCornerNode;
                Logger.Log($"Ascending diagonal: using top right corner #{cornerToUse.Id}");
            }

            Logger.Log("STEP FOUR: Cross it...");
            var pathToCorner = FindShortestPath(nodeToLocate, cornerToUse);
            var distanceToCorner = pathToCorner.Count - 1;

            var cornerMedianRow = possibleCornerCoordRanges[cornerToUse][0].Median;
            var cornerCoords = new Coordinates(cornerMedianRow, possibleCornerCoords[cornerToUse].First(pcc => pcc.Row == cornerMedianRow).Col);
            var cornerDiamond = Coordinates.ComputeManhattanDiamond(cornerCoords, distanceToCorner);

            var commonCoord = coordsToLocate.First(ctl => cornerDiamond.Any(cd => cd.Row == ctl.Row && cd.Col == ctl.Col));
            return $"{commonCoord.Row},{commonCoord.Col}";
        }

        private List<Coordinates> FindPossibleCoordinatesForNode(GraphNode node)
        {
            Logger.Log($"Analyzing node #{node.Id}...");

            var pathTo1 = FindShortestPath(Node1, node);
            var dist1 = pathTo1.Count - 1;
            Logger.Log($"Distance between {node.Id} and 1 = {dist1}");
            var pathTo2 = FindShortestPath(Node2, node);
            var dist2 = pathTo2.Count - 1;
            Logger.Log($"Distance between {node.Id} and 2 = {dist2}");
            var pathTo3 = FindShortestPath(Node3, node);
            var dist3 = pathTo3.Count - 1;
            Logger.Log($"Distance between {node.Id} and 3 = {dist3}");

            return Coordinates.ComputeTrilateration_Manhattan(Coord1, dist1, Coord2, dist2, Coord3, dist3);
        }

        private void LogTheGraph()
        {
            foreach (var node in _graph.Nodes)
            {
                Logger.Log($"Node #{node.Id} : weight = {node.Weight} ; visit weight = {node.VisitedWeightFrom.Values.Sum()} ({string.Join(" ; ", node.VisitedWeightFrom.Select(v => $"{v.Key.Id}={v.Value}"))})");
            }
        }

        private void WeightedWalkFrom(GraphNode startNode)
        {
            var paths = new Dictionary<GraphNode, long>() { { startNode, 0 } };
            var visited = new List<GraphNode>() { startNode };

            while (paths.Any())
            {
                var shortestPathLength = paths.Values.Min();
                var shortestPathNode = paths.FirstOrDefault(p => p.Value == shortestPathLength).Key;
                paths.Remove(shortestPathNode);

                var newPathLength = shortestPathLength + shortestPathNode.Weight;
                shortestPathNode.VisitedWeightFrom.Add(startNode, newPathLength);

                foreach (var next in shortestPathNode.Neighbors)
                {
                    if (visited.Contains(next))
                        continue;

                    visited.Add(next);
                    paths.Add(next, newPathLength);
                }
            }
        }

        private List<GraphNode> FindShortestPath(GraphNode from, GraphNode to)
        {
            if (from.Id == to.Id)
                return new List<GraphNode>() { from };

            var paths = new Dictionary<List<GraphNode>, long>() { { new List<GraphNode>() { from }, 0 } };
            var visited = new List<GraphNode>() { from };

            while (paths.Any())
            {
                var shortestPathLength = paths.Values.Min();
                var shortestPath = paths.FirstOrDefault(p => p.Value == shortestPathLength).Key;
                paths.Remove(shortestPath);

                var newPathLength = shortestPathLength + 1;
                foreach (var next in shortestPath.Last().Neighbors)
                {
                    if (next == to)
                        return new List<GraphNode>(shortestPath) { next };

                    if (visited.Contains(next))
                        continue;

                    visited.Add(next);
                    paths.Add(new List<GraphNode>(shortestPath) { next }, newPathLength);
                }
            }

            Logger.Log("ERROR: Didn't find destination!", SeverityLevel.Always);
            return new List<GraphNode>();
        }
    }

    public class  Graph
    {
        public List<GraphNode> Nodes { get; set; } = new List<GraphNode>();

        public void AddNode(long id)
        {
            Nodes.Add(new GraphNode(id));
        }

        public void AddEdge(long id1, long id2, bool createNodeIfNecessary = true)
        {
            var node1 = Nodes.FirstOrDefault(n => n.Id == id1);
            if (node1 == null)
            {
                if (!createNodeIfNecessary)
                    return;

                node1 = new GraphNode(id1);
                Nodes.Add(node1);
            }

            var node2 = Nodes.FirstOrDefault(n => n.Id == id2);
            if (node2 == null)
            {
                if (!createNodeIfNecessary)
                    return;

                node2 = new GraphNode(id2);
                Nodes.Add(node2);
            }

            if (!node1.Neighbors.Contains(node2))
                node1.Neighbors.Add(node2);
            if (!node2.Neighbors.Contains(node1))
                node2.Neighbors.Add(node1);
        }

        public override string ToString()
        {
            return $"Graph with {Nodes.Count} nodes";
        }
    }

    public class  GraphNode
    {
        public long Id { get; private set; }
        public List<GraphNode> Neighbors = new List<GraphNode>();

        public long Weight => Neighbors.Count;

        public Dictionary<GraphNode, long> VisitedWeightFrom { get; } = new Dictionary<GraphNode, long>();

        public GraphNode(long id)
        {
            Id = id;
        }
    }
}
