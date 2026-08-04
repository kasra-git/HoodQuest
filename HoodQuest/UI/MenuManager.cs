using HoodQuest.Core.Graph;
using HoodQuest.Data.Models;
using HoodQuest.Data.Repositories;
using HoodQuest.Game;
using HoodQuest.Helpers;

namespace HoodQuest.UI;

internal class MenuManager : IDisposable
{
    private readonly UserRepository _userRepository = new();
    private GameManager? _gameManager;
    private User? _currentUser;
    private bool _isRunning = true;

    public void ShowMainMenu()
    {
        while (_isRunning)
        {
            GameDisplay.ClearConsole();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║        MAIN MENU        ║");
            Console.ResetColor();
            Console.WriteLine();

            if (_currentUser != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($" '{_currentUser.Username}'");
                Console.ResetColor();
                Console.WriteLine();
            }

            var options = _currentUser == null
                ? new[] { ("1", "Register An Account"), ("2", "Login to An Account"), ("3", "Leaderboard"), ("0", "Exit Game") }
                : new[] { ("1", "Start Game"), ("2", "Leaderboard"), ("3", "View Profile"), ("4", "Logout"), ("0", "Exit Game") };

            foreach (var (key, label) in options)
                Console.WriteLine($"  {key}. {label}");

            Console.WriteLine();
            Console.Write("  Select an option: ");
            HandleMainMenuInput(Console.ReadLine() ?? "");
        }
    }

    private void HandleMainMenuInput(string input)
    {
        if (_currentUser == null)
        {
            switch (input)
            {
                case "1": ShowRegisterMenu(); break;
                case "2": ShowLoginMenu(); break;
                case "3": ShowLeaderboard(); break;
                case "0": ExitGame(); break;
                default: ShowError("Invalid option!"); break;
            }
        }
        else
        {
            switch (input)
            {
                case "1": StartGame(); break;
                case "2": ShowLeaderboard(); break;
                case "3": ShowProfile(); break;
                case "4": Logout(); break;
                case "0": ExitGame(); break;
                default: ShowError("Invalid option!"); break;
            }
        }
    }

