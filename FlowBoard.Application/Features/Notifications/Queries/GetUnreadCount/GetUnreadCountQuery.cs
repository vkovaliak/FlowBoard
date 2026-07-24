using FluentResults;
using MediatR;

namespace FlowBoard.Application.Features.Notifications.Queries.GetUnreadCount;

public record GetUnreadCountQuery 
    : IRequest<Result<int>>;