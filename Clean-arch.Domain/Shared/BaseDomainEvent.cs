using MediatR;

namespace Clean_arch.Domain.Shared
{
    public abstract class BaseDomainEvent:INotification
    {
        protected BaseDomainEvent()
        {
            CreatedDate = DateTime.Now;
        }

        public DateTime CreatedDate { get; protected set; }
    }

}
