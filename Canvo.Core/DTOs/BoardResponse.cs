using CapCanvo.Core.Entities;
using CapCanvo.Core.Enums;

namespace CapCanvo.Core.DTOs
{
    public class BoardResponse
    {
        public string Id { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string OwnerId { get; set; } = default!;
        public string OwnerName { get; set; } = default!;
        public string ShareToken { get; set; } = default!;
        public BoardType Type { get; set; } = BoardType.Private;
        public BoardRole? CurrentUserRole { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<BoardElement> Elements { get; set; } = new();
    }
}
