using BankTeller.Server.Data;
using Microsoft.EntityFrameworkCore;

namespace BankTeller.Server.Services;

public class QueueService
{
    private readonly BankDbContext _context;
    private int? _lastCalledNumber = null;

    public QueueService(BankDbContext context) => _context = context;

    public async Task<int> GetNextNumberAsync()
    {
        var last = await _context.QueueNumbers
            .OrderByDescending(q => q.Number)
            .FirstOrDefaultAsync();
        int next = (last?.Number ?? 0) + 1;
        _context.QueueNumbers.Add(new Models.QueueNumber
        {
            Number = next,
            CreatedAt = DateTime.UtcNow,
            IsCalled = false
        });
        await _context.SaveChangesAsync();
        return next;
    }

    public async Task<int?> CallNextAsync()
    {
        var next = await _context.QueueNumbers
            .Where(q => !q.IsCalled)
            .OrderBy(q => q.Number)
            .FirstOrDefaultAsync();
        if (next == null) return null;
        next.IsCalled = true;
        await _context.SaveChangesAsync();
        _lastCalledNumber = next.Number;
        return next.Number;
    }

    public int? GetCurrentServingNumber() => _lastCalledNumber;
}