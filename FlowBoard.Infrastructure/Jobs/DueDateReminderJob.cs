using FlowBoard.Application.Abstractions;
using FlowBoard.Domain.Entities;
using FlowBoard.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace FlowBoard.Infrastructure.Jobs;

public class DueDateReminderJob : IDueDateReminderJob
{
    private readonly IUnitOfWorkFactory _uowFactory;
    private readonly INotificationPublisher _publisher;
    private readonly ILogger<DueDateReminderJob> _logger;

    public DueDateReminderJob(
        IUnitOfWorkFactory uowFactory,
        INotificationPublisher publisher,
        ILogger<DueDateReminderJob> logger)
    {
        _uowFactory = uowFactory;
        _publisher = publisher;
        _logger = logger;
    }

    public async Task SendDueDateRemindersAsync()
    {
        using var uow = _uowFactory.Create();

        var cards = (await uow.CardRepository
            .GetCardsDueTomorrowAsync()).ToList();

        _logger.LogInformation(
            "DueDateReminderJob: found {Count} cards due tomorrow",
            cards.Count);

        if (cards.Count == 0)
        {
            return;
        }

        var notifiedUserIds = new HashSet<Guid>();

        foreach (var card in cards)
        {
            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                Type = NotificationType.DueDateSoon,
                BoardId = card.BoardId,
                CardId = card.CardId,
                Message = $"Card \"{card.CardName}\" is due tomorrow",
                TriggeredBy = null,
                CreatedAt = DateTime.UtcNow
            };

            await uow.NotificationRepository
                .CreateWithRecipientsAsync(
                    notification, card.AssigneeUserIds);

            foreach (var userId in card.AssigneeUserIds)
            {
                notifiedUserIds.Add(userId);
            }
        }

        await uow.CardRepository.MarkReminderSentAsync(
            cards.Select(c => c.CardId));

        uow.Commit();

        foreach (var userId in notifiedUserIds)
        {
            try
            {
                await _publisher.NotifyUserAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "DueDateReminderJob: failed to notify user {UserId}",
                    userId);
            }
        }

        _logger.LogInformation(
            "DueDateReminderJob: sent reminders for {Cards} cards to {Users} users",
            cards.Count, notifiedUserIds.Count);
    }
}