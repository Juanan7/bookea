using System.ComponentModel.DataAnnotations;

namespace Bookea.Api.DTOs.Users;

public class UpdateProfileRequestDto
{
    [MaxLength(100)]
    public string? DisplayName { get; set; }

    [MaxLength(500)]
    public string? Bio { get; set; }

    [MaxLength(500), Url]
    public string? AvatarUrl { get; set; }

    [MaxLength(500)]
    public string? FavoriteGenres { get; set; }
}
