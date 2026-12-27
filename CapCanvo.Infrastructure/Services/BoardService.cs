using CapCanvo.Core.DTOs;
using CapCanvo.Core.Entities;
using CapCanvo.Core.Enums;
using CapCanvo.Core.Interfaces;

namespace CapCanvo.Infrastructure.Services
{
    public class BoardService : IBoardService
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IBoardMemberRepository _boardMemberRepository;
        private readonly IUserService _userService;

        public BoardService(
            IBoardRepository boardRepository,
            IBoardMemberRepository boardMemberRepository,
            IUserService userService)
        {
            _boardRepository = boardRepository;
            _boardMemberRepository = boardMemberRepository;
            _userService = userService;
        }

        public async Task<BoardResponse> CreateBoardAsync(string ownerId, string ownerName, CreateBoardRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new ArgumentException("Board title is required.");

            var board = new Board
            {
                Title = request.Title.Trim(),
                OwnerId = ownerId,
                OwnerName = ownerName,
                Type = request.Type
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

            return ToResponse(board, BoardRole.Owner);
        }

        public async Task<List<BoardResponse>> GetMyBoardsAsync(string userId, BoardType? type = null)
        {
            var owned = await _boardRepository.GetByOwnerIdAsync(userId);
            var memberships = await _boardMemberRepository.GetByUserIdAsync(userId);

            var roleByBoardId = memberships.ToDictionary(m => m.BoardId, m => m.Role);
            var ownedIds = owned.Select(b => b.Id).ToHashSet();
            var missingIds = memberships.Select(m => m.BoardId).Where(id => !ownedIds.Contains(id));

            var result = owned.Select(b => ToResponse(b, BoardRole.Owner)).ToList();

            foreach (var id in missingIds)
            {
                var board = await _boardRepository.GetByIdAsync(id);
                if (board != null)
                {
                    var role = roleByBoardId.GetValueOrDefault(id, BoardRole.Viewer);
                    result.Add(ToResponse(board, role));
                }
            }

            if (type.HasValue)
            {
                result = result.Where(b => b.Type == type.Value).ToList();
            }

            return result.OrderByDescending(b => b.CreatedAt).ToList();
        }

        public async Task<List<BoardResponse>> GetPublicBoardsAsync(string userId)
        {
            var publicBoards = await _boardRepository.GetPublicBoardsAsync();
            var memberships = await _boardMemberRepository.GetByUserIdAsync(userId);
            var roleByBoardId = memberships.ToDictionary(m => m.BoardId, m => m.Role);

            return publicBoards.Select(b =>
            {
                var role = b.OwnerId == userId
                    ? BoardRole.Owner
                    : roleByBoardId.TryGetValue(b.Id, out var memberRole) ? memberRole : BoardRole.Viewer;
                return ToResponse(b, role);
            }).ToList();
        }

        public async Task<BoardResponse> GetBoard(string id, string userId)
        {
            var board = await _boardRepository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Board '{id}' not found.");

            var member = await _boardMemberRepository.GetByBoardAndUserAsync(id, userId);

            if (board.OwnerId == userId)
                return ToResponse(board, BoardRole.Owner);

            if (member != null)
                return ToResponse(board, member.Role);

            if (board.Type == BoardType.Public)
                return ToResponse(board, BoardRole.Viewer);

            throw new UnauthorizedAccessException("You are not a member of this board.");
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

        public async Task<BoardResponse> UpdateBoardTypeAsync(string boardId, string userId, BoardType type)
        {
            var board = await _boardRepository.GetByIdAsync(boardId)
                ?? throw new KeyNotFoundException($"Board '{boardId}' not found.");

            if (board.OwnerId != userId)
                throw new UnauthorizedAccessException("Only the board owner can change the board type.");

            await _boardRepository.UpdateTypeAsync(boardId, type);
            board.Type = type;
            board.UpdatedAt = DateTime.UtcNow;

            return ToResponse(board, BoardRole.Owner);
        }

        public async Task<BoardResponse> JoinBoardByTokenAsync(string shareToken, User user)
        {
            if (string.IsNullOrWhiteSpace(shareToken))
                throw new ArgumentException("Share token is required.");

            var board = await _boardRepository.GetByShareTokenAsync(shareToken.Trim())
                ?? throw new KeyNotFoundException("Invalid or expired share link.");

            if (board.OwnerId == user.Id)
                return ToResponse(board, BoardRole.Owner);

            var existing = await _boardMemberRepository.GetByBoardAndUserAsync(board.Id, user.Id);
            if (existing != null)
                return ToResponse(board, existing.Role);

            var member = new BoardMember
            {
                BoardId = board.Id,
                UserId = user.Id,
                UserName = user.DisplayName,
                Role = BoardRole.Editor
            };

            await _boardMemberRepository.CreateAsync(member);
            return ToResponse(board, member.Role);
        }

        public async Task<List<BoardMemberResponse>> GetBoardMembersAsync(string boardId, string userId)
        {
            var board = await _boardRepository.GetByIdAsync(boardId)
                ?? throw new KeyNotFoundException($"Board '{boardId}' not found.");

            var members = await _boardMemberRepository.GetByBoardIdAsync(boardId);
            var isMember = board.OwnerId == userId || members.Any(m => m.UserId == userId);

            if (!isMember && board.Type != BoardType.Public)
                throw new UnauthorizedAccessException("You are not a member of this board.");

            var users = await _userService.GetByIdsAsync(members.Select(m => m.UserId));
            var usersById = users.ToDictionary(u => u.Id);

            return members
                .OrderBy(m => m.Role)
                .ThenBy(m => m.JoinedAt)
                .Select(m => ToMemberResponse(m, usersById.GetValueOrDefault(m.UserId)))
                .ToList();
        }

        public async Task<BoardMemberResponse> AddMemberByEmailAsync(string boardId, string requestingUserId, AddBoardMemberRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Email is required.");

            if (request.Role == BoardRole.Owner)
                throw new ArgumentException("Cannot assign Owner role. Use Editor or Viewer.");

            var board = await _boardRepository.GetByIdAsync(boardId)
                ?? throw new KeyNotFoundException($"Board '{boardId}' not found.");

            if (board.OwnerId != requestingUserId)
                throw new UnauthorizedAccessException("Only the board owner can add members.");

            var targetUser = await _userService.GetByEmailAsync(request.Email)
                ?? throw new KeyNotFoundException($"No registered user found with email '{request.Email.Trim()}'.");

            if (targetUser.Id == board.OwnerId)
                throw new InvalidOperationException("The board owner is already a member of this board.");

            var existing = await _boardMemberRepository.GetByBoardAndUserAsync(boardId, targetUser.Id);
            if (existing != null)
                throw new InvalidOperationException("User is already a member of this board.");

            var member = new BoardMember
            {
                BoardId = boardId,
                UserId = targetUser.Id,
                UserName = targetUser.DisplayName,
                Role = request.Role
            };

            await _boardMemberRepository.CreateAsync(member);
            return ToMemberResponse(member, targetUser);
        }

        public async Task<BoardMemberResponse> UpdateMemberRoleAsync(string boardId, string targetUserId, string requestingUserId, BoardRole role)
        {
            if (role == BoardRole.Owner)
                throw new ArgumentException("Cannot assign Owner role.");

            var board = await _boardRepository.GetByIdAsync(boardId)
                ?? throw new KeyNotFoundException($"Board '{boardId}' not found.");

            if (board.OwnerId != requestingUserId)
                throw new UnauthorizedAccessException("Only the board owner can manage member roles.");

            if (targetUserId == board.OwnerId)
                throw new ArgumentException("Cannot change the board owner's role.");

            var existing = await _boardMemberRepository.GetByBoardAndUserAsync(boardId, targetUserId)
                ?? throw new KeyNotFoundException("Member not found on this board.");

            await _boardMemberRepository.UpdateRoleAsync(boardId, targetUserId, role);
            existing.Role = role;

            var user = await _userService.GetAsync(targetUserId);
            return ToMemberResponse(existing, user);
        }

        public async Task RemoveMemberAsync(string boardId, string targetUserId, string requestingUserId)
        {
            var board = await _boardRepository.GetByIdAsync(boardId)
                ?? throw new KeyNotFoundException($"Board '{boardId}' not found.");

            if (targetUserId == board.OwnerId)
                throw new ArgumentException("The board owner cannot be removed from the board.");

            if (board.OwnerId != requestingUserId && targetUserId != requestingUserId)
                throw new UnauthorizedAccessException("Only the board owner can remove other members.");

            var existing = await _boardMemberRepository.GetByBoardAndUserAsync(boardId, targetUserId)
                ?? throw new KeyNotFoundException("Member not found on this board.");

            await _boardMemberRepository.DeleteAsync(boardId, existing.UserId);
        }

        private static BoardResponse ToResponse(Board board, BoardRole? currentUserRole = null) => new()
        {
            Id = board.Id,
            Title = board.Title,
            OwnerId = board.OwnerId,
            OwnerName = board.OwnerName,
            ShareToken = board.ShareToken,
            Type = board.Type,
            CurrentUserRole = currentUserRole,
            CreatedAt = board.CreatedAt,
            UpdatedAt = board.UpdatedAt,
            Elements = board.Elements
        };

        private static BoardMemberResponse ToMemberResponse(BoardMember member, User? user) => new()
        {
            Id = member.Id,
            BoardId = member.BoardId,
            UserId = member.UserId,
            UserName = user?.DisplayName ?? member.UserName,
            Email = user?.Email ?? string.Empty,
            AvatarUrl = user?.AvatarUrl ?? string.Empty,
            Role = member.Role,
            JoinedAt = member.JoinedAt
        };
    }
}