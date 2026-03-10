using KRT.Bank.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KRT.Bank.Application.DTOs
{
    public record CreateAccountRequest(string FullName, string Cpf);

    public record UpdateAccountRequest(string FullName, AccountStatus Status);

    public record AccountResponse(
        Guid Id,
        string FullName,
        string Cpf,
        AccountStatus Status,
        DateTime CreatedAt,
        DateTime? UpdatedAt);
}
