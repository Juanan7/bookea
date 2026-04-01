namespace Bookea.Core.Entities;

public class Recommendation
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int BookId { get; set; }
    public decimal Score { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}
