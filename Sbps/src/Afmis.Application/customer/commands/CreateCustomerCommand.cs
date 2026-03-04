using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using MediatR;

namespace Afmis.Presentation.API.Controllers.commands


{
    public class CreateCustomerCommand : IRequest<ResponseDto<Customer>>
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }


}