using System.ComponentModel.DataAnnotations.Schema;
using FlowBoard.Domain.Enums;

namespace FlowBoard.Domain.Entities;

[Table("Notifications")]
public class Notification : BaseEntity<Guid>
{
    public NotificationType Type { get; set; }
    public Guid? BoardId { get; set; }
    public Guid? CardId { get; set; }
    public required string Message { get; set; }
    public Guid? TriggeredBy { get; set; }
    public DateTime CreatedAt { get; set; }
}