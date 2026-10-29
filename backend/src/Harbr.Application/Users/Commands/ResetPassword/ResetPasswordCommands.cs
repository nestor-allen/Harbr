using MediatR;

namespace Harbr.Application.Users.Commands.ResetPassword;

public record ResetPasswordCommand(
    string Email,
    string Token,
    string NewPassword,
    string ConfirmPassword
) : IRequest<ResetPasswordResult>;

public record ResetPasswordResult(
    string Message
);