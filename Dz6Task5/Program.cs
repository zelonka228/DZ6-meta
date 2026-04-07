Console.WriteLine("Task 5: Session Tests");

var passed = 0;
var total = 0;

Check(SessionFsm.Next(SessionState.New, SessionEvent.Login) == SessionState.Authenticated);
Check(SessionFsm.Next(SessionState.Authenticated, SessionEvent.Refresh) == SessionState.Refreshing);
Check(SessionFsm.Next(SessionState.Refreshing, SessionEvent.Done) == SessionState.Authenticated);
Check(SessionFsm.Next(SessionState.Authenticated, SessionEvent.Logout) == SessionState.LoggedOut);

CheckThrows(() => SessionFsm.Next(SessionState.New, SessionEvent.Logout));

Console.WriteLine($"Passed: {passed}/{total}");

void Check(bool condition)
{
    total++;
    if (condition) passed++;
}

void CheckThrows(Action action)
{
    total++;
    try
    {
        action();
    }
    catch
    {
        passed++;
    }
}

public enum SessionState
{
    New, Authenticated, Refreshing, LoggedOut
}

public enum SessionEvent
{
    Login, Refresh, Done, Logout
}

public static class SessionFsm
{
    private static readonly Dictionary<(SessionState, SessionEvent), SessionState> Transitions = new()
    {
        [(SessionState.New, SessionEvent.Login)] = SessionState.Authenticated,
        [(SessionState.Authenticated, SessionEvent.Refresh)] = SessionState.Refreshing,
        [(SessionState.Refreshing, SessionEvent.Done)] = SessionState.Authenticated,
        [(SessionState.Authenticated, SessionEvent.Logout)] = SessionState.LoggedOut
    };

    public static SessionState Next(SessionState state, SessionEvent evt)
    {
        if (Transitions.TryGetValue((state, evt), out var next))
            return next;

        throw new InvalidOperationException($"Invalid: {state} + {evt}");
    }
}