namespace HoodQuest.Data.Models;

internal class GameState
{
    public int PlayerPosition { get; set; } = -1;
    public int WolfPosition { get; set; } = -1;
    public int CurrentScore { get; set; } = 0;
    public int TurnNumber { get; set; } = 0;
    public bool IsGameOver { get; set; } = false;
    public string Result { get; set; } = "ongoing";

    public GameState() { }

    public GameState(int playerPos, int wolfPos, int score, int turn)
    {
        PlayerPosition = playerPos;
        WolfPosition = wolfPos;
        CurrentScore = score;
        TurnNumber = turn;
    }

    public GameState Clone() => new()
    {
        PlayerPosition = PlayerPosition,
        WolfPosition = WolfPosition,
        CurrentScore = CurrentScore,
        TurnNumber = TurnNumber,
        IsGameOver = IsGameOver,
        Result = Result
    };
}