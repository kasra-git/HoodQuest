using HoodQuest.Core.Graph;

namespace HoodQuest.Core.Algorithms;

internal class Dijkstra
{
    private class DijkstraNode(int vertex, int distance) : IComparable<DijkstraNode>
    {
        public int Vertex { get; } = vertex;
        public int Distance { get; } = distance;
        public int CompareTo(DijkstraNode other) => Distance.CompareTo(other.Distance);
    }

    public (List<int> path, int distance) FindShortestPath(MyGraph graph, int start, int end)
    {
        if (!graph.IsValidVertex(start) || !graph.IsValidVertex(end))
            return ([], int.MaxValue);

        if (start == end) return ([start], 0);

        var distances = new Dictionary<int, int>();
        var previous = new Dictionary<int, int>();

        foreach (int vertex in graph.GetVertices())
        {
            distances[vertex] = int.MaxValue;
            previous[vertex] = -1;
        }

        distances[start] = 0;
        var pq = new List<DijkstraNode> { new(start, 0) };

        while (pq.Count > 0)
        {
            pq.Sort((a, b) => a.Distance.CompareTo(b.Distance));
            var current = pq[0];
            pq.RemoveAt(0);

            if (current.Vertex == end) break;
            if (current.Distance > distances[current.Vertex]) continue;

            foreach (var edge in graph.GetNeighbors(current.Vertex))
            {
                int newDist = distances[current.Vertex] + edge.Weight;

                if (newDist < distances[edge.Destination])
                {
                    distances[edge.Destination] = newDist;
                    previous[edge.Destination] = current.Vertex;
                    pq.Add(new DijkstraNode(edge.Destination, newDist));
                }
            }
        }

        if (distances[end] == int.MaxValue) return ([], int.MaxValue);

        var path = new List<int>();
        int currentVertex = end;

        while (currentVertex != -1)
        {
            path.Insert(0, currentVertex);
            if (currentVertex == start) break;
            currentVertex = previous[currentVertex];
        }

        return path.Count > 0 && path[0] == start ? (path, distances[end]) : ([], int.MaxValue);
    }

    public int GetNextVertex(MyGraph graph, int start, int end)
    {
        var (path, _) = FindShortestPath(graph, start, end);
        return path.Count >= 2 ? path[1] : start == end ? start : -1;
    }
}