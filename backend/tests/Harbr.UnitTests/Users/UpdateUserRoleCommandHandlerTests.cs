using Harbr.Application.Common.Interfaces;
using Harbr.Application.Users.Commands.UpdateUserRole;
using Harbr.Domain.Enums;
using Moq;
using Shouldly;

namespace Harbr.UnitTests.Users;

public class UpdateUserRoleCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly UpdateUserRoleCommandHandler _handler;

    public UpdateUserRoleCommandHandlerTests()
    {
        _identityServiceMock = new Mock<IIdentityService>();
        _handler = new UpdateUserRoleCommandHandler(_identityServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsUpdatedUserRole()
    {

        var userId = "578bbe34-f425-4652-bad9-d7381cb4643a";
        var command = new UpdateUserRoleCommand(userId, UserRole.Admin);

        _identityServiceMock
            .Setup(x => x.GetUserByIdAsync(userId))
            .ReturnsAsync(new UserResult(
                userId,
                "admin@acme.com",
                UserRole.Owner,
                Guid.NewGuid(),
                "John",
                "Doe"));

        _identityServiceMock
            .Setup(x => x.UpdateUserRoleAsync(userId, UserRole.Admin))
            .ReturnsAsync(new CreateUserResult(true, []));

        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.UserId.ShouldBe(userId);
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
        var userId = "578bbe34-f425-4652-bad9-d7381cb4643a";
        var command = new UpdateUserRoleCommand(userId, UserRole.Admin);

        _identityServiceMock
            .Setup(x => x.GetUserByIdAsync(userId))
            .ReturnsAsync(new UserResult(
                userId,
                "admin@acme.com",
                UserRole.Owner,
                Guid.NewGuid(),
                "John",
                "Doe"));

        _identityServiceMock
            .Setup(x => x.UpdateUserRoleAsync(userId, UserRole.Admin))
            .ReturnsAsync(new CreateUserResult(false, ["Update failed"]));


        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.ShouldThrowAsync<InvalidOperationException>();
    }

    [Theory]
    [InlineData(UserRole.Owner)]
    [InlineData(UserRole.Admin)]
    [InlineData(UserRole.Member)]
    public async Task Handle_AllValidRoles_Succeeds(UserRole role)
    {
        var userId = "578bbe34-f425-4652-bad9-d7381cb4643a";
        var command = new UpdateUserRoleCommand(userId, role);

        _identityServiceMock
            .Setup(x => x.GetUserByIdAsync(userId))
            .ReturnsAsync(new UserResult(
                userId,
                "admin@acme.com",
                UserRole.Owner,
                Guid.NewGuid(),
                "John",
                "Doe"));

        _identityServiceMock
            .Setup(x => x.UpdateUserRoleAsync(userId, role))
            .ReturnsAsync(new CreateUserResult(true, []));

        var result = await _handler.Handle(command, CancellationToken.None);


        result.ShouldNotBeNull();
        result.Role.ShouldBe(role.ToString());
    }
}
