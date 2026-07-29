namespace FlowBoard.Application.Abstractions;

public interface IDueDateReminderJob
{
    Task SendDueDateRemindersAsync();
}