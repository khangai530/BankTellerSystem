namespace BankTeller.Server.Models;

public class QueueNumber
{
    public int Id { get; set; }
    public int Number { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsCalled { get; set; }
}
