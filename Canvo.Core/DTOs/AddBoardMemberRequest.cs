using CapCanvo.Core.Enums;

namespace CapCanvo.Core.DTOs;

public class AddBoardMemberRequest
{
    public string Email { get; set; } = string.Empty;
    public BoardRole Role { get; set; } = BoardRole.Editor;
}

