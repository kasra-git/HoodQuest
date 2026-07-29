using HoodQuest.Core.DataStructures;
using HoodQuest.Data.Database;
using HoodQuest.Data.Models;

namespace HoodQuest.Data.Repositories;

internal class UserRepository : IDisposable
{
    private readonly SqliteDatabaseManager _database = new();
    private HashTable<string, User> _userHashTable = new();
    private BST<User> _scoreBST = new();
    private MaxHeap<User> _scoreMaxHeap = new();

    public UserRepository() => LoadUsers();

    private void LoadUsers()
    {
        foreach (var user in _database.GetAllUsers())
        {
            _userHashTable.Insert(user.Username, user);
            _scoreBST.Insert(user);
            _scoreMaxHeap.Insert(user);
        }
    }

    public bool AddUser(User user)
    {
        if (_userHashTable.ContainsKey(user.Username)) return false;
        _database.CreateUser(user);
        _userHashTable.Insert(user.Username, user);
        _scoreBST.Insert(user);
        _scoreMaxHeap.Insert(user);
        return true;
    }

    public User GetUser(string username) => _userHashTable.Get(username);
    public bool UserExists(string username) => _userHashTable.ContainsKey(username);

    public bool AuthenticateUser(string username, string passwordHash)
    {
        var user = GetUser(username);
        return user != null && user.PasswordHash == passwordHash;
    }

    public void UpdateScore(string username, int newScore)
    {
        var user = GetUser(username);
        if (user == null) return;

        _scoreBST.Delete(user);
        _scoreMaxHeap.Remove(user);

        user.Score = newScore;
        user.LastPlayed = DateTime.Now;
        user.GamesPlayed++;

        if (newScore > user.HighestScore)
            user.HighestScore = newScore;

        _scoreBST.Insert(user);
        _scoreMaxHeap.Insert(user);
        _database.UpdateUserScore(username, newScore, user.HighestScore, user.GamesPlayed);
    }

    public User GetTopPlayer() => _scoreMaxHeap.Peek();
    public List<User> GetAllUsers() => _database.GetAllUsers();

    public void ClearAllData()
    {
        _userHashTable = new HashTable<string, User>();
        _scoreBST = new BST<User>();
        _scoreMaxHeap = new MaxHeap<User>();
        _database.ClearAllData();
    }

    public void Dispose() => _database?.Dispose();
}