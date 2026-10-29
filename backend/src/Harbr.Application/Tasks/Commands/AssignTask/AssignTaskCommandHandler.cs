using Harbr.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Tasks.Commands.AssignTask;

public class AssignTaskCommandHandler
    : IRequestHandler<AssignTaskCommand, AssignTaskResult>
{
    private readonly IAppDbContext _db;
    private readonly IIdentityService _identityService;
    private readonly ITenantService _tenantService;

    public AssignTaskCommandHandler(
        IAppDbContext db,
        IIdentityService identityService,
        ITenantService tenantService)
    {
        _db = db;
        _identityService = identityService;
        _tenantService = tenantService;
    }

    public async Task<AssignTaskResult> Handle(
        AssignTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == request.TaskId && t.DeletedAt == null,
                cancellationToken) ?? throw new KeyNotFoundException("Task not found");

        // If assigning to someone verify they belong to the same tenant
        if (request.AssignedTo is not null)
        {
            var user = await _identityService.GetUserByIdAsync(request.AssignedTo) ?? throw new KeyNotFoundException("User not found");

            if (user.TenantId != _tenantService.GetCurrentTenantId())
                throw new InvalidOperationException("User does not belong to this tenant");
        }

        task.AssignedTo = request.AssignedTo;
        task.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return new AssignTaskResult(
            task.Id,
            task.Title,
            task.AssignedTo);
    }
}