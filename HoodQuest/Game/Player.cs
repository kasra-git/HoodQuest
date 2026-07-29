internal class Player
{
    public int Position { get; set; } = -1;
    public int Score { get; set; } = 0;
    public string Username { get; set; } = string.Empty;
    public bool IsWinner { get; set; } = false;

    public Player() { }

    public Player(string username) => Username = username;

    public void Reset()
    {
        Position = -1;
        Score = 0;
        IsWinner = false;
    }

    public void AddScore(int points) => Score += points;
}