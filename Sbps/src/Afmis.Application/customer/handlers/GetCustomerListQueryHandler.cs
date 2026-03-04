using Afmis.Application.Common.Dtos;
using Afmis.Application.customer.commands;
using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using MediatR;
using System.Collections.Generic;

namespace Afmis.Application.customer.handlers
{
    public class GetCustomerListQueryHandler : IRequestHandler<GetCustomerListQuery, ResponseDto<List<Customer>>>
    {
        private readonly ICustomerRepository _repo;
        public GetCustomerListQueryHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public Task<ResponseDto<List<Customer>>> Handle(GetCustomerListQuery request, CancellationToken cancellationToken)
        {
            var list = _repo.GetActiveCustomers();
            return Task.FromResult(new ResponseDto<List<Customer>>
            {
                Success = true,
                Data = list
            });
        }
    }
}