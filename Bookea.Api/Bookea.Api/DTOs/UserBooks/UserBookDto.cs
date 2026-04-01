namespace Bookea.Api.DTOs.UserBooks;

public class UserBookDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public byte Status { get; set; }
    public string StatusLabel => Status switch { 1 => "WantToRead", 2 => "CurrentlyReading", 3 => "Read", _ => "Unknown" };
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
