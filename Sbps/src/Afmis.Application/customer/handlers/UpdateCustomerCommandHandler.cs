using Afmis.Application.Common.Dtos;
using Afmis.Application.customer.commands;
using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using MediatR;

namespace Afmis.Application.customer.handlers
{
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, ResponseDto<Customer>>
    {
        private readonly ICustomerRepository _repo;
        public UpdateCustomerCommandHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public Task<ResponseDto<Customer>> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var toUpdate = new Customer
                {
                    Id = request.Id,
                    Name = request.Name,
                    Email = request.Email,
                    IsDeleted = request.IsDeleted
                };
                var updated = _repo.Update(request.Id, toUpdate);
                var response = new ResponseDto<Customer>
                {
                    Id = updated.Id.ToString(),
                    Success = true,
                    Message = "Customer updated successfully",
                    Data = updated
                };
                return Task.FromResult(response);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new ResponseDto<Customer>
                {
                    Success = false,
                    Message = $"Update failed: {ex.Message}"
                });
            }
        }
    }
}