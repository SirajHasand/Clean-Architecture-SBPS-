
using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using MediatR;

namespace Afmis.Application.customer.queries;

    public class GetCustomerQuery : IRequest<ResponseDto<Customer>>
    {
        public int Id { get; set; }
    }
