using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using MediatR;

namespace Afmis.Application.customerDetails.commands
{
    public class GetCustomerDetailsByIdQuery : IRequest<ResponseDto<CustomerDetails>>
    {
        public int Id { get; set; }
    }
}