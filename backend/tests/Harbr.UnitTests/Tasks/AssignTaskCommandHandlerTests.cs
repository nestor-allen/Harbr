using Harbr.Application.Common.Interfaces;
using Harbr.Application.Tasks.Commands.AssignTask;
using Harbr.Domain.Entities;
using Harbr.Domain.Enums;
using Harbr.UnitTests.TestHelpers;
using Moq;
using Shouldly;

namespace Harbr.UnitTests.Tasks;

public class AssignTaskCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _db = new();
    private readonly Mock<IIdentityService> _identity = new();
    private readonly Mock<ITenantService> _tenant = new();
    private readonly AssignTaskCommandHandler _handler;
    private readonly Guid _tenantId = Guid.NewGuid();

    public AssignTaskCommandHandlerTests()
    {
        _tenant.Setup(x => x.GetCurrentTenantId()).Returns(_tenantId);
        _db.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new AssignTaskCommandHandler(_db.Object, _identity.Object, _tenant.Object);
    }

    private ProjectTask SetupTask(string? assignedTo = null, DateTime? deletedAt = null)
    {
        var task = new ProjectTask
        {
            Id = Guid.NewGuid(),
            Title = "Write tests",
            AssignedTo = assignedTo,
            DeletedAt = deletedAt
        };
        var set = AsyncDbSetHelper.CreateAsyncMockDbSet(new List<ProjectTask> { task });
        _db.Setup(x => x.Tasks).Returns(set.Object);
        return task;
    }

    private UserResult MakeUser(string id, Guid tenantId) =>
        new(id, $"{id}@acme.com", UserRole.Member, tenantId, "A", "B");

    [Fact]
    public async Task AssignsToUserInSameTenant()
    {
        var task = SetupTask();
        _identity.Setup(x => x.GetUserByIdAsync("u1")).ReturnsAsync(MakeUser("u1", _tenantId));

        var result = await _handler.Handle(
            new AssignTaskCommand(task.Id, "u1"), CancellationToken.None);

        task.AssignedTo.ShouldBe("u1");
        result.AssignedTo.ShouldBe("u1");
        result.Id.ShouldBe(task.Id);
        _db.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task NullAssignee_ClearsAssignment_WithoutLookingUpAUser()
    {
        var task = SetupTask(assignedTo: "u1");

        var result = await _handler.Handle(
            new AssignTaskCommand(task.Id, null), CancellationToken.None);

        task.AssignedTo.ShouldBeNull();
        result.AssignedTo.ShouldBeNull();
        _identity.Verify(x => x.GetUserByIdAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task UserFromAnotherTenant_Throws_AndLeavesTaskUnchanged()
    {
        var task = SetupTask(assignedTo: "original");
        _identity.Setup(x => x.GetUserByIdAsync("outsider"))
            .ReturnsAsync(MakeUser("outsider", Guid.NewGuid()));

        var act = async () => await _handler.Handle(
            new AssignTaskCommand(task.Id, "outsider"), CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();
        task.AssignedTo.ShouldBe("original");
        _db.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UnknownUser_ThrowsNotFound()
    {
        var task = SetupTask();
        _identity.Setup(x => x.GetUserByIdAsync("ghost")).ReturnsAsync((UserResult?)null);

        var act = async () => await _handler.Handle(
            new AssignTaskCommand(task.Id, "ghost"), CancellationToken.None);

        await act.ShouldThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task UnknownTask_ThrowsNotFound()
    {
        SetupTask();

        var act = async () => await _handler.Handle(
            new AssignTaskCommand(Guid.NewGuid(), null), CancellationToken.None);

        await act.ShouldThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task SoftDeletedTask_ThrowsNotFound()
    {
        var task = SetupTask(deletedAt: DateTime.UtcNow);

        var act = async () => await _handler.Handle(
            new AssignTaskCommand(task.Id, null), CancellationToken.None);

        await act.ShouldThrowAsync<KeyNotFoundException>();
    }
}