# Session Tests — Задача 5

💡 Мотивація
- Розробка повного FSM для сесій з перевіркою edge-case важлива, щоб уникнути false confidence, коли нескладні тести не перевіряють повну поведінку. Вимагається повна таблиця переходів та тестування на unknown-переходи.

## Before
```csharp
public static class SessionFsm
{
    public static SessionState Next(SessionState state, SessionEvent evt)
        => throw new NotImplementedException(); // ← реалізувати!
}
```

## Зміни
```csharp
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
```

## Результат
- Співзвучні зведення тестів: базовий сценарій (New + Login → Authenticated), оновлення (Authenticated + Refresh → Refreshing), повернення (Refreshing + Done → Authenticated), вихід (Authenticated + Logout → LoggedOut).
- Додано тест на невідомий перехід: New + Logout повинен кидати виняток (fail-fast).
- Очікуваний загальний результат: Passed: 5/5.

## Висновок
- Реалізовано повну таблицю переходів і стабільний протокол тестування, включаючи edge-case та unknown-перехід.
