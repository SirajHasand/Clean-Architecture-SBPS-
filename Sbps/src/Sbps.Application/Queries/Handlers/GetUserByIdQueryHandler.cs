using MediatR;
using Sbps.Application.Interfaces;
using Sbps.Domain.Entities;


namespace Sbps.Application.Queries.Handlers
{
    public class GetUserByIdQueryHandler(IUserRepository repository) : IRequestHandler<GetUserByIdQuery, User?>
    {
        private readonly IUserRepository _repository = repository;
        public async Task<User?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetByIdAsync(request.Id);
        }
    }
}