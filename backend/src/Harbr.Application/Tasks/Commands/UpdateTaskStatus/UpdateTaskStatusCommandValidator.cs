using FluentValidation;

namespace Harbr.Application.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusCommandValidator : AbstractValidator<UpdateTaskStatusCommand>
{
    public UpdateTaskStatusCommandValidator()
    {
        RuleFor(x => x.TaskId)
            .NotEmpty().WithMessage("Task ID is required");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status must be ToDo, InProgress, or Done");
    }
}