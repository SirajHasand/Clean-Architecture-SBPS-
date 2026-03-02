using System.Net;
using MediatR;

namespace Sbps.Application.Commands
{
    public record CreateUserCommand(string FirstName, string LastName, string Email) : IRequest<Guid>;
}
