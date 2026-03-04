using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using MediatR;
using System.Collections.Generic;

namespace Afmis.Application.customerDetails.commands
{
    public class GetCustomerDetailsByCustomerIdQuery : IRequest<ResponseDto<List<CustomerDetails>>>
    {
        public int CustomerId { get; set; }
    }
}