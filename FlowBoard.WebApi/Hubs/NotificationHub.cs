using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace FlowBoard.WebApi.Hubs;

[Authorize]
public class NotificationHub : Hub
{
}