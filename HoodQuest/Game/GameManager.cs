using HoodQuest.Core.Algorithms;
using HoodQuest.Core.Graph;
using HoodQuest.Data.Models;
using HoodQuest.Helpers;
using HoodQuest.UI;

namespace HoodQuest.Game;

internal class GameManager
{
    private readonly MyGraph _graph;
    private readonly Player _player;
    private readonly Wolf _wolf;
    private readonly Dice _dice;
    private readonly Dijkstra _dijkstra;
    private readonly BFS _bfs;
    private readonly UndoManager _undoManager;
    private readonly Random _random;

    public GameState CurrentState { get; private set; }
    public bool IsGameOver { get; private set; }
    public string GameResult { get; private set; }
    public int FinalScore { get; private set; }

    public GameManager(string username)
    {
        _graph = new MyGraph();
        _player = new Player(username);
        _wolf = new Wolf();
        _dice = new Dice();
        _dijkstra = new Dijkstra();
        _bfs = new BFS();
        _undoManager = new UndoManager();
        _random = new Random();
    }

    public void StartNewGame()
    {
        _player.Reset();
        _wolf.Reset();
        _undoManager.Clear();

        IsGameOver = false;
        GameResult = "ongoing";
        FinalScore = 0;

        _player.Position = GetRandomStartPosition();
        _wolf.Position = GetRandomStartPosition();

        // Ensure player and wolf don't start at same position or Grandma's house
        while (_wolf.Position == _player.Position ||
               _wolf.Position == Constants.V)
            _wolf.Position = GetRandomStartPosition();

        while (_player.Position == Constants.V)
            _player.Position = GetRandomStartPosition();

        _player.Score = 0;
        CurrentState = new GameState(_player.Position, _wolf.Position, 0, 0);
        _undoManager.SaveState(CurrentState);
    }

    private int GetRandomStartPosition()
    {
        var vertices = _graph.GetVertices()
            .Where(v => v != Constants.V)
            .ToList();
        return vertices[_random.Next(vertices.Count)];
    }

    public (List<int> path, int distance) GetDijkstraPath()
    {
        return _dijkstra.FindShortestPath(_graph, _player.Position, Constants.V);
    }

    public int GetDijkstraNextVertex()
    {
        return _dijkstra.GetNextVertex(_graph, _player.Position, Constants.V);
    }

    public bool MovePlayer(int targetVertex)
    {
        if (IsGameOver || !_graph.IsValidVertex(targetVertex))
            return false;

        if (!IsAdjacent(_player.Position, targetVertex))
            return false;

        // ✅ Save state BEFORE making any changes

        int dijkstraNext = GetDijkstraNextVertex();
        _player.Position = targetVertex;
        UpdateScore(targetVertex, dijkstraNext);
        MoveWolf();
        CurrentState.PlayerPosition = _player.Position;
        CurrentState.WolfPosition = _wolf.Position;
        CurrentState.CurrentScore = _player.Score;
        CurrentState.TurnNumber++;

        _undoManager.SaveState(CurrentState);

        // Calculate score


        // Check game over conditions
        if (CheckWinCondition()) return true;
        if (CheckLoseCondition()) return true;


        return true;
    }

    private void UpdateScore(int targetVertex, int dijkstraNext)
    {
        int pointsEarned;
        string message;

        if (targetVertex == dijkstraNext)
        {
            pointsEarned = Constants.FOLLOW_RECOMMENDATION_POINTS;
            message = $"✅ +{pointsEarned} points (Followed Dijkstra's path)";
        }
        else
        {
            pointsEarned = Constants.ALTERNATIVE_PATH_POINTS;
            message = $"➕ +{pointsEarned} point (Alternative path)";
        }

        _player.AddScore(pointsEarned);
        CurrentState.CurrentScore += pointsEarned;
        Console.WriteLine($"  {message}");
    }

