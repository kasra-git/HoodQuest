namespace HoodQuest.Data.Models;

internal class User(string username = "", string passwordHash = "") : IComparable<User>
{
    public string Username { get; set; } = username;
    public string PasswordHash { get; set; } = passwordHash;
    public int Score { get; set; } = 0;
    public int HighestScore { get; set; } = 0;
    public int GamesPlayed { get; set; } = 0;
    public DateTime LastPlayed { get; set; } = DateTime.Now;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int CompareTo(User? other)
    {
        if (other is null) return 1;
        int scoreComparison = other.HighestScore.CompareTo(HighestScore);
        return scoreComparison != 0 ? scoreComparison : string.Compare(Username, other.Username, StringComparison.Ordinal);
    }

    public override string ToString() => $"Username: {Username}, Highest Score: {HighestScore}, Last Played: {LastPlayed:yyyy-MM-dd HH:mm}";

    public override bool Equals(object? obj) => obj is User other && Username == other.Username;
    public override int GetHashCode() => Username?.GetHashCode() ?? 0;
}