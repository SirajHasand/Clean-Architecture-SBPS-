using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using MediatR;
using Afmis.Application.customerDetails.commands;

namespace Afmis.Application.customerDetails.handlers
{
    public class GetCustomerDetailsByIdQueryHandler : IRequestHandler<GetCustomerDetailsByIdQuery, ResponseDto<CustomerDetails>>
    {
        private readonly ICustomerDetailsRepository _repo;
        public GetCustomerDetailsByIdQueryHandler(ICustomerDetailsRepository repo)
        {
            _repo = repo;
        }

        public Task<ResponseDto<CustomerDetails>> Handle(GetCustomerDetailsByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _repo.GetById(request.Id);
            if (entity == null)
            {
                return Task.FromResult(new ResponseDto<CustomerDetails>
                {
                    Success = false,
                    Message = "Not found"
                });
            }
            return Task.FromResult(new ResponseDto<CustomerDetails>
            {
                Success = true,
                Data = entity
            });
        }
    }
}