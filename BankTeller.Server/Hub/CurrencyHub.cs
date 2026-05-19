using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace BankTeller.Server.Hubs;

public class CurrencyHub : Hub
{
    public async Task SubscribeRates()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "RatesGroup");
    }
}