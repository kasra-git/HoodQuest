using HoodQuest.Helpers;
namespace HoodQuest.Core.Graph;

internal class MyGraph
{
    private readonly Dictionary<int, List<Edge>> _adjacencyList = new();
    private int _vertexCount;

    public MyGraph() => BuildGameMap();

    private void BuildGameMap()
    {
        for (int i = 1; i <= 19; i++) AddVertex(i);

        var edges = new[]
        {
            (Constants.A, Constants.B, 3), (Constants.A, Constants.F, 6),
            (Constants.B, Constants.C, 2), (Constants.C, Constants.D, 5),
            (Constants.D, Constants.E, 1), (Constants.E, Constants.G, 3),
            (Constants.F, Constants.G, 4), (Constants.F, Constants.J, 6),
            (Constants.G, Constants.W, 5), (Constants.G, Constants.M, 4),
            (Constants.J, Constants.K, 3), (Constants.J, Constants.P, 5),
            (Constants.K, Constants.W, 2), (Constants.K, Constants.R, 3),
            (Constants.W, Constants.M, 3), (Constants.M, Constants.S, 1),
            (Constants.O, Constants.P, 3), (Constants.O, Constants.Q, 2),
            (Constants.P, Constants.R, 1), (Constants.R, Constants.S, 2),
            (Constants.R, Constants.T, 4), (Constants.Q, Constants.T, 5),
            (Constants.Q, Constants.V, 5), (Constants.T, Constants.U, 2),
            (Constants.S, Constants.U, 6), (Constants.U, Constants.V, 3)
        };

        foreach (var (src, dst, weight) in edges)
            AddUndirectedEdge(src, dst, weight);
    }

    public void AddVertex(int vertex)
    {
        if (_adjacencyList.TryAdd(vertex, new List<Edge>()))
            _vertexCount++;
    }

    public void AddUndirectedEdge(int source, int destination, int weight)
    {
        AddDirectedEdge(source, destination, weight);
        AddDirectedEdge(destination, source, weight);
    }

    public void AddDirectedEdge(int source, int destination, int weight)
    {
        if (!_adjacencyList.ContainsKey(source)) AddVertex(source);
        if (!_adjacencyList.ContainsKey(destination)) AddVertex(destination);
        _adjacencyList[source].Add(new Edge(destination, weight));
    }

    public List<Edge> GetNeighbors(int vertex) =>
        _adjacencyList.GetValueOrDefault(vertex) ?? new List<Edge>();

    public List<int> GetVertices() => new(_adjacencyList.Keys);
    public int VertexCount => _vertexCount;
    public bool IsValidVertex(int vertex) => _adjacencyList.ContainsKey(vertex);

    public bool HasEdge(int source, int destination) =>
        _adjacencyList.TryGetValue(source, out var edges) && edges.Any(e => e.Destination == destination);

    public int GetEdgeWeight(int source, int destination) =>
        _adjacencyList.TryGetValue(source, out var edges)
            ? edges.FirstOrDefault(e => e.Destination == destination)?.Weight ?? -1
            : -1;

    private static readonly Dictionary<int, string> _labelMap = new()
    {
        {1, "A"}, {2, "B"}, {3, "C"}, {4, "D"}, {5, "E"},
        {6, "F"}, {7, "G"}, {8, "J"}, {9, "K"}, {10, "W"},
        {11, "M"}, {12, "O"}, {13, "P"}, {14, "R"}, {15, "S"},
        {16, "Q"}, {17, "T"}, {18, "U"}, {19, "V"}
    };

    private static readonly Dictionary<char, int> _numberMap = new()
    {
        {'A', 1}, {'B', 2}, {'C', 3}, {'D', 4}, {'E', 5},
        {'F', 6}, {'G', 7}, {'J', 8}, {'K', 9}, {'W', 10},
        {'M', 11}, {'O', 12}, {'P', 13}, {'R', 14}, {'S', 15},
        {'Q', 16}, {'T', 17}, {'U', 18}, {'V', 19}
    };

    public static string GetVertexLabel(int vertex) =>
        _labelMap.GetValueOrDefault(vertex, "?");

    public static int GetVertexNumber(char label) =>
        _numberMap.GetValueOrDefault(char.ToUpper(label), -1);

    public static int GetVertexNumber(string label) =>
        string.IsNullOrEmpty(label) || label.Length != 1 ? -1 : GetVertexNumber(label[0]);
}