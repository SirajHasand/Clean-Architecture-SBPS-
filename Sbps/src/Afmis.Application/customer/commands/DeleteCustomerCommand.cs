using Afmis.Application.Common.Dtos;
using MediatR;

namespace Afmis.Application.customer.commands
{
    public class DeleteCustomerCommand : IRequest<ResponseDto<bool>>
    {
        public int Id { get; set; }
    }
}