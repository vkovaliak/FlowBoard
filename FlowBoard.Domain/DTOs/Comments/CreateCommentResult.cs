namespace FlowBoard.Domain.DTOs.Comments;

public record CreateCommentResult(
    Guid CommentId,
    Guid? NotifyUserId
);