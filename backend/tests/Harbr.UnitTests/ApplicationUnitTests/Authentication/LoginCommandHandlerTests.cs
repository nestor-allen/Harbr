using Harbr.Application.Common.Interfaces;
using Harbr.Application.Users.Commands.Authentication;
using Moq;
using Shouldly;

namespace Harbr.UnitTests.ApplicationUnitTests.Authentication;

public class LoginCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _identityServiceMock = new Mock<IIdentityService>();
        _handler = new LoginCommandHandler(_identityServiceMock.Object);
    }


    [Fact]
    public async Task Successful_LoginCommand_ReturnsUserInfoAndToken()
    {
        var command = new LoginCommand("ncowdrey0@usatoday.com", "zD6_pk/Ow8wCL");
        var tenantId = Guid.NewGuid();
        var userId = Guid.NewGuid().ToString();

        _identityServiceMock
            .Setup(x => x.LoginAsync(command.Email, command.Password))
            .ReturnsAsync(new LoginUserResult(
                true,
                "jwttoken",
                "ncowdrey0@usatoday.com",
                "Owner",
                userId,
                tenantId,
                "John",
                "Doe",
                "John Doe",
                null));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.ShouldNotBeNull();
        result.UserId.ShouldBe(userId);
        result.Token.ShouldBe("jwttoken");
        result.Email.ShouldBe("ncowdrey0@usatoday.com");
        result.Role.ShouldBe("Owner");
        result.TenantId.ShouldBe(tenantId);
        result.FirstName.ShouldBe("John");
        result.LastName.ShouldBe("Doe");
        result.FullName.ShouldBe("John Doe");

        _identityServiceMock.Verify(
            x => x.LoginAsync(command.Email, command.Password),
            Times.Once);
    }

    [Theory]
    [InlineData("Account is locked", "Account is locked")]
    [InlineData(null, "Invalid credentials")]
    public async Task Handle_InvalidCredentials_ThrowsUnauthorizedAccessExceptionWithExpectedMessage(
        string? serviceError,
        string expectedMessage)
    {
        var command = new LoginCommand("user@gmail.com", "WrongPassword1!");

        _identityServiceMock
            .Setup(x => x.LoginAsync(command.Email, command.Password))
            .ReturnsAsync(new LoginUserResult(
                false,
                null,
                null,
                null,
                null,
                Guid.Empty,
                null,
                null,
                null,
                serviceError));

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        var exception = await act.ShouldThrowAsync<UnauthorizedAccessException>();
        exception.Message.ShouldBe(expectedMessage);
    }
}
