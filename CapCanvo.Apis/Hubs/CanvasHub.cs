// CapCanvo.API/Hubs/CanvasHub.cs
using CapCanvo.Core.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CapCanvo.API.Hubs
{
    [Authorize]
    public class CanvasHub : Hub
    {
        // Called by a client when they open a board
        // Adds them to a SignalR "group" named after the boardId
        // so broadcasts are scoped to that board only
        public async Task JoinBoard(string boardId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, boardId);
        }

        // Called by a client when they leave a board
        public async Task LeaveBoard(string boardId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, boardId);
        }

        // Called by a client when they finish a stroke (mouseup)
        // Broadcasts that stroke to everyone else on the same board
        public async Task SendStroke(string boardId, StrokePayload stroke)
        {
            await Clients.OthersInGroup(boardId).SendAsync("ReceiveStroke", stroke);
        }
    }

    public class StrokePayload : IdModel
    {
        public float[] Points { get; set; } = [];
        public string Stroke { get; set; } = "#000000";
        public float StrokeWidth { get; set; } = 3;
    }
}