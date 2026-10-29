using Harbr.Application.Common.Interfaces;
using Harbr.Application.Tasks.Commands.CreateTask;
using Harbr.Domain.Entities;
using Harbr.Domain.Enums;
using MockQueryable.Moq;
using Moq;
using Shouldly;
using Microsoft.EntityFrameworkCore;

namespace Harbr.UnitTests.Tasks;

public class CreateTaskCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly Mock<ITenantService> _tenantServiceMock;
    private readonly CreateTaskCommandHandler _handler;

    public CreateTaskCommandHandlerTests()
    {
        _dbContextMock = new Mock<IAppDbContext>();
        _tenantServiceMock = new Mock<ITenantService>();
        _handler = new CreateTaskCommandHandler(
            _dbContextMock.Object,
            _tenantServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsCreatedTask()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new CreateTaskCommand(
            projectId, "Test Task", "Test Description",
            TaskPriority.Medium, null, null);

        _tenantServiceMock.Setup(x => x.GetCurrentTenantId()).Returns(tenantId);

        var project = new Project { Id = projectId, TenantId = tenantId };
        var projects = new List<Project> { project };
        var projectsMockSet = MockDbSet(projects);
        _dbContextMock.Setup(x => x.Projects).Returns(projectsMockSet.Object);

        var tasks = new List<ProjectTask>();
        var tasksMockSet = MockDbSet(tasks);
        _dbContextMock.Setup(x => x.Tasks).Returns(tasksMockSet.Object);
        _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Title.ShouldBe("Test Task");
        result.Status.ShouldBe(StatusOnTask.ToDo);
        result.Priority.ShouldBe(TaskPriority.Medium);
    }

    [Fact]
    public async Task Handle_ProjectNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var command = new CreateTaskCommand(
            Guid.NewGuid(), "Test Task", "Description",
            TaskPriority.Medium, null, null);

        var projects = new List<Project>();
        var projectsMockSet = MockDbSet(projects);
        _dbContextMock.Setup(x => x.Projects).Returns(projectsMockSet.Object);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.ShouldThrowAsync<KeyNotFoundException>();
    }

    private static Mock<DbSet<T>> MockDbSet<T>(List<T> data) where T : class
    {
        return data.BuildMockDbSet();
    }
}