using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using MediatR;
using Afmis.Application.customerDetails.commands;

namespace Afmis.Application.customerDetails.handlers
{
    public class UpdateCustomerDetailsCommandHandler : IRequestHandler<UpdateCustomerDetailsCommand, ResponseDto<CustomerDetails>>
    {
        private readonly ICustomerDetailsRepository _repo;
        public UpdateCustomerDetailsCommandHandler(ICustomerDetailsRepository repo)
        {
            _repo = repo;
        }

        public Task<ResponseDto<CustomerDetails>> Handle(UpdateCustomerDetailsCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var toUpdate = new CustomerDetails
                {
                    Address = request.Address,
                    PhoneNumber = request.PhoneNumber,
                    CustomerId = request.CustomerId
                };
                var updated = _repo.Update(request.Id, toUpdate);
                var response = new ResponseDto<CustomerDetails>
                {
                    Id = updated.Id.ToString(),
                    Success = true,
                    Message = "CustomerDetails updated successfully",
                    Data = updated
                };
                return Task.FromResult(response);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new ResponseDto<CustomerDetails>
                {
                    Success = false,
                    Message = $"Update failed: {ex.Message}"
                });
            }
        }
    }
}