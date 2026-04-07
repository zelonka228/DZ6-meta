# Import Pipeline — Задача 2

💡 Мотивація
- Існує дві різні стратегії обробки невідомих переходів: Fail-Fast (уся непередбачувана навігація кидає помилку) та Self-Loop (невідомі переходи ігноруються, система залишається стабільною). В одному методі змішування обох стратегій призводить до непередбачуваної поведінки.
- Необхідно вибрати одну константну стратегію та застосовувати її повністю по всьому пайплайну, щоб забезпечити передбачуваність та простоту тестування.

## Вибір стратегії (рекомендована)
- Fail-Fast: будь-який невідомий перехід кидає InvalidOperationException. Помилки виявляються одразу, підходить для раннього виявлення помилок у конфігураціях пайплайна.

# Before
```csharp
public static ImportState Next(ImportState state, ImportEvent evt)
{
    if (state == ImportState.Draft && evt == ImportEvent.Parse)
        return ImportState.Parsing;
    if (state == ImportState.Parsing && evt == ImportEvent.Map)
        return ImportState.Mapped;
    if (state == ImportState.Mapped && evt == ImportEvent.Save)
        return ImportState.Persisted;
    if (state == ImportState.Draft)
        return state; // self-loop ← policy A
    if (state == ImportState.Parsing && evt == ImportEvent.Parse)
        throw new Exception("Already parsing"); // policy B
    return state; // знову policy A для всього іншого
}
```

## Зміни
```csharp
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
    // Fail-Fast policy: незрозумілі переходи — виняток
    throw new InvalidOperationException($"Transition not allowed: {state} + {evt}");
}
```

## Результат
- Однозначна поведінка для кожного (state, event): всі відомі переходи описані у словнику, усі невідомі — кидають InvalidOperationException з зрозумілим повідомленням.
- Вибрана політика дозволяє виявляти помилки на етапі моделювання й виконання.
- Пояснення прикладу: якщо викликати Next(Mapped, Parse), викидається InvalidOperationException, що відповідає обраній Fail-Fast стратегії.

## Висновок
- Впроваджена єдина послідовна стратегія обробки невідомих переходів (Fail-Fast) з використанням словника переходів, що забезпечує передбачувану поведінку та легку розширюваність.
