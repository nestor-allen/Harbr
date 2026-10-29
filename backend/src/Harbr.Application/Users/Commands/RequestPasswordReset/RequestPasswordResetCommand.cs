using MediatR;

namespace Harbr.Application.Users.Commands.RequestPasswordReset;

public record RequestPasswordResetCommand(string Email) : IRequest<RequestPasswordResetResult>;

public record RequestPasswordResetResult(string Message);