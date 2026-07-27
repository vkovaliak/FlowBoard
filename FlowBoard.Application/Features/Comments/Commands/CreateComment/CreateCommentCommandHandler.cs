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

            if (card.CreatedBy != currentUserId)
            {
                var user = await uow.UserRepository.GetByIdAsync(currentUserId);

                var notification = new Notification
                {
                    Id = Guid.NewGuid(),
                    Type = NotificationType.CommentOnYourCard,
                    BoardId = request.BoardId,
                    CardId = request.CardId,
                    Message = $"{user?.UserName} commented on your card \"{card.Name}\"",
                    TriggeredBy = currentUserId,
                    CreatedAt = DateTime.UtcNow
                };

                await uow.NotificationRepository.CreateWithRecipientsAsync(
                    notification,
                    new[] { card.CreatedBy });
            }

            uow.Commit();

            return Result.Ok(new CreateCommentResult(
                comment.Id,
                card.CreatedBy != currentUserId ? card.CreatedBy : null));
        }
        catch
        {
            uow.Rollback();
            return Result.Fail("An error occurred while creating the comment");
        }
        
    }
}