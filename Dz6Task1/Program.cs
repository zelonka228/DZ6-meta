Console.WriteLine("Task 1: Plugin Lifecycle");

var next = PluginFlow.Next(PluginState.Discovered, PluginEvent.Load);
Console.WriteLine($"Discovered + Load -> {next}");

public enum PluginState
{
    Discovered, Loaded, Validated, Active, Disabled, Failed
}

public enum PluginEvent
{
    Load, Validate, Activate, Disable, Fail, Retry
}

public static class PluginFlow
{
    private static readonly Dictionary<(PluginState, PluginEvent), PluginState> Transitions = new()
    {
        [(PluginState.Discovered, PluginEvent.Load)] = PluginState.Loaded,
        [(PluginState.Loaded, PluginEvent.Validate)] = PluginState.Validated,
        [(PluginState.Validated, PluginEvent.Activate)] = PluginState.Active,
        [(PluginState.Active, PluginEvent.Disable)] = PluginState.Disabled,
        [(PluginState.Active, PluginEvent.Fail)] = PluginState.Failed,
        [(PluginState.Failed, PluginEvent.Retry)] = PluginState.Loaded
    };

    public static PluginState Next(PluginState state, PluginEvent evt)
    {
        if (Transitions.TryGetValue((state, evt), out var next))
            return next;

        throw new InvalidOperationException($"Invalid transition: {state} + {evt}");
    }
}