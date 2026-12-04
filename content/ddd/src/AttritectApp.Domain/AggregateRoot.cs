namespace AttritectApp.Domain;

/// <summary>
/// Base for aggregates: collects domain events. After a save the engine reads <see cref="DomainEvents"/>, dispatches
/// each event to its handlers and calls <see cref="ClearDomainEvents"/>. No engine reference is needed for that.
/// </summary>
public abstract class AggregateRoot
{
    private readonly List<object> _domainEvents = [];

    public IReadOnlyList<object> DomainEvents => _domainEvents;

    public void ClearDomainEvents() => _domainEvents.Clear();

    protected void Raise(object domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }
}
