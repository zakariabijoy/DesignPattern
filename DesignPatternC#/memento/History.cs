namespace DesignPatternCSharp.memento;

public class History
{
    private readonly List<EditorState> _states = new List<EditorState>();

    public void Push(EditorState state)
    {
        _states.Add(state);
    }

    public EditorState? Pop()
    {
        var lastIndex = _states.Count - 1;
        var lastState = _states.Count > 0 ? _states[lastIndex] : null;
        if (lastState != null)
            _states.Remove(lastState);
        return lastState;
    }
}

