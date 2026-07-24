using FlowBoard.Application.Abstractions;
using FluentResults;
using MediatR;

namespace FlowBoard.Application.Features.Notifications.Commands.MarkAsRead;

public class MarkAsReadCommandHandler
    : IRequestHandler<MarkAsReadCommand, Result<bool>>
{
    private readonly INotificationRepository _repo;
    private readonly ICurrentUserService _currentUser;

    public MarkAsReadCommandHandler(
        INotificationRepository repo, ICurrentUserService currentUser)
    {
        _repo = repo;
        _currentUser = currentUser;
    }

    public async Task<Result<bool>> Handle(
        MarkAsReadCommand request, CancellationToken ct)
    {
        var userId = _currentUser.GetId();
        var ok = await _repo.MarkAsReadAsync(request.NotificationId, userId);
        return Result.Ok(ok);
    }
}