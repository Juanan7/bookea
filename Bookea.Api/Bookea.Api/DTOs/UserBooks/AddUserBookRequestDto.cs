using System.ComponentModel.DataAnnotations;

namespace Bookea.Api.DTOs.UserBooks;

public class AddUserBookRequestDto
{
    [Required]
    public int BookId { get; set; }

    [Required, Range(1, 3)]
    public byte Status { get; set; }
}
