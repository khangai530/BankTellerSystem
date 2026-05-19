using Microsoft.AspNetCore.Mvc;
using BankTeller.Server.Services;
using Microsoft.AspNetCore.SignalR;
using BankTeller.Server.Hubs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BankTeller.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CurrencyController : ControllerBase
{
    private readonly CurrencyService _currencyService;
    private readonly IHubContext<CurrencyHub> _hubContext;

    public CurrencyController(CurrencyService currencyService, IHubContext<CurrencyHub> hubContext)
    {
        _currencyService = currencyService;
        _hubContext = hubContext;
    }

    [HttpGet]
    public IActionResult GetRates() => Ok(_currencyService.Rates);

    [HttpPost("update")]
    public async Task<IActionResult> UpdateRates([FromBody] Dictionary<string, decimal> newRates)
    {
        await _currencyService.UpdateRatesAsync(newRates);
        await _hubContext.Clients.Group("RatesGroup").SendAsync("RatesChanged", _currencyService.Rates);
        return Ok();
    }
}