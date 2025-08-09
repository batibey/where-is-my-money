using WhereIsMyMoney.Domain.Enums;

public class Transaction
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public DateTime Date { get; set; }
    public TransactionType Type { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; }
}