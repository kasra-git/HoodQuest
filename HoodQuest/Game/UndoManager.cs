using HoodQuest.Core.DataStructures;
using HoodQuest.Data.Models;

internal class UndoManager
{
    private readonly MyStack<GameState> _undoStack = new();

    public void SaveState(GameState state) => _undoStack.Push(state.Clone());

    public GameState? Undo()
    {
        if (!CanUndo()) return null;
        _undoStack.Pop();
        return _undoStack.Peek().Clone();
    }

    public bool CanUndo() => _undoStack.Count >= 2;
    public int GetAvailableUndoCount() => Math.Max(0, _undoStack.Count - 1);
    public void Clear() => _undoStack.Clear();
}