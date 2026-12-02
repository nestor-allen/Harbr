using Harbr.Application.Common.Interfaces;
using Harbr.Application.Users.Commands.UpdateUserRole;
using Harbr.Domain.Enums;
using Moq;
using Shouldly;

namespace Harbr.UnitTests.Users;

public class UpdateUserRoleCommandHandlerTests
{
    private const string UserId = "578bbe34-f425-4652-bad9-d7381cb4643a";

    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly Mock<ITenantService> _tenantServiceMock;
    private readonly UpdateUserRoleCommandHandler _handler;
    private readonly Guid _tenantId = Guid.NewGuid();

    public UpdateUserRoleCommandHandlerTests()
    {
        _identityServiceMock = new Mock<IIdentityService>();
        _tenantServiceMock = new Mock<ITenantService>();
        _tenantServiceMock.Setup(x => x.GetCurrentTenantId()).Returns(_tenantId);

        _handler = new UpdateUserRoleCommandHandler(
            _identityServiceMock.Object,
            _tenantServiceMock.Object);
    }

    private UserResult MakeUser(string id, UserRole role, Guid? tenantId = null) =>
        new(id, $"{id}@acme.com", role, tenantId ?? _tenantId, "John", "Doe");

    private void SetupTarget(UserRole currentRole, Guid? tenantId = null) =>
        _identityServiceMock
            .Setup(x => x.GetUserByIdAsync(UserId))
            .ReturnsAsync(new UserResult(
                UserId,
                "admin@acme.com",
                currentRole,
                tenantId ?? _tenantId,
                "John",
                "Doe"));

    [Fact]
    public async Task Handle_ValidCommand_ReturnsUpdatedUserRole()
    {
        var command = new UpdateUserRoleCommand(UserId, UserRole.Admin);
        SetupTarget(UserRole.Member);

        _identityServiceMock
            .Setup(x => x.UpdateUserRoleAsync(UserId, UserRole.Admin))
            .ReturnsAsync(new CreateUserResult(true, []));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.ShouldNotBeNull();
        result.UserId.ShouldBe(UserId);
        result.Email.ShouldBe("admin@acme.com");
        result.Role.ShouldBe(UserRole.Admin.ToString());
    }

    [Fact]
    public async Task Handle_UserNotFound_ThrowsKeyNotFoundException()
    {
        var command = new UpdateUserRoleCommand("nonexistent-id", UserRole.Admin);

        _identityServiceMock
            .Setup(x => x.GetUserByIdAsync("nonexistent-id"))
            .ReturnsAsync((UserResult?)null);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        var exception = await act.ShouldThrowAsync<KeyNotFoundException>();
        exception.Message.ShouldBe("User not found");
    }

    [Fact]
    public async Task Handle_UpdateFails_ThrowsInvalidOperationException()
    {
        var command = new UpdateUserRoleCommand(UserId, UserRole.Admin);
        SetupTarget(UserRole.Member);

        _identityServiceMock
            .Setup(x => x.UpdateUserRoleAsync(UserId, UserRole.Admin))
            .ReturnsAsync(new CreateUserResult(false, ["Update failed"]));

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();
    }

    [Theory]
    [InlineData(UserRole.Owner)]
    [InlineData(UserRole.Admin)]
    [InlineData(UserRole.Member)]
    public async Task Handle_AllValidRoles_Succeeds(UserRole role)
    {
        var command = new UpdateUserRoleCommand(UserId, role);
        SetupTarget(UserRole.Member);

        _identityServiceMock
            .Setup(x => x.UpdateUserRoleAsync(UserId, role))
            .ReturnsAsync(new CreateUserResult(true, []));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.ShouldNotBeNull();
        result.Role.ShouldBe(role.ToString());
    }

    [Fact]
    public async Task Handle_UserInAnotherTenant_ThrowsNotFound_AndChangesNothing()
    {
        SetupTarget(UserRole.Member, tenantId: Guid.NewGuid());

        var act = async () => await _handler.Handle(
            new UpdateUserRoleCommand(UserId, UserRole.Admin), CancellationToken.None);

        var exception = await act.ShouldThrowAsync<KeyNotFoundException>();
        exception.Message.ShouldBe("User not found"); // same message as a missing user

        _identityServiceMock.Verify(
            x => x.UpdateUserRoleAsync(It.IsAny<string>(), It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_DemotingTheOnlyOwner_Throws_AndChangesNothing()
    {
        SetupTarget(UserRole.Owner);
        _identityServiceMock
            .Setup(x => x.GetUsersByTenantAsync(_tenantId))
            .ReturnsAsync(new[]
            {
                MakeUser(UserId, UserRole.Owner),
                MakeUser("m1", UserRole.Member)
            });

        var act = async () => await _handler.Handle(
            new UpdateUserRoleCommand(UserId, UserRole.Member), CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();

        _identityServiceMock.Verify(
            x => x.UpdateUserRoleAsync(It.IsAny<string>(), It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_DemotingAnOwner_WhenAnotherOwnerExists_Succeeds()
    {
        SetupTarget(UserRole.Owner);
        _identityServiceMock
            .Setup(x => x.GetUsersByTenantAsync(_tenantId))
            .ReturnsAsync(new[]
            {
                MakeUser(UserId, UserRole.Owner),
                MakeUser("o2", UserRole.Owner)
            });
        _identityServiceMock
            .Setup(x => x.UpdateUserRoleAsync(UserId, UserRole.Admin))
            .ReturnsAsync(new CreateUserResult(true, []));

        var result = await _handler.Handle(
            new UpdateUserRoleCommand(UserId, UserRole.Admin), CancellationToken.None);

        result.Role.ShouldBe("Admin");
    }

    [Fact]
    public async Task Handle_KeepingAnOwnerAsOwner_DoesNotCheckOwnerCount()
    {
        SetupTarget(UserRole.Owner);
        _identityServiceMock
            .Setup(x => x.UpdateUserRoleAsync(UserId, UserRole.Owner))
            .ReturnsAsync(new CreateUserResult(true, []));

        var result = await _handler.Handle(
            new UpdateUserRoleCommand(UserId, UserRole.Owner), CancellationToken.None);

        result.Role.ShouldBe("Owner");
        _identityServiceMock.Verify(
            x => x.GetUsersByTenantAsync(It.IsAny<Guid>()), Times.Never);
    }
}