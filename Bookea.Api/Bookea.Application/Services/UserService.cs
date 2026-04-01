using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Services;
using Bookea.Core.Models;
using Microsoft.AspNetCore.Identity;

namespace Bookea.Application.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<ApplicationUser?> GetByIdAsync(string userId) =>
        await _userManager.FindByIdAsync(userId);

    public async Task<PagedResult<ApplicationUser>> SearchAsync(string query, int page, int pageSize)
    {
        var allMatches = _userManager.Users
            .Where(u => (u.DisplayName != null && u.DisplayName.Contains(query)) ||
                        (u.UserName != null && u.UserName.Contains(query)))
            .ToList();

        var total = allMatches.Count;
        var items = allMatches.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PagedResult<ApplicationUser>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task UpdateProfileAsync(string userId, string? displayName, string? bio,
        string? avatarUrl, string? favoriteGenres)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("User not found.");

        if (displayName != null) user.DisplayName = displayName;
        if (bio != null) user.Bio = bio;
        if (avatarUrl != null) user.AvatarUrl = avatarUrl;
        if (favoriteGenres != null) user.FavoriteGenres = favoriteGenres;
        user.UpdatedAt = DateTime.UtcNow;

        await _userManager.UpdateAsync(user);
    }
}
