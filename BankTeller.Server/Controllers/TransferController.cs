using Microsoft.AspNetCore.Mvc;
using BankTeller.Server.Services;
using System.Threading.Tasks;

namespace BankTeller.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransferController : ControllerBase
{
    private readonly TransferService _transferService;
    public TransferController(TransferService transferService) => _transferService = transferService;

    public class TransferRequest
    {
        public string FromAccount { get; set; } = "";
        public string ToAccount { get; set; } = "";
        public decimal Amount { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest request)
    {
        bool success = await _transferService.TransferAsync(request.FromAccount, request.ToAccount, request.Amount);
        return success ? Ok(new { Message = "Transfer successful" }) : BadRequest("Transfer failed");
    }
}