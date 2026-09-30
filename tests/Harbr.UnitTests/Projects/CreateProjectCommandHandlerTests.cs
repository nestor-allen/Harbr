using Harbr.Application.Common.Interfaces;
using Harbr.Application.Projects.Commands.CreateProject;
using Harbr.Domain.Entities;
using MockQueryable.Moq;
using Moq;
using Shouldly;
using Microsoft.EntityFrameworkCore;

namespace Harbr.UnitTests.Projects;

public class CreateProjectCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly Mock<ITenantService> _tenantServiceMock;
    private readonly CreateProjectCommandHandler _handler;

    public CreateProjectCommandHandlerTests()
    {
        _dbContextMock = new Mock<IAppDbContext>();
        _tenantServiceMock = new Mock<ITenantService>();
        _handler = new CreateProjectCommandHandler(
            _dbContextMock.Object,
            _tenantServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsCreatedProject()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreateProjectCommand("Test Project", "Test Description");

        _tenantServiceMock.Setup(x => x.GetCurrentTenantId()).Returns(tenantId);

        var projects = new List<Project>();
        var mockSet = MockDbSet(projects);
        _dbContextMock.Setup(x => x.Projects).Returns(mockSet.Object);
        _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe("Test Project");
        result.Description.ShouldBe("Test Description");
        result.Id.ShouldNotBe(Guid.Empty);
    }

    private static Mock<DbSet<T>> MockDbSet<T>(List<T> data) where T : class
    {
        return data.BuildMockDbSet();
    }
}