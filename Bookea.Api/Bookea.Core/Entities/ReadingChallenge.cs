namespace Bookea.Core.Entities;

public class ReadingChallenge
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public short Year { get; set; }
    public int GoalBooks { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
