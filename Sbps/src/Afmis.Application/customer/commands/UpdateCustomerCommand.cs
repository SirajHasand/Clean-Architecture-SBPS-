using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using MediatR;

namespace Afmis.Application.customer.commands
{
    public class UpdateCustomerCommand : IRequest<ResponseDto<Customer>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsDeleted { get; set; }
    }
}