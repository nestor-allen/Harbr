using Harbr.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Projects.Commands.DeleteProject;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand>
{
    private readonly IAppDbContext _db;

    public DeleteProjectCommandHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task Handle(
        DeleteProjectCommand request,
        CancellationToken cancellationToken)
    {
        var project = await _db.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == request.Id && p.DeletedAt == null,
                cancellationToken) ?? throw new KeyNotFoundException("Project not found");

        project.DeletedAt = DateTime.UtcNow;

        foreach (var task in project.Tasks.Where(t => t.DeletedAt == null))
        {
            task.DeletedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}