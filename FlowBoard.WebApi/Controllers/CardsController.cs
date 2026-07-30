using FlowBoard.Application.Features.Activities.Queries.GetCardActivities;
using FlowBoard.Application.Features.Cards.Commands.AssignMember;
using FlowBoard.Application.Features.Cards.Commands.CreateCard;
using FlowBoard.Application.Features.Cards.Commands.DeleteCard;
using FlowBoard.Application.Features.Cards.Commands.DuplicateCard;
using FlowBoard.Application.Features.Cards.Commands.MoveCard;
using FlowBoard.Application.Features.Cards.Commands.RenameCard;
using FlowBoard.Application.Features.Cards.Commands.SetCardCover;
using FlowBoard.Application.Features.Cards.Commands.SetCardDueDate;
using FlowBoard.Application.Features.Cards.Commands.SetCardStartTime;
using FlowBoard.Application.Features.Cards.Commands.ToggleCardCompletion;
using FlowBoard.Application.Features.Cards.Commands.UnassignMember;
using FlowBoard.Application.Features.Cards.Commands.UpdateCard;
using FlowBoard.Application.Features.Cards.Commands.UpdateCardDescription;
using FlowBoard.Application.Features.Cards.Queries.GetMyCards;
using FlowBoard.Domain.Constants;
using FlowBoard.WebApi.Hubs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace FlowBoard.WebApi.Controllers;

[ApiController]
[Route("api/boards/{boardId:guid}")]
[Authorize]
public class CardsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IHubContext<BoardHub> _hubContext;
    private readonly IHubContext<NotificationHub> _notificationHub;

    public CardsController(
        IMediator mediator, 
        IHubContext<BoardHub> hubContext,  
        IHubContext<NotificationHub> notificationHub)
    {
        _mediator = mediator;
        _hubContext = hubContext;
        _notificationHub = notificationHub;
    }

    [HttpPost("cards")]
    public async Task<IActionResult> CreateAsync(Guid boardId, CreateCardCommand command)
    {
        var updatedCommand = command with { BoardId = boardId };
        var result = await _mediator.Send(updatedCommand);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, updatedCommand.BoardId);

        return Ok(result.Value);
    }

    [HttpPut("lists/{listId:guid}/cards/{cardId:guid}")]
    public async Task<IActionResult> UpdateAsync(
        Guid boardId, 
        Guid listId, 
        Guid cardId, 
        UpdateCardCommand command)
    {
        var updatedCommand = command with { 
            BoardId = boardId, 
            ListId = listId, 
            CardId = cardId 
        };
        
        var result = await _mediator.Send(updatedCommand);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);

        return Ok(result.Value);
    }

    [HttpDelete("lists/{listId:guid}/cards/{cardId:guid}")]
    public async Task<IActionResult> DeleteAsync(
        Guid boardId,
        Guid listId,
        Guid cardId)
    {
        var command = new DeleteCardCommand(
            BoardId: boardId,
            CardId: cardId,
            ListId: listId);
        
        var result = await _mediator.Send(command);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);

        return Ok(result.Value);
    }

    [HttpPut("cards/{cardId:guid}/move")]
    public async Task<IActionResult> MoveAsync(
        Guid boardId, 
        Guid cardId, 
        MoveCardCommand command)
    {
        var updatedCommand = new MoveCardCommand(
            BoardId: boardId,
            CardId: cardId,
            NewListId: command.NewListId,
            NewPosition: command.NewPosition
        );

        var result = await _mediator.Send(updatedCommand);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);

        return Ok(result.Value);
    }

    [HttpPost("cards/{cardId:guid}/assignees/{userId:guid}")]
    public async Task<IActionResult> AssignMemberAsync(
        Guid boardId, Guid cardId, Guid userId)
    {
        var command = new AssignMemberCommand(boardId, cardId, userId);
        var result = await _mediator.Send(command);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);
        
        await _notificationHub.Clients
            .User(command.UserId.ToString())
            .SendAsync(HubMethods.NotificationReceived);

        return Ok(result.Value);
    }

    [HttpDelete("cards/{cardId:guid}/assignees/{userId:guid}")]
    public async Task<IActionResult> UnassignMemberAsync(
        Guid boardId, Guid cardId, Guid userId)
    {
        var command = new UnassignMemberCommand(boardId, cardId, userId);
        var result = await _mediator.Send(command);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);

        return Ok(result.Value);
    }

    [HttpPut("cards/{cardId:guid}/toggle-completion")]
    public async Task<IActionResult> ToggleCompletionAsync(Guid boardId, Guid cardId)
    {
        var command = new ToggleCardCompletionCommand(boardId, cardId);
        var result = await _mediator.Send(command);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }
        
        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);

        return Ok(result.Value);
    }

    [HttpPut("cards/{cardId:guid}/name")]
    public async Task<IActionResult> RenameCardAsync(
        Guid boardId, Guid cardId, RenameCardCommand command)
    {
        var updatedCommand = command with { BoardId = boardId, CardId = cardId };
        var result = await _mediator.Send(updatedCommand);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);

        return Ok(result.Value);
    }

    [HttpPut("cards/{cardId:guid}/description")]
    public async Task<IActionResult> UpdateDescriptionAsync(
        Guid boardId, Guid cardId, UpdateCardDescriptionCommand command)
    {
        var updatedCommand = command with { BoardId = boardId, CardId = cardId };
        var result = await _mediator.Send(updatedCommand);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);

        return Ok(result.Value);
    }

    [HttpPut("cards/{cardId:guid}/due-date")]
    public async Task<IActionResult> SetDueDateAsync(
        Guid boardId, Guid cardId, SetCardDueDateCommand command)
    {
        var updatedCommand = command with { BoardId = boardId, CardId = cardId };
        var result = await _mediator.Send(updatedCommand);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);

        return Ok(result.Value);
    }

    [HttpPut("cards/{cardId:guid}/start-time")]
    public async Task<IActionResult> SetStartTimeAsync(
        Guid boardId, Guid cardId, SetCardStartTimeCommand command)
    {
        var updatedCommand = command with { BoardId = boardId, CardId = cardId };
        var result = await _mediator.Send(updatedCommand);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);

        return Ok(result.Value);
    }

    [HttpGet("/api/my-tasks")]
    public async Task<IActionResult> GetMyTasksAsync()
    {
        var result = await _mediator.Send(new GetMyCardsQuery());

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        return Ok(result.Value);
    }

    [HttpPost("cards/{cardId:guid}/duplicate")]
    public async Task<IActionResult> DuplicateAsync(Guid boardId, Guid cardId)
    {
        var command = new DuplicateCardCommand(boardId, cardId);
        var result = await _mediator.Send(command);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);

        return Ok(result.Value);
    }

    [HttpGet("cards/{cardId:guid}/activities")]
    public async Task<IActionResult> GetCardActivities(Guid boardId, Guid cardId)
    {
        var result = await _mediator.Send(
            new GetCardActivitiesQuery(boardId, cardId));

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        return Ok(result.Value);
    }

    [HttpPut("cards/{cardId:guid}/cover")]
    public async Task<IActionResult> SetCoverAsync(
        Guid boardId, Guid cardId, SetCardCoverCommand command)
    {
        var updatedCommand = command with { BoardId = boardId, CardId = cardId };
        var result = await _mediator.Send(updatedCommand);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }

        await _hubContext.Clients.Group(boardId.ToString())
            .SendAsync(HubMethods.BoardUpdated, boardId);

        return Ok(result.Value);
    }
}
