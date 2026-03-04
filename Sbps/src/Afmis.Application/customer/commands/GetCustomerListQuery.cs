using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using MediatR;
using System.Collections.Generic;

namespace Afmis.Application.customer.commands
{
    public class GetCustomerListQuery : IRequest<ResponseDto<List<Customer>>>
    {
    }
}