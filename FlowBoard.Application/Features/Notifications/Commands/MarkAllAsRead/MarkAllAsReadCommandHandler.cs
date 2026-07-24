using FlowBoard.Application.Abstractions;
using FluentResults;
using MediatR;

namespace FlowBoard.Application.Features.Notifications.Commands.MarkAllAsRead;

public class MarkAllAsReadCommandHandler
    : IRequestHandler<MarkAllAsReadCommand, Result>
{
    private readonly INotificationRepository _repo;
    private readonly ICurrentUserService _currentUser;

    public MarkAllAsReadCommandHandler(
        INotificationRepository repo, ICurrentUserService currentUser)
    {
        _repo = repo;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(
        MarkAllAsReadCommand request, CancellationToken ct)
    {
        var userId = _currentUser.GetId();
        await _repo.MarkAllAsReadAsync(userId);
        return Result.Ok();
    }
}