using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using MediatR;

namespace Afmis.Application.customerDetails.commands
{
    public class UpdateCustomerDetailsCommand : IRequest<ResponseDto<CustomerDetails>>
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public int CustomerId { get; set; }
    }
}