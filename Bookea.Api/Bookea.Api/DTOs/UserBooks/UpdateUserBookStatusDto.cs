using System.ComponentModel.DataAnnotations;

namespace Bookea.Api.DTOs.UserBooks;

public class UpdateUserBookStatusDto
{
    [Required, Range(1, 3)]
    public byte Status { get; set; }

    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
}
