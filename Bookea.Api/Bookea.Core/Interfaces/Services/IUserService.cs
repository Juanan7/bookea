using Bookea.Core.Entities;
using Bookea.Core.Models;

namespace Bookea.Core.Interfaces.Services;

public interface IUserService
{
    Task<ApplicationUser?> GetByIdAsync(string userId);
    Task<PagedResult<ApplicationUser>> SearchAsync(string query, int page, int pageSize);
    Task UpdateProfileAsync(string userId, string? displayName, string? bio, string? avatarUrl, string? favoriteGenres);
}
