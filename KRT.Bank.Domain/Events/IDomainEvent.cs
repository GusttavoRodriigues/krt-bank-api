using KRT.Bank.Domain.Enums;


namespace KRT.Bank.Domain.Events
{
    public interface IDomainEvent
    {
        DateTime OccurredOn { get; }
        Guid EventId { get; }
    }

    public abstract record DomainEvent : IDomainEvent
    {
        protected DomainEvent()
        {
            EventId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }

        public DateTime OccurredOn { get; }
        public Guid EventId { get; }
    }

    public record AccountCreatedEvent(Guid AccountId, string FullName, string Cpf, AccountStatus Status)
        : DomainEvent;

    public record AccountUpdatedEvent(Guid AccountId, string FullName, string Cpf, AccountStatus Status)
        : DomainEvent;

    public record AccountDeactivatedEvent(Guid AccountId, string FullName, string Cpf)
        : DomainEvent;

    public record AccountActivatedEvent(Guid AccountId, string FullName, string Cpf)
        : DomainEvent;
}
