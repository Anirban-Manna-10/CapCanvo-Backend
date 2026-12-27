using CapCanvo.Core.Enums;

namespace CapCanvo.Core.DTOs;

public class BoardMemberResponse
{
    public string Id { get; set; } = string.Empty;
    public string BoardId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public BoardRole Role { get; set; }
    public DateTime JoinedAt { get; set; }
}

