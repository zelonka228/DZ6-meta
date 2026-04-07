# Plugin Lifecycle — Задача 1

💡 Мотивація
- Без формалізованої FSM розробник зберігає у пам'яті усі можливі переходи між станами плагінів. Це призводить до помилок, пропусків валідації та труднощів з розширенням системи: легко пропустити новий стан або перейти через невідомий шлях. Також відсутня єдина точка визначення допустимих переходів. FSM дозволяє конвертувати неявні домовленості у явну, перевірювану спецификацію.

## 1. Мотивація (розгорнуте пояснення)
- В домені плагінів життєвий цикл — це контракт між хостом і розширенням. Без FSM неможливо швидко перевірити, чи всі переходи дозволені та відповідні інваріанти дотримані, що може призвести до неочікуваних станів або провалів у роботі плагіна.

# Before
```csharp
public static PluginState Next(PluginState state, PluginEvent evt)
{
    if (state == PluginState.Discovered && evt == PluginEvent.Load)
        return PluginState.Loaded;
    if (state == PluginState.Loaded && evt == PluginEvent.Validate)
        return PluginState.Validated;
    if (state == PluginState.Validated && evt == PluginEvent.Activate)
        return PluginState.Active;
    if (state == PluginState.Active && evt == PluginEvent.Disable)
        return PluginState.Disabled;
    if (state == PluginState.Active && evt == PluginEvent.Fail)
        return PluginState.Failed;
    if (state == PluginState.Failed && evt == PluginEvent.Retry)
        return PluginState.Loaded;
    return state; // прихований self-loop для будь-якого невідомого переходу
}
```

# Changes
```csharp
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

    // Явна обробка невідомих переходів
    throw new InvalidOperationException($"Invalid transition: {state} + {evt}");
}
```

# Result
- Код компілюється та дає детальну помилку для невідомих переходів.
- Очікуваний вихід: Discovered + Load → Loaded; будь-який невідомий перехід кидає InvalidOperationException з поясненням.
- Внесена єдина явна політика unknown: throw.

## Висновок
- Вибір явної таблиці переходів та throw як policy дозволяє швидко виявляти помилки та додає простір для валідності переходів.
