using FlowBoard.Application.Abstractions;
using FlowBoard.Domain.DTOs.Notifications;
using FluentResults;
using MediatR;

namespace FlowBoard.Application.Features.Notifications.Queries.GetMyNotifications;

public class GetMyNotificationsQueryHandler
    : IRequestHandler<GetMyNotificationsQuery, Result<IEnumerable<NotificationDto>>>
{
    private readonly INotificationRepository _repo;
    private readonly ICurrentUserService _currentUser;

    public GetMyNotificationsQueryHandler(
        INotificationRepository repo, ICurrentUserService currentUser)
    {
        _repo = repo;
        _currentUser = currentUser;
    }

    public async Task<Result<IEnumerable<NotificationDto>>> Handle(
        GetMyNotificationsQuery request, CancellationToken ct)
    {
        var userId = _currentUser.GetId();
        var result = await _repo.GetByUserAsync(userId, request.Take);
        return Result.Ok(result);
    }
}