using FluentResults;
using MediatR;

namespace FlowBoard.Application.Features.Notifications.Commands.MarkAllAsRead;

public record MarkAllAsReadCommand 
    : IRequest<Result>;
