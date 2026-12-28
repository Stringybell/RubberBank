
public class expense
{
    public int Id { get; set; }
    public DateTime date { get; set; }
    private decimal _amount;
    public required decimal amount { get => _amount; set => _amount = value < 0 ? 0 : value; }
    public required string description { get; set; }
    public required string type { get; set; }

}
