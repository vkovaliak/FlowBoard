using FlowBoard.Domain.DTOs.Notifications;
using FluentResults;
using MediatR;

namespace FlowBoard.Application.Features.Notifications.Queries.GetMyNotifications;

public record GetMyNotificationsQuery(int Take = 20) 
    : IRequest<Result<IEnumerable<NotificationDto>>>;