namespace FlowBoard.Domain.DTOs.Cards;

public class DueCardReminderDto
{
    public Guid CardId { get; set; }
    public Guid BoardId { get; set; }
    public string CardName { get; set; } = default!;
    public List<Guid> AssigneeUserIds { get; set; } = [];
}