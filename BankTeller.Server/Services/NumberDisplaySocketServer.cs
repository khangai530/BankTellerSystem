using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BankTeller.Server.Services;

public class NumberDisplaySocketServer : BackgroundService
{
    private readonly ILogger<NumberDisplaySocketServer> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private TcpListener? _listener;
    private readonly List<TcpClient> _clients = new();
    private readonly object _clientsLock = new();

    public NumberDisplaySocketServer(ILogger<NumberDisplaySocketServer> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _listener = new TcpListener(IPAddress.Loopback, 8888);
        _listener.Start();
        _logger.LogInformation("Socket server started on port 8888");

        _ = Task.Run(async () =>
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var client = await _listener.AcceptTcpClientAsync(stoppingToken);
                    lock (_clientsLock) _clients.Add(client);
                    _logger.LogInformation("Display connected");
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex) { _logger.LogError(ex, "Accept error"); }
            }
        }, stoppingToken);

        int? lastNumber = null;
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var queueService = scope.ServiceProvider.GetRequiredService<QueueService>();
                var current = queueService.GetCurrentServingNumber();
                if (current != lastNumber)
                {
                    lastNumber = current;
                    if (current.HasValue)
                    {
                        byte[] data = Encoding.UTF8.GetBytes($"NUMBER:{current}");
                        lock (_clientsLock)
                        {
                            foreach (var client in _clients.ToArray())
                            {
                                if (client.Connected)
                                {
                                    try { client.GetStream().Write(data); }
                                    catch { _clients.Remove(client); }
                                }
                                else _clients.Remove(client);
                            }
                        }
                    }
                }
            }
            await Task.Delay(100, stoppingToken);
        }
    }
}