using FluentResults;
using FlowBoard.Application.Abstractions;
using MediatR;
using FlowBoard.Domain.Entities;
using FlowBoard.Domain.Enums;

namespace FlowBoard.Application.Features.Attachments.Commands.DeleteCardAttachment;

public class DeleteCardAttachmentCommandHandler 
    : IRequestHandler<DeleteCardAttachmentCommand, Result<bool>>
{
    private readonly IFileStorageService _fileStorageService;
    private readonly IUnitOfWorkFactory _uowFactory;
    private readonly ICurrentUserService _currentUserService;

    public DeleteCardAttachmentCommandHandler(
        IFileStorageService fileStorageService,
        IUnitOfWorkFactory uowFactory,
        ICurrentUserService currentUserService)
    {
        _fileStorageService = fileStorageService;
        _uowFactory = uowFactory;
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> Handle(
        DeleteCardAttachmentCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.GetId();
        using var uow = _uowFactory.Create();
        try
        {
            var attachment = await uow.CardAttachmentRepository.GetByIdAsync(request.AttachmentId);
            if (attachment is null)
            {
                return Result.Fail("Attachment not found.");
            }

            await _fileStorageService.DeleteAsync(attachment.BlobUrl);

            await uow.CardAttachmentRepository.DeleteAsync(attachment);

            var user = await uow.UserRepository.GetByIdAsync(currentUserId);
            if (user is null)
            {
                return Result.Fail("User is not found");
            }

            var activity = new Activity
            {
                Id = Guid.NewGuid(),
                CardId = request.CardId, 
                BoardId = request.BoardId,
                UserId = currentUserId,
                ActionType = ActivityAction.CardAttachmentsRemoved,
                Description = $"Attachment '{attachment.FileName}' removed from card by {user.UserName}",
                CreatedAt = DateTime.UtcNow
            };

            await uow.ActivityRepository.CreateAsync(activity);

            uow.Commit();
            return Result.Ok(true);
        }
        catch
        {
            uow.Rollback();
            return Result.Fail("An error occurred while deleting");
        }
    }
}