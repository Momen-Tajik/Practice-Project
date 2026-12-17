using System.ComponentModel.DataAnnotations.Schema;

namespace Clean_arch.Domain.Shared;

public abstract class BaseEntity
{
    public long Id { get; private set; }

    public DateTime CreatedDate { get; private set; }

    protected BaseEntity(DateTime createdDate)
    {
        CreatedDate = createdDate;
    }
}

public abstract class AggregateRoot : BaseEntity
{
    private readonly List<BaseDomainEvent> _domainEvents = new();

    public Guid AggregateId { get; protected set; }

    protected AggregateRoot(DateTime createdDate)
        : base(createdDate)
    {
        AggregateId = Guid.NewGuid();
    }

    [NotMapped]
    public IReadOnlyCollection<BaseDomainEvent> DomainEvents
        => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(BaseDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}