using CapCanvo.Core.DTOs;
using CapCanvo.Core.Entities;
using CapCanvo.Core.Enums;

namespace CapCanvo.Core.Interfaces
{
    public interface IBoardService
    {
        Task<BoardResponse> CreateBoardAsync(string ownerId, string ownerName, CreateBoardRequest request);
        Task<List<BoardResponse>> GetMyBoardsAsync(string userId, BoardType? type = null);
        Task<List<BoardResponse>> GetPublicBoardsAsync(string userId);
        Task<BoardResponse> GetBoard(string id, string userId);
        Task<string> RegenerateShareCodeAsync(string boardId, string userId);
        Task<BoardResponse> UpdateBoardTypeAsync(string boardId, string userId, BoardType type);
        Task<BoardResponse> JoinBoardByTokenAsync(string shareToken, User user);
        Task<List<BoardMemberResponse>> GetBoardMembersAsync(string boardId, string userId);
        Task<BoardMemberResponse> AddMemberByEmailAsync(string boardId, string requestingUserId, AddBoardMemberRequest request);
        Task<BoardMemberResponse> UpdateMemberRoleAsync(string boardId, string targetUserId, string requestingUserId, BoardRole role);
        Task RemoveMemberAsync(string boardId, string targetUserId, string requestingUserId);
    }
}
