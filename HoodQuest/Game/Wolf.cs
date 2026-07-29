namespace HoodQuest.Game;

internal class Wolf
{
    public int Position { get; set; } = -1;
    public bool HasCaughtPlayer { get; set; } = false;

    public void Reset()
    {
        Position = -1;
        HasCaughtPlayer = false;
    }

    public void MoveTo(int newPosition) => Position = newPosition;
}