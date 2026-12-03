using Harbr.Application.Common.Interfaces;
using Harbr.Application.Users.Queries.GetUsers;
using Harbr.Domain.Enums;
using Moq;
using Shouldly;

namespace Harbr.UnitTests.Users;

public class GetUsersQueryHandlerTests
{
    private readonly Mock<IIdentityService> _identity = new();
    private readonly Mock<ITenantService> _tenant = new();
    private readonly GetUsersQueryHandler _handler;
    private readonly Guid _tenantId = Guid.NewGuid();

    public GetUsersQueryHandlerTests()
    {
        _tenant.Setup(x => x.GetCurrentTenantId()).Returns(_tenantId);
        _handler = new GetUsersQueryHandler(_identity.Object, _tenant.Object);
    }

    [Fact]
    public async Task EachField_LandsInTheRightProperty()
    {
        _identity.Setup(x => x.GetUsersByTenantAsync(_tenantId)).ReturnsAsync(new[]
        {
            new UserResult("id-1", "john@test.com", UserRole.Admin, _tenantId, "John", "Doe")
        });

        var user = (await _handler.Handle(new GetUsersQuery(), CancellationToken.None)).Single();

        user.UserId.ShouldBe("id-1");
        user.Email.ShouldBe("john@test.com");
        user.FirstName.ShouldBe("John");
        user.LastName.ShouldBe("Doe");
        user.Role.ShouldBe("Admin");
    }

    [Fact]
    public async Task OnlyAsksForTheCurrentTenant()
    {
        _identity.Setup(x => x.GetUsersByTenantAsync(It.IsAny<Guid>()))
            .ReturnsAsync(Array.Empty<UserResult>());

        await _handler.Handle(new GetUsersQuery(), CancellationToken.None);

        _identity.Verify(x => x.GetUsersByTenantAsync(_tenantId), Times.Once);
    }

    [Fact]
    public async Task OrdersByLastNameThenFirstName()
    {
        _identity.Setup(x => x.GetUsersByTenantAsync(_tenantId)).ReturnsAsync(new[]
        {
            new UserResult("3", "c@t.com", UserRole.Member, _tenantId, "Zed", "Young"),
            new UserResult("2", "b@t.com", UserRole.Member, _tenantId, "Bea", "Adams"),
            new UserResult("1", "a@t.com", UserRole.Member, _tenantId, "Amy", "Adams"),
        });

        var result = await _handler.Handle(new GetUsersQuery(), CancellationToken.None);

        result.Select(u => u.UserId).ShouldBe(new[] { "1", "2", "3" });
    }

    [Fact]
    public async Task UsersWithoutNames_StillReturned()
    {
        _identity.Setup(x => x.GetUsersByTenantAsync(_tenantId)).ReturnsAsync(new[]
        {
            new UserResult("1", "old@t.com", UserRole.Owner, _tenantId, "", "")
        });

        var result = await _handler.Handle(new GetUsersQuery(), CancellationToken.None);

        result.Single().Email.ShouldBe("old@t.com");
    }
}