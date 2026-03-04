using Afmis.Application.Common.Dtos;
using MediatR;

namespace Afmis.Application.customerDetails.commands
{
    public class DeleteCustomerDetailsCommand : IRequest<ResponseDto<bool>>
    {
        public int Id { get; set; }
    }
}