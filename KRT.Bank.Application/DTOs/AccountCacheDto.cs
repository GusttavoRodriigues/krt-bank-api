using KRT.Bank.Domain.Entities;
using KRT.Bank.Domain.Enums;
using KRT.Bank.Domain.Primitives;

namespace KRT.Bank.Application.DTOs;

public class AccountCacheDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public AccountStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public AccountCacheDto() { }

    public AccountCacheDto(Account account)
    {
        Id = account.Id;
        FullName = account.FullName;
        Cpf = account.Cpf.Value;
        Status = account.Status;
        CreatedAt = account.CreatedAt;
        UpdatedAt = account.UpdatedAt;
    }

    public Account ToEntity()
    {

        var account = Account.Create(FullName, Cpf);

        var idField = typeof(AggregateRoot).GetProperty("Id")?.SetMethod;
        idField?.Invoke(account, new object[] { Id });

        var createdAtField = typeof(AggregateRoot).GetProperty("CreatedAt")?.SetMethod;
        createdAtField?.Invoke(account, new object[] { CreatedAt });

        if (Status != AccountStatus.Active)
        {
            if (Status == AccountStatus.Inactive)
            {
                var statusField = typeof(Account).GetProperty("Status")?.SetMethod;
                statusField?.Invoke(account, new object[] { Status });
            }
        }

        return account;
    }
}