using CapCanvo.Core.Entities;
using CapCanvo.Core.Enums;

namespace CapCanvo.Core.Interfaces
{
    public interface IBoardMemberRepository
    {
        Task<BoardMember> CreateAsync(BoardMember member);
        Task<List<BoardMember>> GetByUserIdAsync(string userId);
        Task<List<BoardMember>> GetByBoardIdAsync(string boardId);
        Task<BoardMember?> GetByBoardAndUserAsync(string boardId, string userId);
        Task UpdateRoleAsync(string boardId, string userId, BoardRole role);
        Task DeleteAsync(string boardId, string userId);
    }
}