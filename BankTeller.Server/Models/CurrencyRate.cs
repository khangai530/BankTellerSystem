namespace BankTeller.Server.Models;

public class CurrencyRate
{
    public int Id { get; set; }
    public string CurrencyCode { get; set; } = "";
    public decimal Rate { get; set; }
}
