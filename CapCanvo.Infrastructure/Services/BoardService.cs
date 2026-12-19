using CapCanvo.Core.DTOs;
using CapCanvo.Core.Entities;
using CapCanvo.Core.Enums;
using CapCanvo.Core.Interfaces;
using CapCanvo.Infrastructure.Repositories;
using static MongoDB.Bson.Serialization.Serializers.SerializerHelper;

namespace CapCanvo.Infrastructure.Services
{
    public class BoardService : IBoardService
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IBoardMemberRepository _boardMemberRepository;

        public BoardService(
            IBoardRepository boardRepository,
            IBoardMemberRepository boardMemberRepository)
        {
            _boardRepository = boardRepository;
            _boardMemberRepository = boardMemberRepository;
        }

        public async Task<BoardResponse> CreateBoardAsync(string ownerId, string ownerName, CreateBoardRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new ArgumentException("Board title is required.");

            var board = new Board
            {
                Title = request.Title.Trim(),
                OwnerId = ownerId,
                OwnerName = ownerName
            };

            await _boardRepository.CreateAsync(board);

            var ownerMember = new BoardMember
            {
                BoardId = board.Id,
                UserId = ownerId,
                UserName = ownerName,
                Role = BoardRole.Owner
            };

            await _boardMemberRepository.CreateAsync(ownerMember);

            return ToResponse(board);
        }

        public async Task<List<BoardResponse>> GetMyBoardsAsync(string userId)
        {
            var owned = await _boardRepository.GetByOwnerIdAsync(userId);

            var memberships = await _boardMemberRepository.GetByUserIdAsync(userId);
            var memberBoardIds = memberships.Select(m => m.BoardId).ToHashSet();

            var ownedIds = owned.Select(b => b.Id).ToHashSet();
            var missingIds = memberBoardIds.Except(ownedIds);

            var result = owned.Select(ToResponse).ToList();

            foreach (var id in missingIds)
            {
                var board = await _boardRepository.GetByIdAsync(id);
                if (board != null) result.Add(ToResponse(board));
            }

            return result.OrderByDescending(b => b.CreatedAt).ToList();
        }
        /// <summary>
        /// GetFull Board details
        /// </summary>
        /// <param name="id">Board id</param>
        /// <returns></returns>
        public async Task<BoardResponse> GetBoard(string id, string userId) {
            var board = await _boardRepository.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Board '{id}' not found.");
            var boardMembers = await _boardMemberRepository.GetByBoardIdAsync(id);
            if (boardMembers == null || boardMembers.Count() == 0)
                throw new KeyNotFoundException("Member not found");

            var isMember = boardMembers.Any(m => m.UserId == userId);

            if (!isMember)
                throw new UnauthorizedAccessException("You are not a member of this board.");

            return ToResponse(board);
        }

        public async Task<string> RegenerateShareCodeAsync(string boardId, string userId)
        {
            var board = await _boardRepository.GetByIdAsync(boardId)
                ?? throw new KeyNotFoundException($"Board '{boardId}' not found.");

            if (board.OwnerId != userId)
                throw new UnauthorizedAccessException("Only the board owner can regenerate the share code.");

            var newToken = Guid.NewGuid().ToString("N");
            await _boardRepository.UpdateShareTokenAsync(boardId, newToken);
            return newToken;
        }

        private static BoardResponse ToResponse(Board board) => new()
        {
            Id = board.Id,
            Title = board.Title,
            OwnerId = board.OwnerId,
            OwnerName = board.OwnerName,
            ShareToken = board.ShareToken,
            CreatedAt = board.CreatedAt,
            UpdatedAt = board.UpdatedAt,
            Elements = board.Elements
        };
    }
}