# Deployment Validation — Задача 3

💡 Мотивація
- Без формалізованого FSM та валідатора існує ризик того, що потрібні переходи відсутні в таблиці переходів. Це призводить до runtime-крахів або неконтрольованої поведінки системи. Валідація дозволяє заздалегідь виявити неповноту таблиці переходів та забезпечити надходження тільки валідних переходів.

## Before
```csharp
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
    [(DeployState.Building, DeployEvent.Test)] = DeployState.Testing
    // Testing → Deploy и Deploying → Done — відсутні
};

var errors = new List<string>();

foreach (var pair in required)
{
    if (!transitions.ContainsKey(pair))
        errors.Add($"Missing: {pair.Item1} + {pair.Item2}");
}

Console.WriteLine($"Errors: {errors.Count}");
```

## Зміни
```csharp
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
var missing = new List<(DeployState, DeployEvent)>();

foreach (var pair in required)
{
    if (!transitions.ContainsKey(pair))
        missing.Add(pair);
}
foreach (var pair in missing)
    errors.Add($"Missing: {pair.Item1} + {pair.Item2}");

Console.WriteLine($"Errors: {errors.Count}");
```

## Результат
- Після доповнення словника переходів до таблиці, валідатор виявляє помилки та повідомляє конкретні відсутні переходи.
- Очікуваний вивід після виправлення: Errors: 0

## Висновок
- Валідатор порівнює список обов'язкових переходів з фактичними та допомагає уникнути запізнілої чи невірної конфігурації пайплайну.
