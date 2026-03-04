using Afmis.Application.Common.Dtos;
using Afmis.Application.customer.commands;
using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using MediatR;

namespace Afmis.Application.customer.handlers
{
    public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, ResponseDto<Customer>>
    {
        private readonly ICustomerRepository _repo;
        public GetCustomerByIdQueryHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public Task<ResponseDto<Customer>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _repo.GetById(request.Id);
            if (entity == null)
            {
                return Task.FromResult(new ResponseDto<Customer>
                {
                    Success = false,
                    Message = "Customer not found"
                });
            }
            return Task.FromResult(new ResponseDto<Customer>
            {
                Success = true,
                Data = entity
            });
        }
    }
}