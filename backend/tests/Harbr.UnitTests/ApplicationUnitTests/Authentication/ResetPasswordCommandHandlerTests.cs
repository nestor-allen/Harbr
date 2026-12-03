using Harbr.Application.Common.Interfaces;
using Harbr.Application.Users.Commands.ResetPassword;
using Harbr.Domain.Entities;
using Harbr.UnitTests.TestHelpers;
using Moq;
using Shouldly;

namespace Harbr.UnitTests.ApplicationUnitTests.Authentication;

public class ResetPasswordCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _db = new();
    private readonly Mock<IIdentityService> _identity = new();
    private readonly ResetPasswordCommandHandler _handler;
    private readonly List<ResetPasswordToken> _tokens = new();

    public ResetPasswordCommandHandlerTests()
    {
        var set = AsyncDbSetHelper.CreateAsyncMockDbSet(_tokens);
        set.Setup(x => x.Remove(It.IsAny<ResetPasswordToken>()))
            .Callback<ResetPasswordToken>(t => _tokens.Remove(t));
        _db.Setup(x => x.ResetPasswordTokens).Returns(set.Object);
        _db.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _handler = new ResetPasswordCommandHandler(_db.Object, _identity.Object);
    }

    private ResetPasswordToken AddToken(DateTime? expiresAt = null)
    {
        var token = new ResetPasswordToken
        {
            Id = Guid.NewGuid(),
            Email = "user@acme.com",
            Token = "good-token",
            ExpiresAt = expiresAt ?? DateTime.UtcNow.AddMinutes(30)
        };
        _tokens.Add(token);
        return token;
    }

    private static ResetPasswordCommand Command(
        string token = "good-token", string pw = "Password1", string confirm = "Password1") =>
        new(token, pw, confirm);

    [Fact]
    public async Task ValidToken_ResetsPasswordForTheTokensEmail_AndConsumesToken()
    {
        AddToken();
        _identity.Setup(x => x.ResetPasswordAsync("user@acme.com", "Password1"))
            .ReturnsAsync(new CreateUserResult(true, []));

        await _handler.Handle(Command(), CancellationToken.None);

        _identity.Verify(x => x.ResetPasswordAsync("user@acme.com", "Password1"), Times.Once);
        _tokens.ShouldBeEmpty();
    }

    [Fact]
    public async Task UsedToken_CannotBeReused()
    {
        AddToken();
        _identity.Setup(x => x.ResetPasswordAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(new CreateUserResult(true, []));
        await _handler.Handle(Command(), CancellationToken.None);

        var act = async () => await _handler.Handle(Command(), CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task UnknownToken_Throws_AndResetsNothing()
    {
        AddToken();

        var act = async () => await _handler.Handle(Command(token: "wrong"), CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();
        _identity.Verify(x => x.ResetPasswordAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ExpiredToken_Throws_AndIsDeleted()
    {
        AddToken(expiresAt: DateTime.UtcNow.AddMinutes(-1));

        var act = async () => await _handler.Handle(Command(), CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();
        _tokens.ShouldBeEmpty();
        _identity.Verify(x => x.ResetPasswordAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task MismatchedPasswords_Throws_AndKeepsToken()
    {
        AddToken();

        var act = async () => await _handler.Handle(
            Command(confirm: "Different1"), CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();
        _tokens.Count.ShouldBe(1);
    }

    [Fact]
    public async Task IdentityRejectsPassword_Throws_AndKeepsTokenSoUserCanRetry()
    {
        AddToken();
        _identity.Setup(x => x.ResetPasswordAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(new CreateUserResult(false, ["Password too weak"]));

        var act = async () => await _handler.Handle(Command(), CancellationToken.None);

        var ex = await act.ShouldThrowAsync<InvalidOperationException>();
        ex.Message.ShouldContain("Password too weak");
        _tokens.Count.ShouldBe(1);
    }
}