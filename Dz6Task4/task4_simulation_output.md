# Ticket SLA — Задача 4

💡 Мотивація
- Без чіткої FSM легко отримати незрозумілий поведінковий паттерн: нелегальні переходи, самоперехід, відсутність правдоподібного сценарію. FSM та симуляція дозволяють випробувати нормальний потік та escalation-потік в одному контрактному ланцюжку переходів.

## Before
```csharp
var state = TicketState.Open;
var events = new[] {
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
var escalation = new[] {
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
```

## Зміни
```csharp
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
```

## Результат
- Перший та другий сценарії тепер детерміновані відповідно до таблиці переходів. Нелегальні переходи кидають InvalidOperationException з поясненням.
- Вихід симуляцій:
- Нормальний потік: Open + Assign → InProgress; InProgress + Resolve → Resolved; Resolved + Close → Closed
- Escalation-потік: Open + Escalate → Escalated; Escalated + Assign → InProgress; InProgress + Resolve → Resolved; Resolved + Close → Closed

## Висновок
- Симуляція обох сценаріїв підтверджує, що обрана структура переходів працює передбачувано та відсутні нелегальні переходи.
