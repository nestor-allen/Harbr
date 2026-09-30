using Harbr.Application.Common.Interfaces;
using Harbr.Application.Tasks.Commands.UpdateTaskStatus;
using Harbr.Domain.Entities;
using Harbr.Domain.Enums;
using MockQueryable.Moq;
using Moq;
using Shouldly;
using Microsoft.EntityFrameworkCore;

namespace Harbr.UnitTests.Tasks;

public class UpdateTaskStatusCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly UpdateTaskStatusCommandHandler _handler;

    public UpdateTaskStatusCommandHandlerTests()
    {
        _dbContextMock = new Mock<IAppDbContext>();
        _handler = new UpdateTaskStatusCommandHandler(_dbContextMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_UpdatesTaskStatus()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var task = new ProjectTask
        {
            Id = taskId,
            Title = "Test Task",
            Status = StatusOnTask.ToDo,
            TenantId = Guid.NewGuid()
        };

        var command = new UpdateTaskStatusCommand(taskId, StatusOnTask.InProgress);

        var tasks = new List<ProjectTask> { task };
        var mockSet = MockDbSet(tasks);
        _dbContextMock.Setup(x => x.Tasks).Returns(mockSet.Object);
        _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Status.ShouldBe(StatusOnTask.InProgress);
    }

    [Fact]
    public async Task Handle_TaskNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var command = new UpdateTaskStatusCommand(Guid.NewGuid(), StatusOnTask.Done);

        var tasks = new List<ProjectTask>();
        var mockSet = MockDbSet(tasks);
        _dbContextMock.Setup(x => x.Tasks).Returns(mockSet.Object);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.ShouldThrowAsync<KeyNotFoundException>();
    }

    [Theory]
    [InlineData(StatusOnTask.ToDo)]
    [InlineData(StatusOnTask.InProgress)]
    [InlineData(StatusOnTask.Done)]
    public async Task Handle_AllValidStatuses_Succeeds(StatusOnTask status)
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var task = new ProjectTask
        {
            Id = taskId,
            Title = "Test Task",
            Status = StatusOnTask.ToDo,
            TenantId = Guid.NewGuid()
        };

        var command = new UpdateTaskStatusCommand(taskId, status);

        var tasks = new List<ProjectTask> { task };
        var mockSet = MockDbSet(tasks);
        _dbContextMock.Setup(x => x.Tasks).Returns(mockSet.Object);
        _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Status.ShouldBe(status);
    }

    private static Mock<DbSet<T>> MockDbSet<T>(List<T> data) where T : class
    {
        return data.BuildMockDbSet();
    }
}