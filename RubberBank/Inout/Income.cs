namespace RubberBank.inout;

public class Income
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    private decimal _amount;
    public required decimal Amount { get => _amount; set => _amount = Math.Abs(value); } // Makes the Amount value always positive
    public required string Description { get; set; }
    // Uses a fixed list of Income Types
    public required IncomeType Type { get; set; }
    
}