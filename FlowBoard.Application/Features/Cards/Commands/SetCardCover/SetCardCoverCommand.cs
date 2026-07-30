using FlowBoard.Domain.Enums;
using FluentResults;
using MediatR;

namespace FlowBoard.Application.Features.Cards.Commands.SetCardCover;

public record SetCardCoverCommand(
    Guid BoardId,
    Guid CardId,
    string? Color,
    CardCoverMode Mode)
    : IRequest<Result<bool>>;