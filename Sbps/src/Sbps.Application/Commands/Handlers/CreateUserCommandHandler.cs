using MediatR;
using Sbps.Application.Interfaces;
using Sbps.Domain.Entities;

namespace Sbps.Application.Commands.Handlers
{
    public class CreateUserCommandHandler(IUserRepository repository) : IRequestHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _repository = repository;

        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User(request.FirstName, request.LastName, request.Email);
            await _repository.AddAsync(user);
            return user.Id;
        }
    }
}