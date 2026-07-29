using FlowBoard.Application.Abstractions;
using FlowBoard.Domain.Constants;
using FlowBoard.WebApi.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace FlowBoard.WebApi.Services;

public class SignalRNotificationPublisher : INotificationPublisher
{
    private readonly IHubContext<NotificationHub> _hub;

    public SignalRNotificationPublisher(
        IHubContext<NotificationHub> hub)
    {
        _hub = hub;
    }

    public async Task NotifyUserAsync(Guid userId)
    {
        await _hub.Clients
            .User(userId.ToString())
            .SendAsync(HubMethods.NotificationReceived);
    }
}