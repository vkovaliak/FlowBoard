using FluentResults;
using MediatR;

namespace FlowBoard.Application.Features.Notifications.Commands.MarkAsRead;

public record MarkAsReadCommand(Guid NotificationId) 
    : IRequest<Result<bool>>;