using static System.Runtime.InteropServices.JavaScript.JSType;

using Microsoft.EntityFrameworkCore;
using BankTeller.Server.Models;

namespace BankTeller.Server.Data;

public class BankDbContext : DbContext
{
    public BankDbContext(DbContextOptions<BankDbContext> options) : base(options) { }

    public DbSet<QueueNumber> QueueNumbers { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<CurrencyRate> CurrencyRates { get; set; }
}