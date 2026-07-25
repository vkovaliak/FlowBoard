using FlowBoard.Application.Abstractions;
using FlowBoard.Domain.Authorization;
using FlowBoard.Domain.Constants;
using FlowBoard.Domain.Entities;
using FlowBoard.Domain.Enums;
using FluentResults;
using MediatR;

namespace FlowBoard.Application.Features.Boards.Commands.InviteMember;

public class InviteMemberCommandHandler : IRequestHandler<InviteMemberCommand, Result<Guid>>
{
    private readonly IUnitOfWorkFactory _uowFactory;
    private readonly ICurrentUserService _currentUserService;

    public InviteMemberCommandHandler(
        IUnitOfWorkFactory uowFactory, ICurrentUserService currentUserService)
    {
        _uowFactory = uowFactory;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(
        InviteMemberCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.GetId();
        using var uow = _uowFactory.Create();
        try
        {

            var board = await uow.BoardRepository.GetByIdAsync(
                request.BoardId);
            if (board is null)
            {
                return Result.Fail(ErrorMessages.BoardNotFound);
            }

            var owner = await uow.UserRepository.GetByIdAsync(
                board.CreatedBy);
            if (owner is null)
            {
                return Result.Fail("User is not found");
            }

            var currentUserRole = await uow.BoardRepository.GetUserRoleAsync(
                board.Id, currentUserId);

            if (currentUserRole is null
                || !BoardPermissions.CanInviteMembers(currentUserRole.Value))
            {
                return Result.Fail("You do not have permission to invite members.");
            }

            if (!BoardPermissions.CanAssignRole(currentUserRole.Value, request.Role))
            {
                return Result.Fail("You cannot invite a member with this role.");
            }

            var userToInvite = await uow.UserRepository.GetByEmailAsync(
                request.Email);
            if (userToInvite == null)
            {
                return Result.Fail("User with this email does not exist.");
            }

            var isAlreadyMember = await uow.BoardRepository.IsMemberAsync(board.Id, userToInvite.Id);
            if (isAlreadyMember)
            {
                return Result.Fail("This user is already a member of this board.");
            }

            var currentMembers = await uow.BoardRepository.GetMembersCountAsync(
                board.Id);

            var maxMembers = PlanPermissions.MaxMembers(owner.SubscriptionPlan);

            if (currentMembers >= maxMembers)
            {
                return Result.Fail(
                    $"Free plan allows only {maxMembers} members per board. Upgrade to Pro.");
            }

            await uow.BoardRepository.AddMemberAsync(
                board.Id, userToInvite.Id, request.Role);
            
            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                Type = NotificationType.InvitedToBoard,
                BoardId = board.Id,
                CardId = null,
                Message = $"You were invited to board \"{board.Name}\"",
                TriggeredBy = currentUserId,
                CreatedAt = DateTime.UtcNow
            };

            await uow.NotificationRepository.CreateWithRecipientsAsync(
                notification,
                new[] { userToInvite.Id });

            uow.Commit();
            return Result.Ok(userToInvite.Id);
        }
        catch
        {
            uow.Rollback();
            throw;
        }
        
    }
}