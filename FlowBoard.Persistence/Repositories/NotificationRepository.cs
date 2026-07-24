using System.Data;
using Dapper;
using FlowBoard.Application.Abstractions;
using FlowBoard.Domain.DTOs.Notifications;
using FlowBoard.Domain.Entities;

namespace FlowBoard.Persistence.Repositories;

public class NotificationRepository : BaseRepository<Notification, Guid>, INotificationRepository
{
    public NotificationRepository(ISqlConnectionFactory connectionFactory)
        : base(connectionFactory) { }

    internal NotificationRepository(IDbConnection connection, IDbTransaction transaction)
        : base(connection, transaction) { }
    
    public async Task CreateWithRecipientsAsync(
        Notification notification, IEnumerable<Guid> recipientIds)
    {
        const string sqlNotification = """
            INSERT INTO Notifications 
                (Id, Type, BoardId, CardId, Message, TriggeredBy, CreatedAt)
            VALUES 
                (@Id, @Type, @BoardId, @CardId, @Message, @TriggeredBy, @CreatedAt);
            """;

        await _connection.ExecuteAsync(
            sqlNotification,
            new
            {
                notification.Id,
                Type = (int)notification.Type,
                notification.BoardId,
                notification.CardId,
                notification.Message,
                notification.TriggeredBy,
                notification.CreatedAt
            },
            _transaction);

        const string sqlRecipient = """
            INSERT INTO NotificationRecipients (NotificationId, UserId, IsRead)
            VALUES (@NotificationId, @UserId, 0);
            """;

        var ids = recipientIds.Distinct().ToList();
        foreach (var userId in ids)
        {
            await _connection.ExecuteAsync(
                sqlRecipient,
                new { NotificationId = notification.Id, UserId = userId },
                _transaction);
        }
    }

    public async Task<IEnumerable<NotificationDto>> GetByUserAsync(
        Guid userId, int take)
    {
        const string sql = """
            SELECT TOP (@Take)
                n.Id,
                n.Type,
                n.BoardId,
                n.CardId,
                n.Message,
                nr.IsRead,
                n.CreatedAt,
                n.TriggeredBy,
                u.UserName AS TriggeredByName,
                u.AvatarUrl AS TriggeredByAvatar
            FROM NotificationRecipients nr
            JOIN Notifications n ON n.Id = nr.NotificationId
            LEFT JOIN Users u ON u.Id = n.TriggeredBy
            WHERE nr.UserId = @UserId
            ORDER BY n.CreatedAt DESC;
            """;

        return await _connection.QueryAsync<NotificationDto>(
            sql,
            new { UserId = userId, Take = take },
            _transaction);
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM NotificationRecipients
            WHERE UserId = @UserId AND IsRead = 0;
            """;

        return await _connection.QueryFirstOrDefaultAsync<int>(
            sql, new { UserId = userId }, _transaction);
    }

    public async Task<bool> MarkAsReadAsync(
        Guid notificationId, Guid userId)
    {
        const string sql = """
            UPDATE NotificationRecipients
            SET IsRead = 1
            WHERE NotificationId = @NotificationId AND UserId = @UserId;
            """;

        var affected = await _connection.ExecuteAsync(
            sql,
            new 
            { 
                NotificationId = notificationId, 
                UserId = userId 
            },
            _transaction);

        return affected > 0;
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        const string sql = """
            UPDATE NotificationRecipients
            SET IsRead = 1
            WHERE UserId = @UserId AND IsRead = 0;
            """;

        await _connection.ExecuteAsync(
            sql, new { UserId = userId }, _transaction);
    }
}