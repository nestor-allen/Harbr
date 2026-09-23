using Harbr.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Tasks.Commands.UpdateTask;

public class UpdateTaskCommandHandler
    : IRequestHandler<UpdateTaskCommand, UpdateTaskResult>
{
    private readonly IAppDbContext _db;

    public UpdateTaskCommandHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<UpdateTaskResult> Handle(
        UpdateTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == request.TaskId && t.DeletedAt == null,
                cancellationToken);

        if (task is null)
            throw new KeyNotFoundException("Task not found");

        task.Title = request.Title;
        task.Description = request.Description;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.AssignedTo = request.AssignedTo;
        task.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return new UpdateTaskResult(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.Priority,
            task.AssignedTo,
            task.DueDate,
            task.UpdatedAt);
    }
}