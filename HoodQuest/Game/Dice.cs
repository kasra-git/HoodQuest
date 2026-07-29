namespace HoodQuest.Game;

internal class Dice
{
    private readonly Random _random = new();

    public int Roll() => _random.Next(1, 7);
}