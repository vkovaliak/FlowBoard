using FlowBoard.Domain.Enums;

namespace FlowBoard.Domain.Constants;

public static class BoardConstants
{
    public static readonly string[] DefaultColumnNames = ["To Do", "In Progress", "Done"];

    public static readonly IReadOnlyDictionary<BoardTemplate, string[]> Templates =
        new Dictionary<BoardTemplate, string[]>
        {
            [BoardTemplate.Kanban] =
                ["To Do", "In Progress", "Done"],

            [BoardTemplate.Empty] =
                [],

            [BoardTemplate.Sprint] =
                ["Backlog", "To Do", "In Progress", "Review", "Done"],

            [BoardTemplate.Roadmap] =
                ["Planned", "In Progress", "Completed", "On Hold"]
        };
}