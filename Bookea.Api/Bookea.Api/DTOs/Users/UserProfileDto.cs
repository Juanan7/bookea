namespace Bookea.Api.DTOs.Users;

public class UserProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string? UserName { get; set; }
    public string? DisplayName { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string? FavoriteGenres { get; set; }
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; }
}
