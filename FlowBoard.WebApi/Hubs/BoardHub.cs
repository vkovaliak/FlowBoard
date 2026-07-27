using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FlowBoard.Domain.Constants;

namespace FlowBoard.WebApi.Hubs;

[Authorize]
public class BoardHub : Hub
{
    private readonly BoardConnectionTracker _tracker;

    public BoardHub(BoardConnectionTracker tracker)
    {
        _tracker = tracker;
    }

    public async Task JoinBoard(Guid boardId)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId, boardId.ToString());

        var userId = GetUserId();
        if (userId is null)
        {
            return;
        }

        var alreadyOnline = _tracker.HasOtherConnections(
            Context.ConnectionId, boardId, userId.Value);

        _tracker.Add(Context.ConnectionId, boardId, userId.Value);

        if (!alreadyOnline)
        {
            await Clients.OthersInGroup(boardId.ToString())
                .SendAsync(HubMethods.UserOnline, userId.Value);
        }

        var online = _tracker.GetOnlineUsers(boardId);
        await Clients.Caller.SendAsync(HubMethods.OnlineUsers, online);
    }

    public async Task LeaveBoard(Guid boardId)
    {
        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId, boardId.ToString());

        await HandleLeaveAsync(Context.ConnectionId, boardId);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (_tracker.TryRemove(
            Context.ConnectionId, out var boardId, out var userId))
        {
            var stillOnline = _tracker.HasOtherConnections(
                Context.ConnectionId, boardId, userId);

            if (!stillOnline)
            {
                await Clients.Group(boardId.ToString())
                    .SendAsync(HubMethods.UserOffline, userId);
            }
        }

        await base.OnDisconnectedAsync(exception);
    }

    private async Task HandleLeaveAsync(string connectionId, Guid boardId)
    {
        if (_tracker.TryRemove(connectionId, out var b, out var userId))
        {
            var stillOnline = _tracker.HasOtherConnections(
                connectionId, boardId, userId);

            if (!stillOnline)
            {
                await Clients.Group(boardId.ToString())
                    .SendAsync(HubMethods.UserOffline, userId);
            }
        }
    }

    private Guid? GetUserId()
    {
        var id = Context.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
            ?? Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(id, out var guid) ? guid : null;
    }
}