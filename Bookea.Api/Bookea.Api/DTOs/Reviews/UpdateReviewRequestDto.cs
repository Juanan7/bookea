using System.ComponentModel.DataAnnotations;

namespace Bookea.Api.DTOs.Reviews;

public class UpdateReviewRequestDto
{
    [Required, Range(1, 5)]
    public byte Rating { get; set; }

    [MaxLength(5000)]
    public string? Body { get; set; }

    public bool Spoiler { get; set; }
}
