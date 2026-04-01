namespace Bookea.Core.Entities;

public class UserFollow
{
    public string FollowerId { get; set; } = string.Empty;
    public string FolloweeId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
