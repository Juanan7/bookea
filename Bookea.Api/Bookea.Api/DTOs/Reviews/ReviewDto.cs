namespace Bookea.Api.DTOs.Reviews;

public class ReviewDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int BookId { get; set; }
    public byte Rating { get; set; }
    public string? Body { get; set; }
    public bool Spoiler { get; set; }
    public int LikesCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
