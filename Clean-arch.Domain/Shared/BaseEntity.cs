using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.Shared
{
    public abstract class BaseEntity
    {
        protected BaseEntity(DateTime createdDate)
        {
            CreatedDate = new DateTime();
        }

        public long Id { get; private set; }

        public DateTime CreatedDate { get; private set; }
    }

    public abstract class BaseDomainEvent
    {
        protected BaseDomainEvent()
        {
            CreatedDate = new DateTime();
        }

        public DateTime CreatedDate { get; protected set; }
    }

    public abstract class AggregateRoot : BaseEntity
    {
        private readonly List<BaseDomainEvent> _domainEvents = new();

        protected AggregateRoot(DateTime createdDate)
            : base(createdDate)
        {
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

}
