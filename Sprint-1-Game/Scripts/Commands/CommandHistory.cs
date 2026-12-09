using System.Collections.Generic;
using Scripts.Game;

public class CommandHistory
{
    private readonly Stack<Level> History = new();

    public bool ExecuteCommand(ICommand command, Level level)
    {
        Level snapshot = level.Clone();

        if (!command.Execute())
            return false;

        History.Push(snapshot);
        return true;
    }

    public Level Undo(Level currentLevel)
    {
        if (History.Count == 0)
            return currentLevel;

        return History.Pop();
    }

    public bool CanUndo()
    {
        return History.Count > 0;
    }

    public void Clear()
    {
        History.Clear();
    }
}