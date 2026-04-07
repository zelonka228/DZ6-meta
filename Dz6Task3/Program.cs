Console.WriteLine("Task 3: Deployment Validation");

var required = new List<(DeployState, DeployEvent)>
{
    (DeployState.Planned, DeployEvent.Build),
    (DeployState.Building, DeployEvent.Test),
    (DeployState.Testing, DeployEvent.Deploy),
    (DeployState.Deploying, DeployEvent.Done)
};

var transitions = new Dictionary<(DeployState, DeployEvent), DeployState>
{
    [(DeployState.Planned, DeployEvent.Build)] = DeployState.Building,
    [(DeployState.Building, DeployEvent.Test)] = DeployState.Testing,
    [(DeployState.Testing, DeployEvent.Deploy)] = DeployState.Deploying,
    [(DeployState.Deploying, DeployEvent.Done)] = DeployState.Done
};

var errors = new List<string>();

foreach (var pair in required)
{
    if (!transitions.ContainsKey(pair))
        errors.Add($"Missing: {pair.Item1} + {pair.Item2}");
}

Console.WriteLine($"Errors: {errors.Count}");

public enum DeployState
{
    Planned, Building, Testing, Deploying, Done
}

public enum DeployEvent
{
    Build, Test, Deploy, Done
}