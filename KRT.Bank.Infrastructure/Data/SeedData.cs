using KRT.Bank.Domain.Entities;

namespace KRT.Bank.Infrastructure.Data;

public static class SeedData
{
    //Para testes
    public static void Initialize(ApplicationDbContext context)
    {
        if (context.Accounts.Any())
        {
            return; 
        }

        var accounts = new List<Account>
        {
            Account.Create("testes", "868.199.510-35"), 
        };

        context.Accounts.AddRange(accounts);
        context.SaveChanges();
    }
}