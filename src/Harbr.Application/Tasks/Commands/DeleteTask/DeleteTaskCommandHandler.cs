using Harbr.Application.Common.Interfaces;
using Harbr.Application.Tasks.Commands.DeleteTask;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Tasks.Comamnds.DeleteTask;

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand>
{
    private readonly IAppDbContext _db;

    public DeleteTaskCommandHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task Handle(
        DeleteTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(p => p.Id == request.TaskId && p.DeletedAt == null,
                cancellationToken) ?? throw new KeyNotFoundException("Task not found");

        task.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }
}