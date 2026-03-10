using KRT.Bank.Domain.Enums;
using KRT.Bank.Domain.Events;
using KRT.Bank.Domain.Exceptions;
using KRT.Bank.Domain.Primitives;
using KRT.Bank.Domain.ValueObjects;


namespace KRT.Bank.Domain.Entities
{
    public sealed class Account : AggregateRoot
    {
        private Account() : base(Guid.NewGuid()) 
        {
        }

        private Account(Guid id, string fullName, Cpf cpf, AccountStatus status)
            : base(id)
        {
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
            Cpf = cpf ?? throw new ArgumentNullException(nameof(cpf));
            Status = status;
            CreatedAt = DateTime.UtcNow;

            AddDomainEvent(new AccountCreatedEvent(id, fullName, cpf.Value, status));
        }

        public string FullName { get; private set; }
        public Cpf Cpf { get; private set; }
        public AccountStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        public static Account Create(string fullName, string cpfNumber)
        {
            var cpf = new Cpf(cpfNumber);
            var id = Guid.NewGuid();            

            return new Account(id, fullName, cpf, AccountStatus.Active);
        }

        public void Update(string fullName, AccountStatus status)
        {
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
            Status = status;
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new AccountUpdatedEvent(Id, fullName, Cpf.Value, status));
        }

        public void Deactivate()
        {
            if (Status == AccountStatus.Inactive)
                throw new DomainException("Conta está Inativa");

            Status = AccountStatus.Inactive;
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new AccountDeactivatedEvent(Id, FullName, Cpf.Value));
        }

        public void Activate()
        {
            if (Status == AccountStatus.Active)
                throw new DomainException("Conta esta ativa");

            Status = AccountStatus.Active;
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new AccountActivatedEvent(Id, FullName, Cpf.Value));
        }
    }
}
