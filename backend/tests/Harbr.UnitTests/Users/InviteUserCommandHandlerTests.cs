using Harbr.Application.Common.Interfaces;
using Harbr.Application.Users.Commands.InviteUser;
using Harbr.Domain.Entities;
using Harbr.UnitTests.TestHelpers;
using Moq;
using Shouldly;

namespace Harbr.UnitTests.Users;

public class InviteUserCommandHandlerTests
{
    private readonly Mock<IEmailService> _emailMock = new();
    private readonly Mock<IAppDbContext> _dbMock = new();
    private readonly Mock<ITenantService> _tenantMock = new();
    private readonly Mock<IIdentityService> _identityMock = new();
    private readonly InviteUserCommandHandler _handler;

    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly List<InviteToken> _invites = new();

    public InviteUserCommandHandlerTests()
    {
        _tenantMock.Setup(x => x.GetCurrentTenantId()).Returns(_tenantId);

        var set = AsyncDbSetHelper.CreateAsyncMockDbSet(_invites);
        _dbMock.Setup(x => x.InviteTokens).Returns(set.Object);
        _dbMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _emailMock.Setup(x => x.SendInvite(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        _handler = new InviteUserCommandHandler(
            _emailMock.Object,
            _dbMock.Object,
            _tenantMock.Object,
            _identityMock.Object);
    }

    [Fact]
    public async Task NewEmail_SavesInviteForCurrentTenant()
    {
        _identityMock.Setup(x => x.EmailExistsAsync("newhire@acme.com")).ReturnsAsync(false);
        var before = DateTime.UtcNow;

        await _handler.Handle(new InviteUserCommand("newhire@acme.com"), CancellationToken.None);

        var invite = _invites.ShouldHaveSingleItem();
        invite.TenantId.ShouldBe(_tenantId);
        invite.Email.ShouldBe("newhire@acme.com");
        invite.IsUsed.ShouldBeFalse();
        invite.ExpiresAt.ShouldBeInRange(before.AddHours(48), DateTime.UtcNow.AddHours(48));
        _dbMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task NewEmail_SendsTheStoredTokenOnce()
    {
        _identityMock.Setup(x => x.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(false);

        var result = await _handler.Handle(
            new InviteUserCommand("newhire@acme.com"), CancellationToken.None);

        result.Email.ShouldBe("newhire@acme.com");
        _emailMock.Verify(x => x.SendInvite("newhire@acme.com", _invites.Single().Token), Times.Once);
    }

    [Fact]
    public async Task ExistingEmail_ThrowsAndSendsNothing()
    {
        _identityMock.Setup(x => x.EmailExistsAsync("taken@acme.com")).ReturnsAsync(true);

        var act = async () => await _handler.Handle(
            new InviteUserCommand("taken@acme.com"), CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();

        _invites.ShouldBeEmpty();
        _dbMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _emailMock.Verify(x => x.SendInvite(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Token_IsUrlSafeAndFromThirtyTwoRandomBytes()
    {
        _identityMock.Setup(x => x.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(false);

        await _handler.Handle(new InviteUserCommand("a@acme.com"), CancellationToken.None);

        var token = _invites.Single().Token;
        token.ShouldNotContain("+");
        token.ShouldNotContain("/");
        token.ShouldNotContain("=");
        token.Length.ShouldBe(43);  
    }

    [Fact]
    public async Task EachInvite_GetsADifferentToken()
    {
        _identityMock.Setup(x => x.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(false);

        await _handler.Handle(new InviteUserCommand("a@acme.com"), CancellationToken.None);
        await _handler.Handle(new InviteUserCommand("b@acme.com"), CancellationToken.None);

        _invites.Select(i => i.Token).Distinct().Count().ShouldBe(2);
    }

    [Fact]
    public async Task EmailFails_ExceptionPropagates()
    {
        _identityMock.Setup(x => x.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
        _emailMock.Setup(x => x.SendInvite(It.IsAny<string>(), It.IsAny<string>()))
            .ThrowsAsync(new InvalidOperationException("Failed to send invite email."));

        var act = async () => await _handler.Handle(
            new InviteUserCommand("a@acme.com"), CancellationToken.None);

        await act.ShouldThrowAsync<InvalidOperationException>();
    }
}