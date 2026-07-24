using FlowBoard.Domain.DTOs.Notifications;
using FlowBoard.Domain.Entities;

namespace FlowBoard.Application.Abstractions;

public interface INotificationRepository : IBaseRepository<Notification, Guid>
{
    Task CreateWithRecipientsAsync(
        Notification notification, IEnumerable<Guid> recipientIds);
    Task<IEnumerable<NotificationDto>> GetByUserAsync(Guid userId, int take);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task<bool> MarkAsReadAsync(Guid notificationId, Guid userId);
    Task MarkAllAsReadAsync(Guid userId);
}