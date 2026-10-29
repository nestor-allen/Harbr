using Harbr.Application.Common.Interfaces;
using Harbr.Application.Projects.Commands.DeleteProject;
using Harbr.Domain.Entities;
using MockQueryable.Moq;
using Moq;
using Shouldly;
using Microsoft.EntityFrameworkCore;

namespace Harbr.UnitTests.Projects;

public class DeleteProjectCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly DeleteProjectCommandHandler _handler;

    public DeleteProjectCommandHandlerTests()
    {
        _dbContextMock = new Mock<IAppDbContext>();
        _handler = new DeleteProjectCommandHandler(_dbContextMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_SoftDeletesProject()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var project = new Project
        {
            Id = projectId,
            Name = "Test Project",
            TenantId = Guid.NewGuid()
        };

        var command = new DeleteProjectCommand(projectId);

        var projects = new List<Project> { project };
        var mockSet = MockDbSet(projects);
        _dbContextMock.Setup(x => x.Projects).Returns(mockSet.Object);
        _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        project.DeletedAt.ShouldNotBeNull();
    }

    [Fact]
    public async Task Handle_ProjectNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var command = new DeleteProjectCommand(Guid.NewGuid());

        var projects = new List<Project>();
        var mockSet = MockDbSet(projects);
        _dbContextMock.Setup(x => x.Projects).Returns(mockSet.Object);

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