using System.Runtime.CompilerServices;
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
        var command = new LoginCommand(
            "ncowdrey0@usatoday.com",
            "zD6_pk/Ow8wCL"
        );

        var tenantId = Guid.NewGuid();

        _identityServiceMock
            .Setup(x => x.LoginAsync(
                command.Email,
                command.Password
            ))
            .ReturnsAsync(new LoginUserResult(
                true,
                "jwttoken",
                "ncowdrey0@usatoday.com",
                "Owner",
                tenantId,
                null
            ));

            var result = await _handler.Handle(command,CancellationToken.None);

            result.ShouldNotBeNull();
            result.Token.ShouldBe("jwttoken");
            result.Email.ShouldBe("ncowdrey0@usatoday.com");
            result.Role.ShouldBe("Owner");
            result.TenantId.ShouldBe(tenantId);
    }

    [Fact]
    public async Task Handle_InvalidCredentials_ThrowsUnauthorizedAccessException()
    {
        var command = new LoginCommand(
            "wrongemail.gmail.com",
            "WrongPassword1!"
        );

        _identityServiceMock
            .Setup(x => x.LoginAsync(command.Email, command.Password))
            .ReturnsAsync(new LoginUserResult(
                false,
                null,
                null,
                null,
                Guid.Empty,
                "Invalid credentials"
                ));

        var result = async () => await _handler.Handle(command, CancellationToken.None);
        
        await result.ShouldThrowAsync<UnauthorizedAccessException>();
    }
}