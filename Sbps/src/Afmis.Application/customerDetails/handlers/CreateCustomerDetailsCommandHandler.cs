using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using MediatR;
using Afmis.Application.customerDetails.commands;

namespace Afmis.Application.customerDetails.handlers
{
    public class CreateCustomerDetailsCommandHandler : IRequestHandler<CreateCustomerDetailsCommand, ResponseDto<CustomerDetails>>
    {
        private readonly ICustomerDetailsRepository _repo;
        public CreateCustomerDetailsCommandHandler(ICustomerDetailsRepository repo)
        {
            _repo = repo;
        }

        public Task<ResponseDto<CustomerDetails>> Handle(CreateCustomerDetailsCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new CustomerDetails
                {
                    Address = request.Address,
                    PhoneNumber = request.PhoneNumber,
                    CustomerId = request.CustomerId
                };
                var created = _repo.Insert(entity);
                var response = new ResponseDto<CustomerDetails>
                {
                    Id = created.Id.ToString(),
                    Success = true,
                    Message = "CustomerDetails created successfully",
                    Data = created
                };
                return Task.FromResult(response);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new ResponseDto<CustomerDetails>
                {
                    Success = false,
                    Message = $"Creation failed: {ex.Message}"
                });
            }
        }
    }
}