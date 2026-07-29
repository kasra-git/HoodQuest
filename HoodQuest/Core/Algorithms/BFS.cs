using HoodQuest.Core.Graph;

namespace HoodQuest.Core.Algorithms;

internal class BFS
{
    public List<int> FindShortestPath(MyGraph graph, int start, int end)
    {
        if (!graph.IsValidVertex(start) || !graph.IsValidVertex(end))
            return [];

        if (start == end) return [start];

        var visited = new HashSet<int> { start };
        var queue = new Queue<int>();
        var previous = new Dictionary<int, int> { [start] = -1 };

        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            if (current == end) break;

            foreach (var edge in graph.GetNeighbors(current))
            {
                if (visited.Add(edge.Destination))
                {
                    previous[edge.Destination] = current;
                    queue.Enqueue(edge.Destination);
                }
            }
        }

        if (!previous.ContainsKey(end)) return [];

        var path = new List<int>();
        int currentVertex = end;

        while (currentVertex != -1)
        {
            path.Insert(0, currentVertex);
            if (currentVertex == start) break;
            if (!previous.ContainsKey(currentVertex)) break;
            currentVertex = previous[currentVertex];
        }

        return path.Count > 0 && path[0] == start ? path : [];
    }

    public int GetNextVertex(MyGraph graph, int start, int end)
    {
        var path = FindShortestPath(graph, start, end);
        return path.Count >= 2 ? path[1] : -1;
    }
}