
using BankTeller.Server.Data;
using Microsoft.EntityFrameworkCore;

namespace BankTeller.Server.Services;

public class TransferService
{
    private readonly BankDbContext _context;
    public TransferService(BankDbContext context) => _context = context;

    public async Task<bool> TransferAsync(string fromAccount, string toAccount, decimal amount)
    {
        var from = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == fromAccount);
        var to = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == toAccount);
        if (from == null || to == null || from.Balance < amount) return false;
        from.Balance -= amount;
        to.Balance += amount;
        await _context.SaveChangesAsync();
        return true;
    }
}