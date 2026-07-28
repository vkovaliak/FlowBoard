using MediatR;
using FlowBoard.Application.Abstractions;
using FlowBoard.Domain.Entities;
using FluentResults;
using FlowBoard.Domain.Constants;
using FlowBoard.Domain.Enums;
using FlowBoard.Domain.DTOs.Comments;

namespace FlowBoard.Application.Features.Comments.Commands.CreateComment;

public class CreateCommentCommandHandler : IRequestHandler<CreateCommentCommand, Result<CreateCommentResult>>
{
    private readonly IUnitOfWorkFactory _uowFactory;
    private readonly ICurrentUserService _currentUserService;

    public CreateCommentCommandHandler(IUnitOfWorkFactory uowFactory, ICurrentUserService currentUserService)
    {
        _uowFactory = uowFactory;
        _currentUserService = currentUserService;
    }

    public async Task<Result<CreateCommentResult>> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.GetId();
        using var uow = _uowFactory.Create();
        try
        {
            var card = await uow.CardRepository.GetByIdAsync(request.CardId);
            if (card == null)
            {
                return Result.Fail(ErrorMessages.CardNotFound); 
            }

            var comment = new Comment
            {
                Id = Guid.NewGuid(),
                CardId = request.CardId,
                Message = request.Message,
                CreatedBy = currentUserId
            };
            
            await uow.CommentRepository.CreateAsync(comment);

            Guid? notifyUserId = null;

            if (request.MentionedUserId.HasValue
                && request.MentionedUserId.Value != currentUserId)
            {
                var user = await uow.UserRepository.GetByIdAsync(currentUserId);

                var mentionNotification = new Notification
                {
                    Id = Guid.NewGuid(),
                    Type = NotificationType.MentionedInComment,
                    BoardId = request.BoardId,
                    CardId = request.CardId,
                    Message = $"{user?.UserName} mentioned you in \"{card.Name}\"",
                    TriggeredBy = currentUserId,
                    CreatedAt = DateTime.UtcNow
                };

                await uow.NotificationRepository.CreateWithRecipientsAsync(
                    mentionNotification,
                    new[] { request.MentionedUserId.Value });

                notifyUserId = request.MentionedUserId.Value;
            }

            uow.Commit();

            return Result.Ok(new CreateCommentResult(
                comment.Id,
                notifyUserId));
        }
        catch
        {
            uow.Rollback();
            return Result.Fail("An error occurred while creating the comment");
        }
        
    }
}