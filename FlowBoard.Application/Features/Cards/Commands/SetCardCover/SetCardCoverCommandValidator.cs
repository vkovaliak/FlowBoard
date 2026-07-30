using FlowBoard.Domain.Enums;
using FluentValidation;

namespace FlowBoard.Application.Features.Cards.Commands.SetCardCover;

public class SetCardCoverCommandValidator
    : AbstractValidator<SetCardCoverCommand>
{
    public SetCardCoverCommandValidator()
    {
        When(x => x.Mode != CardCoverMode.None, () =>
        {
            RuleFor(x => x.Color)
                .NotEmpty().WithMessage("Cover color is required")
                .Matches("^#[0-9A-Fa-f]{6}$")
                .WithMessage("Color must be a valid hex (e.g. #FF5630)");
        });
    }
}