namespace HoodQuest.Core.Graph;

internal class Edge(int destination, int weight)
{
    public int Destination { get; set; } = destination;
    public int Weight { get; set; } = weight;
}