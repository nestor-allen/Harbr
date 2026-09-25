using Harbr.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, UpdateTaskStatusResult>
{
    private readonly IAppDbContext _db;

    public UpdateTaskStatusCommandHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<UpdateTaskStatusResult> Handle(
        UpdateTaskStatusCommand request,
        CancellationToken cancellationToken)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == request.TaskId && t.DeletedAt == null,
                cancellationToken) ?? throw new KeyNotFoundException("Task not found");

        task.Status = request.Status;
        task.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return new UpdateTaskStatusResult(
            task.Id,
            task.Title,
            task.Status,
            task.UpdatedAt);
    }
}