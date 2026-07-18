using Microsoft.AspNetCore.SignalR;
using CapCanvo.Core.Entities;
using CapCanvo.Core.Interfaces;
using System.Collections.Concurrent;

namespace CapCanvo.API.Hubs;

public class CanvasHub : Hub
{
    private readonly IBoardRepository _boardRepository;
    private readonly IPresenceService _presenceService;

    // Tracks which board each connection joined, so OnDisconnectedAsync
    // knows which board's presence set to clean up
    private static readonly ConcurrentDictionary<string, string> ConnectionToBoard = new();

    public CanvasHub(IBoardRepository boardRepository, IPresenceService presenceService)
    {
        _boardRepository = boardRepository;
        _presenceService = presenceService;
    }

    public async Task JoinBoard(string boardId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, boardId);
        await _presenceService.AddUserToBoard(boardId, Context.ConnectionId);
        ConnectionToBoard[Context.ConnectionId] = boardId;

        await Clients.OthersInGroup(boardId).SendAsync("UserJoined", Context.ConnectionId);

        var activeUsers = await _presenceService.GetActiveUsersOnBoard(boardId);
        await Clients.Caller.SendAsync("ActiveUsers", activeUsers);
    }

    public async Task LeaveBoard(string boardId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, boardId);
        await _presenceService.RemoveUserFromBoard(boardId, Context.ConnectionId);
        ConnectionToBoard.TryRemove(Context.ConnectionId, out _);

        await Clients.OthersInGroup(boardId).SendAsync("UserLeft", Context.ConnectionId);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (ConnectionToBoard.TryRemove(Context.ConnectionId, out var boardId))
        {
            await _presenceService.RemoveUserFromBoard(boardId, Context.ConnectionId);
            await Clients.OthersInGroup(boardId).SendAsync("UserLeft", Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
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