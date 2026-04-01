namespace Bookea.Api.DTOs.Challenges;

public class ReadingChallengeDto
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int GoalBooks { get; set; }
    public int BooksRead { get; set; }
    public double ProgressPercentage { get; set; }
}
