
using System;
using System.Collections.Generic;
using System.Linq;
using BankTeller.Server.Data;
using Microsoft.EntityFrameworkCore;

namespace BankTeller.Server.Services;

public class CurrencyService
{
    private readonly BankDbContext _context;
    private Dictionary<string, decimal> _rates;

    public CurrencyService(BankDbContext context)
    {
        _context = context;
        _rates = _context.CurrencyRates.ToDictionary(r => r.CurrencyCode, r => r.Rate);
    }

    public Dictionary<string, decimal> Rates => _rates;

    public event Action<Dictionary<string, decimal>>? OnRatesChanged;

    public async Task UpdateRatesAsync(Dictionary<string, decimal> newRates)
    {
        foreach (var kv in newRates)
        {
            var existing = await _context.CurrencyRates
                .FirstOrDefaultAsync(r => r.CurrencyCode == kv.Key);
            if (existing == null)
            {
                _context.CurrencyRates.Add(new Models.CurrencyRate
                {
                    CurrencyCode = kv.Key,
                    Rate = kv.Value
                });
            }
            else
            {
                existing.Rate = kv.Value;
            }
        }
        await _context.SaveChangesAsync();
        _rates = await _context.CurrencyRates.ToDictionaryAsync(r => r.CurrencyCode, r => r.Rate);
        OnRatesChanged?.Invoke(_rates);
    }
}