using Harbr.Application.Common.Interfaces;
using Harbr.Application.Projects.Commands.UpdateProject;
using Harbr.Domain.Entities;
using MockQueryable.Moq;
using Moq;
using Shouldly;
using Microsoft.EntityFrameworkCore;

namespace Harbr.UnitTests.Projects;

public class UpdateProjectCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly UpdateProjectCommandHandler _handler;

    public UpdateProjectCommandHandlerTests()
    {
        _dbContextMock = new Mock<IAppDbContext>();
        _handler = new UpdateProjectCommandHandler(_dbContextMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsUpdatedProject()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var project = new Project
        {
            Id = projectId,
            Name = "Old Name",
            Description = "Old Description",
            TenantId = Guid.NewGuid()
        };

        var command = new UpdateProjectCommand(projectId, "New Name", "New Description");

        var projects = new List<Project> { project };
        var mockSet = MockDbSet(projects);
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>()))
            .ReturnsAsync(project);

        _dbContextMock.Setup(x => x.Projects).Returns(mockSet.Object);
        _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe("New Name");
        result.Description.ShouldBe("New Description");
    }

    [Fact]
    public async Task Handle_ProjectNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var command = new UpdateProjectCommand(Guid.NewGuid(), "New Name", "New Description");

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