using FlowBoard.Domain.Enums;

namespace FlowBoard.Domain.DTOs.Notifications;

public class NotificationDto
{
    public Guid Id { get; set; }
    public NotificationType Type { get; set; }
    public Guid? BoardId { get; set; }
    public Guid? CardId { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }

    public Guid? TriggeredBy { get; set; }
    public string? TriggeredByName { get; set; }
    public string? TriggeredByAvatar { get; set; }
}