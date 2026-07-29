namespace FlowBoard.Application.Abstractions;

public interface INotificationPublisher
{
    Task NotifyUserAsync(Guid userId);
}