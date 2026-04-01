using Bookea.Core.Enums;

namespace Bookea.Core.Entities;

public class Badge
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? IconUrl { get; set; }
    public BadgeTier Tier { get; set; }
    public DateTime CreatedAt { get; set; }
}
