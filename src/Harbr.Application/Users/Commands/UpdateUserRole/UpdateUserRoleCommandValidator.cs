using System.Data;
using FluentValidation;
using Harbr.Domain.Enums;


namespace Harbr.Application.Users.Commands.UpdateUserRole;

public class UpdateUserRoleValidator : AbstractValidator<UpdateUserRoleCommand>
{
    public UpdateUserRoleValidator()
    {
        RuleFor(x => x.TargetUserId)
        .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.NewRole)
        .IsInEnum().WithMessage("Role must be Owner, Admin, or Member");
    }
}