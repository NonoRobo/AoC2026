using AoCTools.Loggers;
using AoCTools.Workers;

namespace AoC2026.Workers
{
    public class Day06 : WorkerBase
    {
        public override object Data => _graph;
        private Graph _graph = new Graph();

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
            var corners = _graph.Nodes.Where(n => n.Weight == 2).ToList();
            foreach (var corner in corners)
                WeightedWalkFrom(corner);

            if (Logger.ShowAboveSeverity <= SeverityLevel.Low)
                LogTheGraph();

            var heaviest = _graph.Nodes.OrderByDescending(n => n.VisitedWeightFrom.Values.Sum()).First();
            return heaviest.Id;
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
