using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using MediatR;
using System.Collections.Generic;
using Afmis.Application.customerDetails.commands;

namespace Afmis.Application.customerDetails.handlers
{
    public class GetCustomerDetailsByCustomerIdQueryHandler : IRequestHandler<GetCustomerDetailsByCustomerIdQuery, ResponseDto<List<CustomerDetails>>>
    {
        private readonly ICustomerDetailsRepository _repo;
        public GetCustomerDetailsByCustomerIdQueryHandler(ICustomerDetailsRepository repo)
        {
            _repo = repo;
        }

        public Task<ResponseDto<List<CustomerDetails>>> Handle(GetCustomerDetailsByCustomerIdQuery request, CancellationToken cancellationToken)
        {
            var list = _repo.GetByCustomerId(request.CustomerId);
            return Task.FromResult(new ResponseDto<List<CustomerDetails>>
            {
                Success = true,
                Data = list
            });
        }
    }
}