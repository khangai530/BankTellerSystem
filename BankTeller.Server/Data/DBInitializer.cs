using BankTeller.Server.Models;
using Microsoft.EntityFrameworkCore;

using BankTeller.Server.Models;

namespace BankTeller.Server.Data;

public static class DbInitializer
{
    public static void Initialize(BankDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Accounts.Any())
        {
            context.Accounts.AddRange(
                new Account { AccountNumber = "A001", Balance = 1_000_000m },
                new Account { AccountNumber = "B001", Balance = 500_000m },
                new Account { AccountNumber = "C001", Balance = 200_000m }
            );
        }

        if (!context.CurrencyRates.Any())
{
    context.CurrencyRates.AddRange(
        new CurrencyRate { CurrencyCode = "USD", Rate = 3450m },
        new CurrencyRate { CurrencyCode = "EUR", Rate = 3750m },
        new CurrencyRate { CurrencyCode = "RUB", Rate = 38m }
    );
}

context.SaveChanges();
    }
}
