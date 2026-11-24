using Harbr.Application.Common.Interfaces;
using Harbr.Application.Users.Commands.AcceptInvite;
using Harbr.Domain.Entities;
using Harbr.Domain.Enums;
using Harbr.UnitTests.TestHelpers;
using Moq;
using Shouldly;

namespace Harbr.UnitTests.Users;

public class AcceptInviteCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _dbMock;
    private readonly Mock<IIdentityService> _identityMock;
    private readonly AcceptInviteCommandHandler _handler;

    private readonly Guid _tenantId = Guid.NewGuid();

    public AcceptInviteCommandHandlerTests()
    {
        _dbMock = new Mock<IAppDbContext>();
        _identityMock = new Mock<IIdentityService>();
        _handler = new AcceptInviteCommandHandler(_dbMock.Object, _identityMock.Object);

        _dbMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
    }

    private InviteToken MakeInvite(
        string token = "valid-token",
        bool isUsed = false,
        DateTime? expiresAt = null) => new()
    {
        Id = Guid.NewGuid(),
        TenantId = _tenantId,
        Email = "newhire@acme.com",
        Token = token,
        IsUsed = isUsed,
        ExpiresAt = expiresAt ?? DateTime.UtcNow.AddHours(24),
    };

    private void SetupInvites(params InviteToken[] invites)
    {
        var set = AsyncDbSetHelper.CreateAsyncMockDbSet(invites.ToList());
        _dbMock.Setup(x => x.InviteTokens).Returns(set.Object);
    }

    private void SetupCreateUser(bool succeeded, params string[] errors)
    {
        _identityMock
            .Setup(x => x.CreateUserAsync(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<UserRole>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(new CreateUserResult(succeeded, errors));
    }

    private static AcceptInviteCommand MakeCommand(string token = "valid-token") =>
        new(token, "Jane", "Doe", "Password1");

    [Fact]
    public async Task ValidToken_CreatesUserAsMemberWithNameAndEmail()
    {
        var invite = MakeInvite();
        SetupInvites(invite);
        SetupCreateUser(true);

        var result = await _handler.Handle(MakeCommand(), CancellationToken.None);

        result.Email.ShouldBe("newhire@acme.com");
        result.TenantId.ShouldBe(_tenantId);

        _identityMock.Verify(x => x.CreateUserAsync(
            _tenantId,
            "newhire@acme.com",
            "Password1",
            UserRole.Member,   
            "Jane",            
            "Doe"),        
            Times.Once);
    }

    [Fact]
    public async Task ValidToken_MarksInviteAsUsedAndSaves()
    {
        var invite = MakeInvite();
        SetupInvites(invite);
        SetupCreateUser(true);

        await _handler.Handle(MakeCommand(), CancellationToken.None);

        invite.IsUsed.ShouldBeTrue();
        _dbMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UnknownToken_ThrowsKeyNotFoundException()
    {
        SetupInvites(MakeInvite("some-other-token"));

        var act = async () => await _handler.Handle(MakeCommand("nope"), CancellationToken.None);

        await act.ShouldThrowAsync<KeyNotFoundException>();
        _identityMock.Verify(x => x.CreateUserAsync(
            It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<UserRole>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task UsedToken_ThrowsInvalidOperationException()
    {
        SetupInvites(MakeInvite(isUsed: true));

        var act = async () => await _handler.Handle(MakeCommand(), CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();
        _identityMock.Verify(x => x.CreateUserAsync(
            It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<UserRole>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ExpiredToken_ThrowsInvalidOperationException()
    {
        SetupInvites(MakeInvite(expiresAt: DateTime.UtcNow.AddMinutes(-1)));

        var act = async () => await _handler.Handle(MakeCommand(), CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();
        _identityMock.Verify(x => x.CreateUserAsync(
            It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<UserRole>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task UserCreationFails_ThrowsAndLeavesInviteUnused()
    {
        var invite = MakeInvite();
        SetupInvites(invite);
        SetupCreateUser(false, "Password too weak");

        var act = async () => await _handler.Handle(MakeCommand(), CancellationToken.None);

        var ex = await act.ShouldThrowAsync<InvalidOperationException>();
        ex.Message.ShouldContain("Password too weak");

        invite.IsUsed.ShouldBeFalse();
        _dbMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}