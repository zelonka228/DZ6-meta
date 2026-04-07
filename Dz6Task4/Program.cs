Console.WriteLine("Task 4: Ticket SLA");

var state = TicketState.Open;

var events = new[]
{
    TicketEvent.Assign,
    TicketEvent.Resolve,
    TicketEvent.Close
};

foreach (var evt in events)
{
    var next = TicketFlow.Next(state, evt);
    Console.WriteLine($"{state} + {evt} -> {next}");
    state = next;
}

Console.WriteLine("before");

state = TicketState.Open;

var escalation = new[]
{
    TicketEvent.Escalate,
    TicketEvent.Assign,
    TicketEvent.Resolve,
    TicketEvent.Close
};

foreach (var evt in escalation)
{
    var next = TicketFlow.Next(state, evt);
    Console.WriteLine($"{state} + {evt} -> {next}");
    state = next;
}

public enum TicketState
{
    Open, InProgress, Escalated, Resolved, Closed
}

public enum TicketEvent
{
    Assign, Resolve, Close, Escalate
}

public static class TicketFlow
{
    private static readonly Dictionary<(TicketState, TicketEvent), TicketState> Transitions = new()
    {
        [(TicketState.Open, TicketEvent.Assign)] = TicketState.InProgress,
        [(TicketState.Open, TicketEvent.Escalate)] = TicketState.Escalated,
        [(TicketState.Escalated, TicketEvent.Assign)] = TicketState.InProgress,
        [(TicketState.InProgress, TicketEvent.Resolve)] = TicketState.Resolved,
        [(TicketState.Resolved, TicketEvent.Close)] = TicketState.Closed
    };

    public static TicketState Next(TicketState state, TicketEvent evt)
    {
        if (Transitions.TryGetValue((state, evt), out var next))
            return next;

        throw new InvalidOperationException($"Invalid: {state} + {evt}");
    }
}