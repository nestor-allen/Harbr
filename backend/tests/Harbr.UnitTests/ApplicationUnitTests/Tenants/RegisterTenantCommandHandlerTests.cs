using Harbr.Application.Common.Interfaces;
using Harbr.Application.Tenants.Commands.RegisterTenant;
using Harbr.Domain.Entities;
using Harbr.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Moq;
using Shouldly;


namespace Harbr.UnitTests.ApplicationUnitTests.Tenants;

public class RegisterTenantCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly RegisterTenantCommandHandler _handler;

    // constructor
    public RegisterTenantCommandHandlerTests()
    {
        _dbContextMock = new Mock<IAppDbContext>();
        _identityServiceMock = new Mock<IIdentityService>();
        _handler = new RegisterTenantCommandHandler(_dbContextMock.Object,_identityServiceMock.Object);
    }
    // create fake DbSet<T>
    private static Mock<DbSet<T>> CreateMockDbSet<T>(List<T> data) where T : class
    {
        var queryable = data.AsQueryable();
        var mockSet = new Mock<DbSet<T>>();

        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());
        mockSet.Setup(m => m.Add(It.IsAny<T>())).Callback<T>(data.Add);

        return mockSet;
    }

    // unit Test: Registering a tenant
    [Fact]
    public async Task Valid_RegisterTenantCommand_ReturnsTenantIdAndSubdomain()
    {
        var command = new RegisterTenantCommand(
            "Acme Corp",
            "acme",
            "admin@acme.com",
            "Password1",
            "John",
            "Doe");

        var tenants = new List<Tenant>();
        var mockSet = CreateMockDbSet(tenants);

        _dbContextMock.Setup(x => x.Tenants).Returns(mockSet.Object);
        _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _identityServiceMock
            .Setup(x => x.CreateUserAsync(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<UserRole>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(new CreateUserResult(true, []));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.ShouldNotBeNull();
        result.Subdomain.ShouldBe("acme");
        result.TenantId.ShouldNotBe(Guid.Empty);
    }

    [Fact]
    public async Task Valid_RegisterTenantCommand_CreatesAdminAsOwner()
    {
        var command = new RegisterTenantCommand(
            "Acme Corp",
            "acme",
            "admin@acme.com",
            "Password1",
            "John",
            "Doe");

        var mockSet = CreateMockDbSet(new List<Tenant>());

        _dbContextMock.Setup(x => x.Tenants).Returns(mockSet.Object);
        _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _identityServiceMock
            .Setup(x => x.CreateUserAsync(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<UserRole>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(new CreateUserResult(true, []));

        await _handler.Handle(command, CancellationToken.None);

        _identityServiceMock.Verify(x => x.CreateUserAsync(
            It.IsAny<Guid>(),
            "admin@acme.com",
            "Password1",
            UserRole.Owner,
            "John",
            "Doe"), Times.Once);
    }

    [Fact]
    public async Task Handle_SubdomainTaken_ThrowsInvalidOperationException()
    {
        var command = new RegisterTenantCommand(
            "Acme Corp",
            "acme",
            "admin@acme.com",
            "Password1",
            "John",
            "Doe");

        var existingTenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Existing Corp",
            Subdomain = "acme"
        };

        var tenants = new List<Tenant> { existingTenant };
        var mockSet = CreateMockDbSet(tenants);

        _dbContextMock.Setup(x => x.Tenants).Returns(mockSet.Object);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Handle_UserCreationFails_ThrowsInvalidOperationException()
    {
        var command = new RegisterTenantCommand(
            "Acme Corp",
            "acme",
            "admin@acme.com",
            "Password1",
            "John",
            "Doe");

        var tenants = new List<Tenant>();
        var mockSet = CreateMockDbSet(tenants);

        _dbContextMock.Setup(x => x.Tenants).Returns(mockSet.Object);
        _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _identityServiceMock
            .Setup(x => x.CreateUserAsync(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<UserRole>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(new CreateUserResult(false, ["Password too weak"]));

        var act = async () => await _handler.Handle(command, CancellationToken.None);


        await act.ShouldThrowAsync<InvalidOperationException>();
    }
}