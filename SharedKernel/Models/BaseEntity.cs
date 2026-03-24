using MediatR;

namespace SharedKernel.Models
{
    public abstract class BaseEntity : INotification
    {
        public Guid Id { get; set;  } = Guid.NewGuid();
        public bool IsDeleted { get; private set;  }
        public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DateledDate { get; private set; }

        public void Delete()
        {
            IsDeleted = true;
            DateledDate = DateTimeOffset.UtcNow;
        }

        private readonly List<INotification> _domainEvents = [];
        public IReadOnlyList<INotification> DomainEvents => _domainEvents;

        public void RiseDomainEvent(INotification domainEvent)
        {
            if (domainEvent == null)
                return;

            _domainEvents.Add(domainEvent);
        }

        public void ClearDomainEvents()
        {
            if (_domainEvents.Count == 0)
                return;

            _domainEvents.Clear();
        }
    }
}
