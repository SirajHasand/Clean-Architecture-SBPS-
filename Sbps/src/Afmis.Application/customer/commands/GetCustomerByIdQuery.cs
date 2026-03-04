using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using MediatR;

namespace Afmis.Application.customer.commands
{
    public class GetCustomerByIdQuery : IRequest<ResponseDto<Customer>>
    {
        public int Id { get; set; }
    }
}