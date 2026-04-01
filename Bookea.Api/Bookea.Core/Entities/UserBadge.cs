namespace Bookea.Core.Entities;

public class UserBadge
{
    public string UserId { get; set; } = string.Empty;
    public int BadgeId { get; set; }
    public DateTime EarnedAt { get; set; }
}
