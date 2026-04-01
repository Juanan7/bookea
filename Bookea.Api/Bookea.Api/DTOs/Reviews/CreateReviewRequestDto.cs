using System.ComponentModel.DataAnnotations;

namespace Bookea.Api.DTOs.Reviews;

public class CreateReviewRequestDto
{
    [Required]
    public int BookId { get; set; }

    [Required, Range(1, 5)]
    public byte Rating { get; set; }

    [MaxLength(5000)]
    public string? Body { get; set; }

    public bool Spoiler { get; set; }
}
