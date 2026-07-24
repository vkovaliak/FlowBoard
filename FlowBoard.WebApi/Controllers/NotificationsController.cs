using FlowBoard.Application.Features.Notifications.Commands.MarkAllAsRead;
using FlowBoard.Application.Features.Notifications.Commands.MarkAsRead;
using FlowBoard.Application.Features.Notifications.Queries.GetMyNotifications;
using FlowBoard.Application.Features.Notifications.Queries.GetUnreadCount;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowBoard.WebApi.Controllers;

[ApiController]
[Authorize]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyNotifications(int take = 20)
    {
        var result = await _mediator.Send(
            new GetMyNotificationsQuery(take));
        return Ok(result.Value);
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var result = await _mediator.Send(new GetUnreadCountQuery());
        return Ok(result.Value);
    }

    [HttpPut("{notificationId:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid notificationId)
    {
        var result = await _mediator.Send(
            new MarkAsReadCommand(notificationId));
        return Ok(result.Value);
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        await _mediator.Send(new MarkAllAsReadCommand());
        return NoContent();
    }
}