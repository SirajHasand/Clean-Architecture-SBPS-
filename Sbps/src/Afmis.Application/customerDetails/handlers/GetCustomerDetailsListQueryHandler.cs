using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using MediatR;
using System.Collections.Generic;
using Afmis.Application.customerDetails.commands;

namespace Afmis.Application.customerDetails.handlers
{
    public class GetCustomerDetailsListQueryHandler : IRequestHandler<GetCustomerDetailsListQuery, ResponseDto<List<CustomerDetails>>>
    {
        private readonly ICustomerDetailsRepository _repo;
        public GetCustomerDetailsListQueryHandler(ICustomerDetailsRepository repo)
        {
            _repo = repo;
        }

        public Task<ResponseDto<List<CustomerDetails>>> Handle(GetCustomerDetailsListQuery request, CancellationToken cancellationToken)
        {
            var list = _repo.GetAll();
            return Task.FromResult(new ResponseDto<List<CustomerDetails>>
            {
                Success = true,
                Data = list
            });
        }
    }
}