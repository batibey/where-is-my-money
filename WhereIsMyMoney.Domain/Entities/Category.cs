public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsIncome { get; set; }
    public ICollection<Transaction> Transactions { get; set; }
}