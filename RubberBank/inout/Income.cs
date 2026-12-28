

public class Income
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    private decimal _amount;
    public required decimal Amount { get => _amount; set => _amount = Math.Abs(value); }
    public required string Description { get; set; }
    public required IncomeType Type { get; set; }
    
}