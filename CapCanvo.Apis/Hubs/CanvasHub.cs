using Microsoft.AspNetCore.SignalR;
using CapCanvo.Core.DTOs;
using CapCanvo.Core.Entities;
using CapCanvo.Core.Interfaces;
using System.Collections.Concurrent;

namespace CapCanvo.API.Hubs;

public class CanvasHub : Hub
{
    private readonly IBoardRepository _boardRepository;
    private readonly IPresenceService _presenceService;
    private readonly IUserService _userService;

    // Tracks which board each connection joined, so OnDisconnectedAsync
    // knows which board's presence entry to clean up
    private static readonly ConcurrentDictionary<string, string> ConnectionToBoard = new();

    public CanvasHub(
        IBoardRepository boardRepository,
        IPresenceService presenceService,
        IUserService userService)
    {
        _boardRepository = boardRepository;
        _presenceService = presenceService;
        _userService = userService;
    }

    public async Task JoinBoard(string boardId)
    {
        var activeUser = await ResolveActiveUserAsync();

        await Groups.AddToGroupAsync(Context.ConnectionId, boardId);
        await _presenceService.AddUserToBoard(boardId, activeUser);
        ConnectionToBoard[Context.ConnectionId] = boardId;

        await Clients.OthersInGroup(boardId).SendAsync("UserJoined", activeUser);

        var activeUsers = await _presenceService.GetActiveUsersOnBoard(boardId);
        await Clients.Group(boardId).SendAsync("ActiveUsers", activeUsers);
    }

    public async Task LeaveBoard(string boardId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, boardId);
        await _presenceService.RemoveUserFromBoard(boardId, Context.ConnectionId);
        ConnectionToBoard.TryRemove(Context.ConnectionId, out _);

        await Clients.OthersInGroup(boardId).SendAsync("UserLeft", Context.ConnectionId);

        var activeUsers = await _presenceService.GetActiveUsersOnBoard(boardId);
        await Clients.Group(boardId).SendAsync("ActiveUsers", activeUsers);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (ConnectionToBoard.TryRemove(Context.ConnectionId, out var boardId))
        {
            await _presenceService.RemoveUserFromBoard(boardId, Context.ConnectionId);
            await Clients.OthersInGroup(boardId).SendAsync("UserLeft", Context.ConnectionId);

            var activeUsers = await _presenceService.GetActiveUsersOnBoard(boardId);
            await Clients.Group(boardId).SendAsync("ActiveUsers", activeUsers);
        }

        await base.OnDisconnectedAsync(exception);
    }

    private async Task<ActiveUserDto> ResolveActiveUserAsync()
    {
        var clerkId = Context.User?.FindFirst("sub")?.Value;
        var dbUser = !string.IsNullOrEmpty(clerkId)
            ? await _userService.GetByClerkIdAsync(clerkId)
            : null;

        var userId = dbUser?.Id ?? clerkId ?? Context.ConnectionId;
        var userName = dbUser?.DisplayName;

        if (string.IsNullOrWhiteSpace(userName))
        {
            userName = Context.User?.FindFirst("name")?.Value
                ?? Context.User?.FindFirst("given_name")?.Value
                ?? Context.User?.FindFirst("email")?.Value
                ?? "Anonymous";
        }

        var avatarUrl = string.IsNullOrWhiteSpace(dbUser?.AvatarUrl)
            ? Context.User?.FindFirst("picture")?.Value
            : dbUser.AvatarUrl;

        return new ActiveUserDto(Context.ConnectionId, userId, userName, avatarUrl);
    }

    // --- Element sync (unchanged from before) ---

    public async Task AddElement(string boardId, BoardElement element)
    {
        await _boardRepository.AddElementAsync(boardId, element);
        await Clients.OthersInGroup(boardId).SendAsync("ElementAdded", element);
    }

    public async Task UpdateElement(string boardId, BoardElement element)
    {
        await _boardRepository.UpdateElementAsync(boardId, element.Id, element);
        await Clients.OthersInGroup(boardId).SendAsync("ElementUpdated", element);
    }

    public async Task DeleteElement(string boardId, string elementId)
    {
        await _boardRepository.DeleteElementAsync(boardId, elementId);
        await Clients.OthersInGroup(boardId).SendAsync("ElementDeleted", elementId);
    }

    public async Task MoveCursor(string boardId, double x, double y)
    {
        await Clients.OthersInGroup(boardId).SendAsync("CursorMoved", Context.ConnectionId, x, y);
    }
}