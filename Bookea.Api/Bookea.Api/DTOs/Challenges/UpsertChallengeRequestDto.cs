using System.ComponentModel.DataAnnotations;

namespace Bookea.Api.DTOs.Challenges;

public class UpsertChallengeRequestDto
{
    [Required, Range(2000, 2100)]
    public int Year { get; set; }

    [Required, Range(1, 10000)]
    public int GoalBooks { get; set; }
}
