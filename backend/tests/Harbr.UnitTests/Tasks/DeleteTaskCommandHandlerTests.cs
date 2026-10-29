using Harbr.Application.Common.Interfaces;
using Harbr.Application.Tasks.Commands.DeleteTask;
using Harbr.Domain.Entities;
using MockQueryable.Moq;
using Moq;
using Shouldly;
using Microsoft.EntityFrameworkCore;

namespace Harbr.UnitTests.Tasks;

public class DeleteTaskCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly DeleteTaskCommandHandler _handler;

    public DeleteTaskCommandHandlerTests()
    {
        _dbContextMock = new Mock<IAppDbContext>();
        _handler = new DeleteTaskCommandHandler(_dbContextMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_SoftDeletesTask()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var task = new ProjectTask
        {
            Id = taskId,
            Title = "Test Task",
            TenantId = Guid.NewGuid()
        };

        var command = new DeleteTaskCommand(taskId);

        var tasks = new List<ProjectTask> { task };
        var mockSet = MockDbSet(tasks);
        _dbContextMock.Setup(x => x.Tasks).Returns(mockSet.Object);
        _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        task.DeletedAt.ShouldNotBeNull();
    }

    [Fact]
    public async Task Handle_TaskNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var command = new DeleteTaskCommand(Guid.NewGuid());

        var tasks = new List<ProjectTask>();
        var mockSet = MockDbSet(tasks);
        _dbContextMock.Setup(x => x.Tasks).Returns(mockSet.Object);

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