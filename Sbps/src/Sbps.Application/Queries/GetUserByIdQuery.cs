using System.Net;
using MediatR;
using Sbps.Domain.Entities;

namespace Sbps.Application.Queries
{
    public record GetUserByIdQuery(Guid Id) : IRequest<User?>;
}