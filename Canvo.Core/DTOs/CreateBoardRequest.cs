using CapCanvo.Core.Enums;

namespace CapCanvo.Core.DTOs;

public class CreateBoardRequest
{
    public string Title { get; set; } = string.Empty;
    public BoardType Type { get; set; } = BoardType.Private;
}