    private void ShowRegisterMenu()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("║      REGISTER ACCOUNT      ║");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("  ➤  Enter username: ");
        string username = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(username)) { ShowError("Username cannot be empty!"); return; }
        if (_userRepository.UserExists(username)) { ShowError($"Username '{username}' already exists!"); return; }
        if (username.Length > 10) { ShowError("Username cannot exceed 10 characters!"); return; }

        Console.Write("  ➤  Enter password: ");
        string password = ReadPassword();
        if (string.IsNullOrWhiteSpace(password) || password.Length < 3) { ShowError("Password must be at least 3 characters long!"); return; }

        Console.Write("  ➤  Confirm password: ");
        if (password != ReadPassword()) { ShowError("Passwords do not match!"); return; }

        var newUser = new User(username, Hashing.HashPassword(password));
        if (_userRepository.AddUser(newUser))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n    '{username}' registered successfully!");
            Console.ResetColor();
            Thread.Sleep(1500);
            _currentUser = _userRepository.GetUser(username);
        }
        else ShowError($"Failed to register '{username}' account");
    }

    private void ShowLoginMenu()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("║        LOGIN        ║");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("  ➤  Username: ");
        string username = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(username)) { ShowError("Username cannot be empty!"); return; }

        Console.Write("  ➤  Password: ");
        string password = ReadPassword();
        if (string.IsNullOrWhiteSpace(password)) { ShowError("Password cannot be empty!"); return; }

        if (_userRepository.AuthenticateUser(username, Hashing.HashPassword(password)))
        {
            _currentUser = _userRepository.GetUser(username);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n     Welcome back '{username}'");
            Console.ResetColor();
            Thread.Sleep(1500);
        }
        else ShowError("Invalid username or password!");
    }

    private void ShowLeaderboard()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ║               LEADERBOARD               ║");
        Console.ResetColor();
        Console.WriteLine();

        var allUsers = _userRepository.GetAllUsers();
        allUsers.Sort((a, b) => b.HighestScore.CompareTo(a.HighestScore));

        if (allUsers.Count == 0) Console.WriteLine("  No players found!");
        else
        {
            Console.WriteLine("  Rank   Players                        Score");
            Console.WriteLine("  ───────────────────────────────────────────");
            int rank = 1;
            foreach (var user in allUsers.Take(10))
            {
                Console.WriteLine($"  {rank,2}      {user.Username,-10}                       {user.HighestScore}");
                rank++;
            }
            Console.WriteLine("  ───────────────────────────────────────────");
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    private void ShowGameRules()
    {
        Console.WriteLine("  GAME RULES");
        Console.WriteLine("  ─────────────────────────────────────────────────────────────────────────");
        Console.WriteLine("  • Reach Grandma's house (Vertex V) to win!");
        Console.WriteLine("  • +3 points: Choose next vertex matching Dijkstra's recommended path");
        Console.WriteLine("  • +1 point: Choose a valid vertex different from recommended path");
        Console.WriteLine("  • -2 points: Use Undo");
        Console.WriteLine("  • +5 points: Reach Grandma's house");
        Console.WriteLine("  • Wolf moves when dice shows an even number");
        Console.WriteLine("  ─────────────────────────────────────────────────────────────────────────");
        Console.WriteLine();
        Console.WriteLine("  Press any key to begin...");
        Console.ReadKey();
    }

    private void StartGame()
    {
        GameDisplay.Reset();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("║ STARTING GAME...    ");
        Console.ResetColor();
        Console.WriteLine();

        _gameManager = new GameManager(_currentUser!.Username);
        _gameManager.StartNewGame();
        ShowGameRules();
        RunGameLoop();

        if (_gameManager.IsGameOver)
        {
            _userRepository.UpdateScore(_currentUser.Username, _gameManager.FinalScore);
            _currentUser = _userRepository.GetUser(_currentUser.Username);
        }
    }

    private void RunGameLoop()
    {
        bool playing = true;
        bool gameEnded = false;

        while (playing && !gameEnded)
        {
            var dijkstraPath = _gameManager!.GetDijkstraPath();
            var nextVertex = _gameManager.GetDijkstraNextVertex();

            GameDisplay.SetRecommendedPath(dijkstraPath.path);
            GameDisplay.DisplayMap(_gameManager.GetGraph(), _gameManager.GetPlayer().Position,
                _gameManager.GetWolf().Position, _gameManager.GetPlayer().Score, dijkstraPath.path);

            if (_gameManager.IsGameOver) { Console.ReadKey(); gameEnded = true; break; }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($" ★ Recommended Path: ");
            if (dijkstraPath.path.Count > 0)
            {
                Console.Write(string.Join(" → ", dijkstraPath.path.Select(MyGraph.GetVertexLabel)));
                Console.WriteLine($" (Distance: {dijkstraPath.distance})");
            }
            else Console.WriteLine("No path found!");
            Console.ResetColor();
            Console.WriteLine();

            var adjacent = _gameManager.GetPlayerAdjacentVertices();
            Console.Write("🚪 Available Moves: ");
            if (adjacent.Count == 0) Console.WriteLine("No moves available!");
            else
            {
                foreach (int vertex in adjacent)
                {
                    string label = MyGraph.GetVertexLabel(vertex);
                    string marker = vertex == nextVertex ? " ★" : "";
                    string danger = vertex == _gameManager.GetWolf().Position ? " ⚠️" : "";
                    string isGrandma = vertex == 19 ? " 🏠" : "";
                    int weight = _gameManager.GetGraph().GetEdgeWeight(_gameManager.GetPlayer().Position, vertex);

                    Console.ForegroundColor = vertex == nextVertex ? ConsoleColor.DarkYellow :
                                             vertex == _gameManager.GetWolf().Position ? ConsoleColor.Red :
                                             vertex == 19 ? ConsoleColor.Yellow : ConsoleColor.Cyan;
                    Console.Write($"{label}{marker}{danger}{isGrandma} (w:{weight})  ");
                    Console.ResetColor();
                }
                Console.WriteLine();
            }

            Console.WriteLine();
            Console.ForegroundColor = _gameManager.CanUndo() ? ConsoleColor.Green : ConsoleColor.DarkGray;
            Console.WriteLine($" ↩️ Undo available ({_gameManager.GetUndoCount()} moves)");
            Console.ResetColor();
            Console.WriteLine("───────────────────────────────────────────────────────────────");

            Console.Write("    ➤  Enter letter to move, 'undo', or 'exit': ");
            string input = Console.ReadLine()?.Trim().ToUpper() ?? "";

            if (input == "EXIT") { GameDisplay.Reset(); playing = false; break; }
            if (input == "UNDO")
            {
                if (!_gameManager.CanUndo()) { ShowError("Cannot undo! No moves have been made yet."); continue; }
                if (_gameManager.UndoMove())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n  ✅ Undo successful! (-2 points)");
                    Console.ResetColor();
                    Thread.Sleep(500);
                }
                else ShowError("Undo failed!");
                continue;
            }

            if (input.Length == 1 && char.IsLetter(input[0]))
            {
                int targetVertex = MyGraph.GetVertexNumber(input[0]);
                if (targetVertex != -1 && _gameManager.IsVertexValid(targetVertex))
                {
                    if (!_gameManager.GetPlayerAdjacentVertices().Contains(targetVertex))
                    { ShowError($"Can't move to {input[0]}! Not adjacent."); continue; }

                    _gameManager.MovePlayer(targetVertex);
                    if (!_gameManager.IsGameOver)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n  ✅ Moved!");
                        Console.ResetColor();
                        Thread.Sleep(300);
                    }
                }
                else ShowError($"Invalid vertex!");
            }
            else ShowError("Invalid command!");
        }

        if (_gameManager.IsGameOver)
        {
            _userRepository.UpdateScore(_currentUser!.Username, _gameManager.FinalScore);
            _currentUser = _userRepository.GetUser(_currentUser.Username);
            GameDisplay.Reset();
        }
    }

    private void ShowProfile()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ║              USER PROFILE               ║");
        Console.ResetColor();
        Console.WriteLine("  ───────────────────────────────────────────");
        Console.WriteLine($"  Username: '{_currentUser!.Username}'");
        Console.WriteLine($"  Last Score: '{_currentUser.Score}'");
        Console.WriteLine($"  Highest Score Ever: '{_currentUser.HighestScore}'");
        Console.WriteLine($"  Games Played: '{_currentUser.GamesPlayed / 2}'");
        Console.WriteLine($"  Last Played: '{_currentUser.LastPlayed:yyyy-MM-dd HH:mm}'");
        Console.WriteLine($"  Account Created: '{_currentUser.CreatedAt:yyyy-MM-dd HH:mm}'");
        Console.WriteLine("  ───────────────────────────────────────────");
        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    private void Logout()
    {
        _currentUser = null;
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  Logged out successfully!");
        Console.ResetColor();
        Thread.Sleep(1000);
    }

    private void ExitGame()
    {
        _isRunning = false;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n  👋 Thank you for playing HoodQuest");
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("  Press any key to exit...");
        Console.ReadKey();
    }

    private string ReadPassword()
    {
        string password = "";
        ConsoleKeyInfo key;
        do
        {
            key = Console.ReadKey(true);
            if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
            {
                password += key.KeyChar;
                Console.Write("*");
            }
            else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password = password[..^1];
                Console.Write("\b \b");
            }
        } while (key.Key != ConsoleKey.Enter);
        Console.WriteLine();
        return password;
    }

    private void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n  ❌ {message}");
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("     Press any key to continue...");
        Console.ReadKey();
    }

    public void Dispose() => _userRepository?.Dispose();
}