    private bool CheckWinCondition()
    {
        if (_player.Position != Constants.V)
            return false;

        _player.AddScore(Constants.WIN_BONUS_POINTS);
        CurrentState.CurrentScore += Constants.WIN_BONUS_POINTS;
        _player.IsWinner = true;

        // ✅ Don't end game immediately - just mark as game over
        IsGameOver = true;
        GameResult = "win";
        CurrentState.IsGameOver = true;
        CurrentState.Result = "win";
        FinalScore = _player.Score;

        // ✅ Store the result message to display on map
        GameDisplay.SetGameResult($"🎉 CONGRATULATIONS! You reached Grandma's house! Final Score: {FinalScore}", ConsoleColor.Green);

        return true;
    }

    private bool CheckLoseCondition()
    {
        if (_player.Position != _wolf.Position)
            return false;

        // ✅ Don't end game immediately - just mark as game over
        IsGameOver = true;
        GameResult = "lose";
        CurrentState.IsGameOver = true;
        CurrentState.Result = "lose";
        FinalScore = _player.Score;

        // ✅ Store the result message to display on map
        GameDisplay.SetGameResult("😱 Oh no! The wolf caught you! Press any key to continue...", ConsoleColor.Red);

        return true;
    }

    private void EndGame(string result, string message)
    {
        IsGameOver = true;
        GameResult = result;
        CurrentState.IsGameOver = true;
        CurrentState.Result = result;
        FinalScore = _player.Score;

        var color = result == "win" ? ConsoleColor.Green : ConsoleColor.Red;
        Console.ForegroundColor = color;
        Console.WriteLine($"  {message}");
        Console.WriteLine($"  🎯 FINAL SCORE: {FinalScore}");
        Console.ResetColor();
    }

    private void MoveWolf()
    {
        if (IsGameOver) return;

        int diceRoll = _dice.Roll();

        // Wolf moves only on even dice rolls
        if (diceRoll % 2 != 0) return;

        var path = _bfs.FindShortestPath(_graph, _wolf.Position, _player.Position);
        if (path.Count < 2) return;

        int nextWolfPosition = path[1];
        if (!IsAdjacent(_wolf.Position, nextWolfPosition)) return;

        _wolf.Position = nextWolfPosition;
        CurrentState.WolfPosition = _wolf.Position;
        CurrentState.TurnNumber++;

        // Check if wolf caught player
        if (_wolf.Position == _player.Position)
        {
            EndGame("lose", "😱 The wolf caught you!");
        }
    }

    private bool IsAdjacent(int source, int destination)
    {
        return _graph.GetNeighbors(source).Any(e => e.Destination == destination);
    }

    public bool UndoMove()
    {
        if (!_undoManager.CanUndo())
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ No moves to undo!");
            Console.ResetColor();
            return false;
        }

        GameState previousState = _undoManager.Undo();
        if (previousState == null)
            return false;

        // Restore only positions
        _player.Position = previousState.PlayerPosition;
        _wolf.Position = previousState.WolfPosition;

        CurrentState.PlayerPosition = previousState.PlayerPosition;
        CurrentState.WolfPosition = previousState.WolfPosition;
        CurrentState.TurnNumber = previousState.TurnNumber;

        // Apply undo penalty
        _player.Score = Math.Max(0, _player.Score - 2);
        CurrentState.CurrentScore = _player.Score;

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("↩️ Undo used (-2 points)");
        Console.ResetColor();

        return true;
    }

    public bool CanUndo() => _undoManager.CanUndo();
    public int GetUndoCount() => _undoManager.GetAvailableUndoCount();

    public List<int> GetPlayerAdjacentVertices()
    {
        return _graph.GetNeighbors(_player.Position)
            .Select(e => e.Destination)
            .ToList();
    }

    public MyGraph GetGraph() => _graph;
    public Player GetPlayer() => _player;
    public Wolf GetWolf() => _wolf;
    public int GetTurnNumber() => CurrentState.TurnNumber;
    public bool IsVertexValid(int vertex) => _graph.IsValidVertex(vertex);
}