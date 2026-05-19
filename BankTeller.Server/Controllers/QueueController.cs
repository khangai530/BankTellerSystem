using Microsoft.AspNetCore.Mvc;
using BankTeller.Server.Services;
using System.Threading.Tasks;

namespace BankTeller.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueueController : ControllerBase
{
    private readonly QueueService _queueService;
    public QueueController(QueueService queueService) => _queueService = queueService;

    [HttpPost("getNumber")]
    public async Task<IActionResult> GetNumber() => Ok(new { Number = await _queueService.GetNextNumberAsync() });

    [HttpPost("callNext")]
    public async Task<IActionResult> CallNext()
    {
        var next = await _queueService.CallNextAsync();
        return next == null ? BadRequest("No waiting customers") : Ok(new { Number = next });
    }

    [HttpGet("current")]
    public IActionResult GetCurrent() => Ok(new { Number = _queueService.GetCurrentServingNumber() });
}