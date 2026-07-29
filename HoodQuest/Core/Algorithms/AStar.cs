using HoodQuest.Core.Graph;

namespace HoodQuest.Core.Algorithms;

internal class AStar
{
    private class AStarNode(int vertex, int g, int h, int parent = -1) : IComparable<AStarNode>
    {
        public int Vertex { get; } = vertex;
        public int G { get; set; } = g;
        public int H { get; set; } = h;
        public int Parent { get; set; } = parent;
        public int F => G + H;
        public int CompareTo(AStarNode other) => F.CompareTo(other.F);
    }

    public (List<int> path, int distance) FindShortestPath(MyGraph graph, int start, int end)
    {
        if (!graph.IsValidVertex(start) || !graph.IsValidVertex(end))
            return (new List<int>(), int.MaxValue);

        var openList = new List<AStarNode>();
        var closedSet = new HashSet<int>();
        var cameFrom = new Dictionary<int, int>();
        var gScore = graph.GetVertices().ToDictionary(v => v, _ => int.MaxValue);

        gScore[start] = 0;
        openList.Add(new AStarNode(start, 0, Heuristic(start, end)));

        while (openList.Count > 0)
        {
            openList.Sort((a, b) => a.F.CompareTo(b.F));
            var current = openList[0];
            openList.RemoveAt(0);

            if (current.Vertex == end)
            {
                var path = new List<int>();
                int currentVertex = end;
                while (currentVertex != start && cameFrom.ContainsKey(currentVertex))
                {
                    path.Insert(0, currentVertex);
                    currentVertex = cameFrom[currentVertex];
                }
                path.Insert(0, start);
                return (path, gScore[end]);
            }

            closedSet.Add(current.Vertex);

            foreach (var edge in graph.GetNeighbors(current.Vertex))
            {
                if (closedSet.Contains(edge.Destination)) continue;

                int tentativeG = gScore[current.Vertex] + edge.Weight;

                if (tentativeG < gScore[edge.Destination])
                {
                    cameFrom[edge.Destination] = current.Vertex;
                    gScore[edge.Destination] = tentativeG;

                    int h = Heuristic(edge.Destination, end);
                    var existing = openList.Find(n => n.Vertex == edge.Destination);
                    if (existing != null)
                    {
                        if (tentativeG < existing.G)
                        {
                            existing.G = tentativeG;
                            existing.H = h;
                            existing.Parent = current.Vertex;
                        }
                    }
                    else
                    {
                        openList.Add(new AStarNode(edge.Destination, tentativeG, h, current.Vertex));
                    }
                }
            }
        }

        return (new List<int>(), int.MaxValue);
    }

    private static int Heuristic(int current, int target) => Math.Abs(current - target);
}