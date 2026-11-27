using MediatR;

namespace Harbr.Application.Users.Queries.GetUsers;

public record GetUsersQuery() : IRequest<IEnumerable<UserDto>>;

public record UserDto(string UserId, string Email, string Role, string FirstName, string LastName);