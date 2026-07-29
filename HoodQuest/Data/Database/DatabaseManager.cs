using Microsoft.Data.Sqlite;
using HoodQuest.Data.Models;

namespace HoodQuest.Data.Database;

internal class SqliteDatabaseManager : IDisposable
{
    private readonly string _connectionString;
    private SqliteConnection? _connection;

    public SqliteDatabaseManager()
    {
        var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "hoodquest.db");
        _connectionString = $"Data Source={dbPath}";
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = new SqliteCommand(@"
            CREATE TABLE IF NOT EXISTS Users (
                Username TEXT PRIMARY KEY,
                PasswordHash TEXT NOT NULL,
                Score INTEGER NOT NULL DEFAULT 0,
                HighestScore INTEGER NOT NULL DEFAULT 0,
                GamesPlayed INTEGER NOT NULL DEFAULT 0,
                LastPlayed TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );
            CREATE INDEX IF NOT EXISTS idx_users_highestscore ON Users(HighestScore DESC);
            CREATE INDEX IF NOT EXISTS idx_users_username ON Users(Username);
        ", connection);
        command.ExecuteNonQuery();
    }

    private SqliteConnection GetConnection()
    {
        if (_connection is null || _connection.State == System.Data.ConnectionState.Closed)
        {
            _connection = new SqliteConnection(_connectionString);
            _connection.Open();
        }
        return _connection;
    }

    private static User? MapUser(SqliteDataReader reader) => reader.Read() ? new User
    {
        Username = reader.GetString(0),
        PasswordHash = reader.GetString(1),
        Score = reader.GetInt32(2),
        HighestScore = reader.GetInt32(3),
        GamesPlayed = reader.GetInt32(4),
        LastPlayed = DateTime.Parse(reader.GetString(5)),
        CreatedAt = DateTime.Parse(reader.GetString(6))
    } : null;

    public bool UserExists(string username)
    {
        using var connection = GetConnection();
        using var command = new SqliteCommand("SELECT COUNT(*) FROM Users WHERE Username = @username", connection);
        command.Parameters.AddWithValue("@username", username);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public User? GetUser(string username)
    {
        using var connection = GetConnection();
        using var command = new SqliteCommand("SELECT * FROM Users WHERE Username = @username", connection);
        command.Parameters.AddWithValue("@username", username);
        using var reader = command.ExecuteReader();
        return MapUser(reader);
    }

    public void CreateUser(User user)
    {
        using var connection = GetConnection();
        using var command = new SqliteCommand(@"
            INSERT INTO Users (Username, PasswordHash, Score, HighestScore, GamesPlayed, LastPlayed, CreatedAt)
            VALUES (@username, @passwordHash, @score, @highestScore, @gamesPlayed, @lastPlayed, @createdAt)
        ", connection);
        command.Parameters.AddWithValue("@username", user.Username);
        command.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
        command.Parameters.AddWithValue("@score", user.Score);
        command.Parameters.AddWithValue("@highestScore", user.HighestScore);
        command.Parameters.AddWithValue("@gamesPlayed", user.GamesPlayed);
        command.Parameters.AddWithValue("@lastPlayed", user.LastPlayed.ToString("o"));
        command.Parameters.AddWithValue("@createdAt", user.CreatedAt.ToString("o"));
        command.ExecuteNonQuery();
    }

    public void UpdateUserScore(string username, int score, int highestScore, int gamesPlayed)
    {
        using var connection = GetConnection();
        using var command = new SqliteCommand(@"
            UPDATE Users SET Score = @score, HighestScore = @highestScore, GamesPlayed = @gamesPlayed, LastPlayed = @lastPlayed
            WHERE Username = @username
        ", connection);
        command.Parameters.AddWithValue("@username", username);
        command.Parameters.AddWithValue("@score", score);
        command.Parameters.AddWithValue("@highestScore", highestScore);
        command.Parameters.AddWithValue("@gamesPlayed", gamesPlayed);
        command.Parameters.AddWithValue("@lastPlayed", DateTime.Now.ToString("o"));
        command.ExecuteNonQuery();
    }

    public List<User> GetAllUsers()
    {
        var users = new List<User>();
        using var connection = GetConnection();
        using var command = new SqliteCommand("SELECT * FROM Users ORDER BY HighestScore DESC", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(new User
            {
                Username = reader.GetString(0),
                PasswordHash = reader.GetString(1),
                Score = reader.GetInt32(2),
                HighestScore = reader.GetInt32(3),
                GamesPlayed = reader.GetInt32(4),
                LastPlayed = DateTime.Parse(reader.GetString(5)),
                CreatedAt = DateTime.Parse(reader.GetString(6))
            });
        }
        return users;
    }

    public void DeleteUser(string username)
    {
        using var connection = GetConnection();
        using var command = new SqliteCommand("DELETE FROM Users WHERE Username = @username", connection);
        command.Parameters.AddWithValue("@username", username);
        command.ExecuteNonQuery();
    }

    public void ClearAllData()
    {
        using var connection = GetConnection();
        using var command = new SqliteCommand("DELETE FROM Users", connection);
        command.ExecuteNonQuery();
    }

    public void Dispose()
    {
        _connection?.Close();
        _connection?.Dispose();
    }
}