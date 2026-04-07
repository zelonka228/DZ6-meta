Console.WriteLine("Task 2: Import Pipeline");

try
{
    var next = ImportFlow.Next(ImportState.Mapped, ImportEvent.Parse);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

public enum ImportState
{
    Draft, Parsing, Mapped, Persisted
}

public enum ImportEvent
{
    Parse, Map, Save
}

public static class ImportFlow
{
    private static readonly Dictionary<(ImportState, ImportEvent), ImportState> Transitions = new()
    {
        [(ImportState.Draft, ImportEvent.Parse)] = ImportState.Parsing,
        [(ImportState.Parsing, ImportEvent.Map)] = ImportState.Mapped,
        [(ImportState.Mapped, ImportEvent.Save)] = ImportState.Persisted
    };

    public static ImportState Next(ImportState state, ImportEvent evt)
    {
        if (Transitions.TryGetValue((state, evt), out var next))
            return next;

        throw new InvalidOperationException($"Transition not allowed: {state} + {evt}");
    }
}