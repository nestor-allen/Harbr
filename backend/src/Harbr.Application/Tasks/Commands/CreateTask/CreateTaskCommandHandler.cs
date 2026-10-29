using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Entities;
using Harbr.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Tasks.Commands.CreateTask;

public class CreateTaskCommandHandler
    : IRequestHandler<CreateTaskCommand, CreateTaskResult>
{
    private readonly IAppDbContext _db;
    private readonly ITenantService _tenantService;

    public CreateTaskCommandHandler(
        IAppDbContext db,
        ITenantService tenantService)
    {
        _db = db;
        _tenantService = tenantService;
    }

    public async Task<CreateTaskResult> Handle(
        CreateTaskCommand request,
        CancellationToken cancellationToken)
    {
        // Verify project exists and belongs to current tenant
        var projectExists = await _db.Projects
            .AnyAsync(p => p.Id == request.ProjectId && p.DeletedAt == null,
                cancellationToken);

        if (!projectExists)
            throw new KeyNotFoundException("Project not found");

        var task = new ProjectTask
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantService.GetCurrentTenantId(),
            ProjectId = request.ProjectId,
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Status = StatusOnTask.ToDo,
            DueDate = request.DueDate,
            AssignedTo = request.AssignedTo
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(cancellationToken);

        return new CreateTaskResult(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.Priority,
            task.AssignedTo,
            task.DueDate,
            task.CreatedAt);
    }
}