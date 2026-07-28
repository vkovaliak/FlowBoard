using FlowBoard.Domain.DTOs.Comments;
using FluentResults;
using MediatR;

namespace FlowBoard.Application.Features.Comments.Commands.CreateComment;

public record CreateCommentCommand(
    Guid BoardId,
    Guid CardId, 
    string Message,
    Guid? MentionedUserId) 
    : IRequest<Result<CreateCommentResult>>;