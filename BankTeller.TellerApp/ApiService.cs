using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BankTeller.TellerApp
{
    public class ApiService
    {
        private readonly HttpClient _http = new() { BaseAddress = new Uri("https://localhost:7080/") };

        public async Task<int?> CallNextAsync()
        {
            var response = await _http.PostAsync("api/Queue/callNext", null);
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<CallNextResponse>(json, options);
            return result?.Number;
        }

        public async Task<bool> TransferAsync(string from, string to, decimal amount)
        {
            var req = new TransferRequest { FromAccount = from, ToAccount = to, Amount = amount };
            var content = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json");
            var response = await _http.PostAsync("api/Transfer", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<Dictionary<string, decimal>> GetRatesAsync()
        {
            return await _http.GetFromJsonAsync<Dictionary<string, decimal>>("api/Currency") ?? new();
        }

        public async Task UpdateRatesAsync(Dictionary<string, decimal> rates)
        {
            var content = new StringContent(JsonSerializer.Serialize(rates), Encoding.UTF8, "application/json");
            await _http.PostAsync("api/Currency/update", content);
        }
    }

    public class CallNextResponse
    {
        public int Number { get; set; }
    }

    public class TransferRequest
    {
        public string FromAccount { get; set; } = "";
        public string ToAccount { get; set; } = "";
        public decimal Amount { get; set; }
    }
}